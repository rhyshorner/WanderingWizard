# Hosted reporting acceptance

16 December 2026, 08:59–09:03 AEDT (15 December, 21:59–22:03 UTC). Project `ioaeedofjucocjetdkmb`; endpoint `https://ioaeedofjucocjetdkmb.supabase.co/functions/v1/submit-report`. Owner deployed the two migrations and function before this check. Authenticated, linked CLI 3.6.0 was used for scoped SQL queries. No redeployment, configuration changes, Android/native rebuild or push occurred.

| Check | Observed evidence |
| --- | --- |
| HTTPS/gateway | Real .NET HTTP requests with normal certificate validation and redirects disabled reached the exact HTTPS endpoint. Anonymous requests had no Authorization/apikey; valid submission returned 201, matching receipt, `accepted:true` and `Cache-Control: no-store`. Gateway reported Cloudflare and Edge region `ap-southeast-2`. |
| Validation | Malformed JSON, blank response and unknown field each returned 400; unsupported content type 415; 16,385-byte body 413; GET 405. |
| Client contract | Reused the existing fixture's actual `HttpReportSender`, `ContentReport` and product versions in a temporary hosted console. Consent=false was rejected locally; consent=true, serializer/computed `isValid`, matching receipt, identical retry and conflicting retry all behaved correctly over real HTTPS. No application code changes or transport substitution. |
| Duplicates/persistence | Two distinct synthetic receipts produced exactly two database rows. Conflicting payloads returned 409 and stored comments remained unchanged. Concurrent retries returned the original receipt; `isValid` was discarded. First receipt retained its 22:00:41.961734 UTC timestamp after later retries. |
| Persistent rate limit | 101 real duplicate submissions during 22:01:01.554–22:01:02.795 UTC returned exactly 100 × 201 and 1 × 429; the latter had `Retry-After: 60`. Separate SQL query confirmed the 22:01 counter saturated at 101. No counter seeding/reset or configuration change. |
| Direct access | Data API without key returned 401. Public anon-key requests selecting/inserting through `reporting_private` returned 406 (schema unavailable); privileged RPC returned 401. Actual SQL role checks denied reads/private receipt deletion for anon, authenticated and service_role, and RPC execution for anon/authenticated. None had report SELECT/INSERT/UPDATE/DELETE grants. Only service_role had public RPC execute; both tables had enabled/forced RLS and postgres-only policies. |
| Receipt deletion/cleanup | Owner helper returned true, then false on repeated deletion, for each receipt. An independent post-cleanup query confirmed zero matching IDs/run-marker reports at 22:03:06 UTC. |
| Expiry function | In a hosted transaction, backdated only one synthetic row to 31 days old; the real expiry helper removed it and preserved the fresh synthetic row. Rolled back all expiry effects before receipt cleanup, so no non-test deletion was committed. This proves helper behavior, not scheduler execution. |
| Scheduled expiry — passed | Both original migration versions present. pg_cron 1.6.4; job 1 active, `17 * * * *`, timezone GMT, database/user postgres, command `select reporting_private.expire_reports();`. Initial agent queries preceded its first run; the owner subsequently confirmed natural run 1 succeeded. Exact evidence below. |

Synthetic run `f5d18c085bd643bda38c7b3fd4379705`; deleted receipts `1b20c967-a897-4564-ad93-1585f2b74651` and `5eab1349-3c9a-4242-ab68-5846693c4142`. Requests contained only invented fantasy text. Public key was held in process memory; credentials were not printed or committed. Temporary fixture/logs are ignored under `.cache/hosted-acceptance/`.

## Natural scheduler acceptance — passed

Owner-confirmed natural execution (16 December 2026, 09:17 AEDT); recorded from the owner's supplied evidence, not a new agent query:

- Run ID: **1**
- Status: **succeeded**
- Return message: **1 row**
- Start: **2026-12-15 22:17:00.149724 UTC**
- End: **2026-12-15 22:17:00.153549 UTC**

Scheduler acceptance is passed. No schedule change was used to manufacture evidence. Free-plan pauses still interrupt availability and delay expiry as described in [README.md](README.md). The separately prepared health monitor does not monitor Cron execution.

## Health monitoring — owner-confirmed results

Recorded 16 December 2026 from owner confirmation, not new agent requests in this task:

- Hosted health endpoint verification succeeded.
- GitHub Actions manual run **#1 succeeded**, duration **9 seconds**.
- Email notifications configured for **failed workflows only**.
- **Unverified:** natural scheduled GitHub Actions execution and actual failure-email delivery. Configuration alone does not prove an email was sent or received.

This confirms owner activation of the health route/manual workflow; it does not establish uptime, scheduled monitoring or alert delivery. No deliberate failure, notification email, deployment or report submission was triggered in this privacy task.

## Remaining release checks

Final16 December APK/AAB contain the production settings and amended policy, verified directly from both package assembly stores; see [artifact manifest](../docs/PLAY_ARTIFACTS.json). Owner confirms amended policy publication and the final build task independently verified public HTTPS200/disclosures/contact. Subsequent Android acceptance below is owner-confirmed, not inferred from backend/website/package evidence. Actual16KB runtime and Play split delivery remain unverified; production acceptance report cleanup is outstanding.

## Final Galaxy S22 acceptance — owner confirmation

Recorded16 December2026 without new agent device/hosted execution: upgrade installation, startup/model preparation, final UI/keyboard behavior, offline inference and application relaunch passed. Production reporting returned a successful receipt and Supabase database persistence was verified. Stored payload contained exactly `id`, `reason`, `comments`, `response`, `appVersion`, `modelVersion`. No report contents or personal network identifiers are recorded here.

Owner inspected successful Android POST invocation metadata and found it broadly consistent with published disclosures. This does not establish all-request coordinate precision or a new privacy guarantee. **Physical network failure/retry, receipt deletion and fresh-install checks were accepted without further execution**; they are not executed tests or verified outcomes. The production acceptance report still requires removal; the earlier synthetic hosted reports above were already removed and are separate evidence.

## Published policy and observed metadata — owner confirmation

Recorded16 December2026: the original policy integration used website commit **5a1ae3f**/Vercel Ready/public rendering. Owner subsequently confirms the **amended** metadata policy published and verified at https://www.rhyshorner.com/wanderingwizard/privacy/. Final build verification independently read direct unauthenticated HTTPS200 and checked TLS/trust/geographical/log/retention disclosures and the expected HTML/email-protected contact. No latest amended-website commit/deployment ID is invented. The portfolio was not modified by the build task.

Owner inspected an anonymous external **GET returning HTTP405**, not a successful Android report. Confirmed fields: public IP, IP-derived country/state/city/postcode/time zone, JA3/JA4 TLS fingerprints, network organisation, client trust score, user agent, request identifiers and execution diagnostics. Latitude/longitude were null in that sample; this is not proof that all requests lack precise-location information. Only field categories are recorded, never actual client/network/fingerprint values.

Owner confirms no external Log Drains, additional backup services or report exports, and infrastructure logs used solely for troubleshooting, security and service reliability. [Play preparation](../docs/store/GOOGLE_PLAY.md) records supported approximate-location/identifier classifications, the published processor-term assessment and remaining precision uncertainty. Subsequent successful Android POST inspection is recorded above; no new hosted report was submitted or logs retrieved by this documentation task.
