using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WanderingWizard.Core;

public static class ProductInfo
{
    public const string Version = "0.2.0";
    public const string Model = "Qwen2.5-1.5B-Instruct Q4_K_M";
}

[JsonConverter(typeof(JsonStringEnumConverter<ReportReason>))]
public enum ReportReason { Dangerous, Hateful, SexualOrChildSafety, Misleading, Copyright, Other }

public sealed record ContentReport(Guid Id, string Response, ReportReason Reason, string? Comments, string AppVersion, string ModelVersion)
{
    public const int MaxResponseLength = 2400;
    public const int MaxCommentsLength = 500;
    public bool IsValid => Id != Guid.Empty && !string.IsNullOrWhiteSpace(Response) && Response.Length <= MaxResponseLength
        && (Comments?.Length ?? 0) <= MaxCommentsLength && Enum.IsDefined(Reason)
        && AppVersion == ProductInfo.Version && ModelVersion == ProductInfo.Model;
}

public sealed record ReportAcknowledgement(bool Accepted, Guid Receipt);
public sealed record ReportingSettings(string? Endpoint, string? DeveloperContact, int RetentionDays = 30, string? PrivacyPolicyUrl = null)
{
    public Uri? Destination => Uri.TryCreate(Endpoint, UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(uri.UserInfo)
        && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment) ? uri : null;
}

public interface IReportSender
{
    ReportingSettings Settings { get; }
    Task<Guid> SubmitAsync(ContentReport report, bool confirmed, CancellationToken cancellationToken = default);
}

/// <summary>Only called by the report confirmation action; never by model generation.</summary>
public sealed class HttpReportSender(HttpClient client, ReportingSettings settings) : IReportSender
{
    public ReportingSettings Settings { get; } = settings;
    public async Task<Guid> SubmitAsync(ContentReport report, bool confirmed, CancellationToken cancellationToken = default)
    {
        if (!confirmed) throw new InvalidOperationException("Confirm what will be sent before submitting.");
        if (!report.IsValid) throw new ArgumentException("The report is invalid or too long.");
        var endpoint = Settings.Destination ?? throw new InvalidOperationException("Reporting is unavailable in this build. Nothing was sent.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = JsonContent.Create(report) };
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.TooManyRequests)
            throw new HttpRequestException("Too many reports. Please wait a minute before trying again.");
        if (response.StatusCode != HttpStatusCode.Created)
            throw new HttpRequestException("The developer did not confirm receipt. Your report may not have arrived. Retry when connected.");
        // Do not trust a bare success code or an unbounded error page as receipt evidence.
        await using var stream = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
        var bytes = new byte[1025];
        var total = 0;
        while (total < bytes.Length)
        {
            var count = await stream.ReadAsync(bytes.AsMemory(total), timeout.Token).ConfigureAwait(false);
            if (count == 0) break;
            total += count;
        }
        if (total > 1024) throw new HttpRequestException("The developer returned an invalid confirmation. Receipt is unknown.");
        ReportAcknowledgement? acknowledgement;
        try { acknowledgement = JsonSerializer.Deserialize<ReportAcknowledgement>(bytes.AsSpan(0, total), new JsonSerializerOptions(JsonSerializerDefaults.Web)); }
        catch (JsonException) { throw new HttpRequestException("The developer returned an invalid confirmation. Receipt is unknown."); }
        if (acknowledgement is not { Accepted: true } || acknowledgement.Receipt != report.Id)
            throw new HttpRequestException("The developer did not confirm this report. Receipt is unknown.");
        return acknowledgement.Receipt;
    }
}
