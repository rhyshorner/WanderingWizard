using System.Text.Json;
using WanderingWizard.Core;

namespace WanderingWizard.Reports;

public sealed class ReportConflictException : Exception;
public sealed class ReportCapacityException : Exception;
public sealed record StoredReport(DateTimeOffset ReceivedUtc, ContentReport Report);

/// <summary>Private, bounded, atomic storage. No web read/list endpoint and no saved client IP.</summary>
public sealed class ReportStore(string directory, int retentionDays = 30, TimeProvider? time = null)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly TimeProvider _time = time ?? TimeProvider.System;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public const int MaxFiles = 10_000;

    public async Task SaveAsync(ContentReport report, CancellationToken cancellationToken)
    {
        if (!report.IsValid) throw new ArgumentException("Invalid report.");
        await _gate.WaitAsync(cancellationToken);
        string? temporary = null;
        try
        {
            Directory.CreateDirectory(directory);
            var target = Path.Combine(directory, report.Id.ToString("N") + ".json");
            if (File.Exists(target))
            {
                var existing = JsonSerializer.Deserialize<StoredReport>(await File.ReadAllTextAsync(target, cancellationToken), Json);
                if (existing?.Report != report) throw new ReportConflictException();
                return; // Retry after a lost acknowledgement returns the original receipt.
            }
            if (Directory.EnumerateFiles(directory, "*.json").Take(MaxFiles).Count() >= MaxFiles) throw new ReportCapacityException();
            temporary = Path.Combine(directory, report.Id.ToString("N") + "." + Guid.NewGuid().ToString("N") + ".tmp");
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await JsonSerializer.SerializeAsync(stream, new StoredReport(_time.GetUtcNow(), report), Json, cancellationToken);
                await stream.FlushAsync(cancellationToken);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporary, target, overwrite: false);
        }
        finally
        {
            if (temporary is not null && File.Exists(temporary)) File.Delete(temporary);
            _gate.Release();
        }
    }

    public async Task PurgeExpiredAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (!Directory.Exists(directory)) return;
            var cutoff = _time.GetUtcNow().AddDays(-retentionDays);
            foreach (var path in Directory.EnumerateFiles(directory, "*.json"))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(path), "N", out var id)) continue;
                StoredReport? stored;
                try { stored = JsonSerializer.Deserialize<StoredReport>(await File.ReadAllTextAsync(path, cancellationToken), Json); }
                catch (JsonException) { continue; } // Never delete unrelated/corrupt files as if they were reports.
                if (stored?.Report is { IsValid: true } && stored.Report.Id == id && stored.ReceivedUtc < cutoff) File.Delete(path);
            }
        }
        finally { _gate.Release(); }
    }
}

public sealed class ReportExpiry(ReportStore store) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        do
        {
            try { await store.PurgeExpiredAsync(stoppingToken); }
            catch (IOException) { /* Retry next hour; deployment must monitor storage/expiry. */ }
            catch (UnauthorizedAccessException) { }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
