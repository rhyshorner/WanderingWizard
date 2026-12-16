# Reporting operator setup

Current deployment is the [Supabase backend](../supabase/README.md) for project `ioaeedofjucocjetdkmb`: private RLS-protected storage, anonymous submit-report function, persistent global limiter/receipts and30-day cleanup. [Hosted acceptance](../supabase/HOSTED_ACCEPTANCE.md) includes HTTP/client/storage/access/deletion/expiry checks and owner-confirmed natural Cron execution. Owner also confirms healthy endpoint verification/manual Actions run #1 (9 seconds) and failed-workflow-only email configuration; scheduled Actions execution and actual failure-email delivery remain unverified. Production reporting is now configured in app source; existing APK/AAB remain unchanged and unconfigured. The C# implementation below is retained as an **undeployed alternative**. Both use the existing client consent/receipt contract.

0.2.0 includes in-app report review/confirmation, an HTTPS client and a small ASP.NET receiver. The alternative ASP.NET receiver is undeployed. Source `reporting.json` now contains the owner-authorised values below; no API key/account is added. **Updated-policy publication and a future configured Android rebuild/device acceptance remain release gates.** Normal inference is independent of the receiver.

Payload: random per-report ID, selected reply (2400 UTF-16 units), reason, optional comments (500), app/model versions and the serializer's computed isValid flag (discarded by Supabase). No separate prompt/history/persistent device ID field; reply/comments may contain personal information. One explicit POST, no cookies/redirects, 15-second timeout, no automatic retry/disk queue. Success requires HTTP201 plus `accepted:true` and the matching persisted-report receipt. Failure/timeout says receipt is unknown. Identical manual retries reuse the ID; conflicts are rejected. Supabase infrastructure handles IP/request/diagnostic records separately; the backend limiter itself uses global minute counters, not IPs.

Owner confirms policy publication/public rendering from website commit5a1ae3f and Vercel Ready, and explicitly authorises this production source configuration. The [expanded policy](../PRIVACY.md) newly adds observed metadata and has not been copied/published to the portfolio by this task. Separately approve/publish that revision before distributing a configured build. No Android rebuild or physical-device report test was performed.

```json
{
  "endpoint": "https://ioaeedofjucocjetdkmb.supabase.co/functions/v1/submit-report",
  "developerContact": "rhyshorner@gmail.com",
  "retentionDays": 30,
  "privacyPolicyUrl": "https://www.rhyshorner.com/wanderingwizard/privacy/"
}
```

Reports target 30-day live-store expiry subject to service availability, not an absolute deletion deadline or a provider-log/backup promise. Review the [proposed Data safety answers and official sources](store/GOOGLE_PLAY.md) before release, including actual provider logs/exports. Developer identity: Rhys Horner; hosting processor: Supabase Free, Sydney database region, with potentially global infrastructure processing.

Owner confirms public-IP/IP-derived location, JA3/JA4/client trust/network/user-agent/request/execution metadata in an external anonymous GET405 log, not an Android submission. No actual values are recorded here. No external Log Drains, additional backup services or report exports are configured. Logs are for troubleshooting/security/reliability; Google classifies that diagnostic purpose under Analytics as explained in the Play draft. Approximate location and identifiers are now proposed as collected; precise-location scope and real Android POST metadata remain to be checked. Fifteen targeted client/config/acknowledgement tests and one consent/failure/retry/receipt UI test passed locally. The existing strict package configuration validation passed when executed alone, without SDK/model/build/package steps.

Receiver `src/WanderingWizard.Reports`: HTTPS-only `POST /api/reports`, no read/list/admin routes; unknown JSON members rejected; 16 KiB request limit; 5 requests/IP/minute and 100 globally/minute; no embedded app-wide secret pretending to authenticate public clients. IP is a transient limiter key, not saved in reports. Atomic private JSON storage has a 10,000-report cap. Default expiry30 days, checked hourly. No report-body/IP application logs or analytics. This is a **single-process** file store. A proxy must not accept spoofed forwarded IP headers; without proxy configuration the service conservatively limits the proxy address as one client. Infrastructure logs, disk ACLs, encryption, backups and monitoring are operator responsibilities.

Alternative C# receiver setup, only if separately selected and deployment-authorised:

1. Choose a developer-controlled HTTPS host and approve any costs yourself. Provision a private persistent directory outside served web roots, readable only by service/authorised reviewers. Use one receiver instance. Approve hosting access-log/backup/retention practices.
2. Set `REPORT_STORAGE_DIRECTORY` to that absolute directory and `REPORT_RETENTION_DAYS` to an approved1–90 days (default30). Supply TLS through approved host secret facilities; prefer end-to-end HTTPS. HTTP is rejected and clients do not follow redirects. No certificate/key is supplied or committed.
3. Publish locally with `dotnet publish src/WanderingWizard.Reports -c Release -o artifacts/reports`. Deploy/run only after explicit authorisation. No database/email/analytics integration is needed. No external infrastructure was deployed by this task.
4. Review private JSON reports regularly, triage them and update/test safeguards. Never serve the storage directory publicly. Monitor process health, quota and hourly expiry; investigate errors, including backup retention. Full storage returns503 instead of claiming acceptance.
5. Fill `endpoint`, `developerContact`, `retentionDays`, `privacyPolicyUrl` in `src/WanderingWizard.App/Assets/reporting.json`. Use the real direct HTTPS `/api/reports` URL without credentials/query/fragment and the approved public HTTPS policy URL. Match receiver/app/policy retention. Developer contact must handle privacy/deletion requests. No invented production endpoint/key exists in source.
6. Fill approved contact/host/policy details in PRIVACY.md; run `scripts/New-PrivacyHtml.ps1`, review and host the HTML only after approval. Complete Play Data safety guidance in the release checklist.
7. From real Android, explicitly send a harmless report and verify its private file/receipt; test offline failure, safe retry/idempotency, rate limits and deletion by receipt. **In-process tests do not establish live TLS, host ownership or device delivery.**
8. Rebuild with `scripts/Package-Android.ps1 -BundleOnly -RequireConfiguredReporting` plus SDK/JDK parameters. The strict switch rejects missing/placeholder/HTTP/loopback destinations, missing contact or invalid retention; it does not certify live compliance.

For a deletion request, validate the receipt/request and remove its `<receipt-without-hyphens>.json` from the approved private directory. No public delete endpoint/account is needed. Do not recursively delete directories. A report may contain sensitive user-supplied content; handling, retention and deletion are operator duties.

`dotnet test tests/WanderingWizard.ReportTests -c Release` exercises a real in-process ASP.NET TestServer with an HTTPS base address: persistence/acknowledgement/retry, malformed/conflicting/oversized requests, rate limits, cleartext rejection and expiry. It is not deployed infrastructure or actual TLS. Unit/UI tests cover consent, minimal payload, failure and manual retry. Reporting UI test captures use reserved test addresses and fake transport, labelled accordingly.
