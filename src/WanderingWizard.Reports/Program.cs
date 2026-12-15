using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.RateLimiting;
using WanderingWizard.Core;
using WanderingWizard.Reports;

var builder = WebApplication.CreateBuilder(args);
// Host/proxy access logs are an owner responsibility. Never log report bodies or raw IPs here.
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 16 * 1024);
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
});
var directory = builder.Configuration["REPORT_STORAGE_DIRECTORY"];
if (string.IsNullOrWhiteSpace(directory) || !Path.IsPathFullyQualified(directory))
    throw new InvalidOperationException("Set REPORT_STORAGE_DIRECTORY to an absolute private directory outside any served web root.");
if (directory.Contains("wwwroot", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Report storage must not be a web root.");
var retention = 30;
var configuredRetention = builder.Configuration["REPORT_RETENTION_DAYS"];
if (configuredRetention is not null && !int.TryParse(configuredRetention, out retention))
    throw new InvalidOperationException("REPORT_RETENTION_DAYS must be a whole number.");
if (retention is < 1 or > 90) throw new InvalidOperationException("Retention must be between 1 and 90 days.");
builder.Services.AddSingleton(new ReportStore(directory, retention));
builder.Services.AddHostedService<ReportExpiry>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(_ =>
        RateLimitPartition.GetFixedWindowLimiter("all", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 100, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
    options.AddPolicy("reports", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
});
var app = builder.Build();
app.Use(async (context, next) =>
{
    context.Response.Headers.CacheControl = "no-store";
    if (!context.Request.IsHttps) { context.Response.StatusCode = 400; return; }
    if (context.Request.ContentLength > 16 * 1024) { context.Response.StatusCode = 413; return; }
    await next(context);
});
app.UseRateLimiter();
app.MapPost("/api/reports", async (ContentReport report, ReportStore store, CancellationToken cancellationToken) =>
{
    if (!report.IsValid) return Results.BadRequest();
    try
    {
        await store.SaveAsync(report, cancellationToken);
        return Results.Json(new ReportAcknowledgement(true, report.Id), statusCode: 201);
    }
    catch (ReportConflictException) { return Results.Conflict(); }
    catch (ReportCapacityException) { return Results.StatusCode(503); }
    catch (IOException) { return Results.StatusCode(503); }
    catch (UnauthorizedAccessException) { return Results.StatusCode(503); }
}).RequireRateLimiting("reports");
app.Run();

public partial class Program;
