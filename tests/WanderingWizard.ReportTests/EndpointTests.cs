using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using WanderingWizard.Core;
using WanderingWizard.Reports;
using Xunit;

namespace WanderingWizard.ReportTests;

public class EndpointTests
{
    private static ContentReport Report() => new(Guid.NewGuid(), "Your calendar is a council without a chair.", ReportReason.Other, "Please review.", ProductInfo.Version, ProductInfo.Model);

    [Fact]
    public async Task ClientToEndpointPersistsOnceBeforeAcknowledgingAndSupportsSafeRetry()
    {
        using var directory = new PrivateDirectory();
        await using var factory = new Factory(directory.Path);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new("https://localhost"), AllowAutoRedirect = false });
        var sender = new HttpReportSender(client, new("https://localhost/api/reports", "test@example.test"));
        var report = Report();
        Assert.Equal(report.Id, await sender.SubmitAsync(report, true));
        Assert.Equal(report.Id, await sender.SubmitAsync(report, true));
        var file = Assert.Single(Directory.GetFiles(directory.Path, "*.json"));
        var stored = JsonSerializer.Deserialize<StoredReport>(await File.ReadAllTextAsync(file), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        Assert.Equal(report, stored.Report);
        Assert.DoesNotContain("ipAddress", await File.ReadAllTextAsync(file));
        var conflict = await client.PostAsJsonAsync("/api/reports", report with { Comments = "Changed data with same id." });
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
    }

    [Fact]
    public async Task EndpointRejectsMalformedUnknownAndOversizedRequestsAndEnforcesRateLimit()
    {
        using var directory = new PrivateDirectory();
        await using var factory = new Factory(directory.Path);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new("https://localhost"), AllowAutoRedirect = false });
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/reports", Report() with { Response = "" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/api/reports", new StringContent("{\"unknown\":123}", System.Text.Encoding.UTF8, "application/json"))).StatusCode);
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, (await client.PostAsync("/api/reports", new StringContent(new string('x', 17000), System.Text.Encoding.UTF8, "application/json"))).StatusCode);
        HttpResponseMessage? response = null;
        for (var i = 0; i < 6; i++) response = await client.PostAsJsonAsync("/api/reports", Report());
        Assert.Equal(HttpStatusCode.TooManyRequests, response!.StatusCode);
        using var cleartext = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new("http://localhost"), AllowAutoRedirect = false });
        Assert.Equal(HttpStatusCode.BadRequest, (await cleartext.PostAsJsonAsync("/api/reports", Report())).StatusCode);
    }

    [Fact]
    public async Task StorageFailureIsNeverAcknowledged()
    {
        using var directory = new PrivateDirectory();
        await File.WriteAllTextAsync(directory.Path, "not a directory");
        await using var factory = new Factory(directory.Path);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new("https://localhost"), AllowAutoRedirect = false });
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.PostAsJsonAsync("/api/reports", Report())).StatusCode);
    }

    [Fact]
    public async Task ExpiryDeletesOldReportsAndLeavesFreshOnes()
    {
        using var directory = new PrivateDirectory();
        var time = new Clock();
        var store = new ReportStore(directory.Path, retentionDays: 1, time);
        await store.SaveAsync(Report(), default);
        var unrelated = System.IO.Path.Combine(directory.Path, "unrelated.json");
        await File.WriteAllTextAsync(unrelated, "{}");
        time.Now = time.Now.AddDays(2);
        var fresh = Report();
        await store.SaveAsync(fresh, default);
        await store.PurgeExpiredAsync(default);
        Assert.True(File.Exists(unrelated));
        Assert.True(File.Exists(System.IO.Path.Combine(directory.Path, fresh.Id.ToString("N") + ".json")));
        Assert.Equal(2, Directory.GetFiles(directory.Path, "*.json").Length);
    }

    private sealed class Factory(string directory) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
            => builder.UseSetting("REPORT_STORAGE_DIRECTORY", directory).UseSetting("REPORT_RETENTION_DAYS", "1");
    }
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }
    private sealed class PrivateDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ww-report-tests-" + Guid.NewGuid().ToString("N"));
        public void Dispose()
        {
            var absolute = System.IO.Path.GetFullPath(Path);
            var intended = System.IO.Path.GetFullPath(System.IO.Path.GetTempPath()).TrimEnd(System.IO.Path.DirectorySeparatorChar);
            if (System.IO.Path.GetDirectoryName(absolute) != intended || !System.IO.Path.GetFileName(absolute).StartsWith("ww-report-tests-")) throw new InvalidOperationException("Unsafe cleanup target.");
            if (Directory.Exists(absolute)) Directory.Delete(absolute, recursive: true);
            else if (File.Exists(absolute)) File.Delete(absolute);
        }
    }
}
