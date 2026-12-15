using System.Net;
using System.Net.Http.Json;
using WanderingWizard.Core;

var target = new Uri(args.Single());
if (target.Scheme != "http" || target.Host != "127.0.0.1") throw new InvalidOperationException("Local test endpoint only.");
using var client = new HttpClient(new LocalTransport(target));
var sender = new HttpReportSender(client, new("https://contract.invalid/submit-report", "test@example.test"));
var report = new ContentReport(Guid.NewGuid(), "A dragon guards the inbox.", ReportReason.Other, "Please review.", ProductInfo.Version, ProductInfo.Model);
try { await sender.SubmitAsync(report, false); throw new Exception("Consent bypassed"); }
catch (InvalidOperationException) { }
if (await sender.SubmitAsync(report, true) != report.Id || await sender.SubmitAsync(report, true) != report.Id) throw new Exception("Receipt mismatch");
try { await sender.SubmitAsync(report with { Comments = "Conflicting retry" }, true); throw new Exception("Conflict acknowledged"); }
catch (HttpRequestException) { }
using var raw = new HttpClient();
if ((await raw.PostAsJsonAsync(target, report with { Response = "" })).StatusCode != HttpStatusCode.BadRequest) throw new Exception("Invalid report accepted");
Console.WriteLine("Real C# HttpReportSender -> Edge handler -> local PostgreSQL contract passed.");

sealed class LocalTransport(Uri target) : DelegatingHandler(new HttpClientHandler { AllowAutoRedirect = false })
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Test transport only: preserve the actual client's serializer/receipt logic without claiming TLS.
        request.RequestUri = target;
        return base.SendAsync(request, cancellationToken);
    }
}
