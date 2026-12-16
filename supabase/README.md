# Supabase reporting

Owner deployed reporting for Free/Sydney project `ioaeedofjucocjetdkmb`. [Hosted acceptance](HOSTED_ACCEPTANCE.md) covers HTTPS/receipts/storage/restrictions/deletion/expiry and owner-confirmed natural Cron, health/manual Actions #1(9s), and failed-workflow-only emails. Scheduled Actions and actual alert-email delivery remain unverified. Owner confirms the amended policy published; independent public HTTPS/disclosure checks passed. Final16 December AAB/test APK include the verified configuration/policy/current source. Owner now confirms S22 production receipt/private persistence and broadly consistent successful POST metadata, separately from the earlier GET405 inspection. Physical failure/retry, receipt deletion and fresh-install checks were accepted without execution; production acceptance report removal remains outstanding. C# receiver remains an undeployed alternative.

Public endpoint: `https://ioaeedofjucocjetdkmb.supabase.co/functions/v1/submit-report`.

## Contract and storage

Anonymous `POST application/json`, no app API key/account/JWT. `verify_jwt=false` is intentional ([function configuration](https://supabase.com/docs/guides/functions/function-configuration)). Payload uses the existing `ContentReport`: `id`, `response`, `reason`, optional `comments`, `appVersion`, `modelVersion`. The C# serializer's computed `isValid` is accepted and discarded; it never controls validation. No prompt/history/device ID is accepted. Unknown fields fail400. Case-insensitive field/reason names and numeric enum values0–5 normalize to the existing contract. Current allowlist: app0.2.0 and Qwen2.5-1.5B-Instruct Q4_K_M; update/test it alongside future client versions.

Limits:16KiB streamed UTF-8 body (including missing/false Content-Length),5s body deadline,2400 response/500 comment UTF-16 units matching .NET. Invalid JSON/blank response/invalid receipt/versions/reason fail400; unsupported media415, wrong method405, oversized body413. NUL/unpaired surrogate text is rejected because PostgreSQL cannot store it. The internal RPC has independent validation and table constraints. Its response is bounded and failures never expose upstream details.

The Edge Function reads platform-provided `SUPABASE_URL` and `SUPABASE_SERVICE_ROLE_KEY` **only server-side** ([default secrets](https://supabase.com/docs/guides/functions/secrets)); no SDK/downloaded runtime dependency or application secret is needed. Report submissions call only `public.ww_submit_report`; health calls only the constant-returning RPC described below. RPC execution is granted solely to `service_role`; private schema/tables/functions deny PUBLIC,anon,authenticated and direct service-role access. Both tables have forced RLS with only an owner policy. Migrations must run as trusted `postgres`. Keep `reporting_private` out of exposed Data API schemas. Never put service-role/secret keys or database passwords in app files, Git or chat.

Successful durable insert or identical retry returns **201 `{"accepted":true,"receipt":"<same-id>"}`**. Conflicting data under the same ID returns409. An atomic database advisory lock and primary key serialize duplicate, quota and limiter checks across Edge isolates. Global100 validated submissions/minute, including retries/conflicts; excess429/Retry-After60. Counts persist in PostgreSQL and saturate at101. Unlike the C# alternative's per-IP limiter, this is a shared limit: no IP/header fingerprint is read or stored. One caller can consume the shared allowance. Rate limiting happens after Edge invocation and cannot prevent invocation-quota exhaustion. No automatic retry/queue. Storage quota10000 reports returns503, never success.

Hourly Cron deletes reports aged30 days; submissions also remove overdue rows before processing. Rate counters older than2 minutes are cleaned on submission/hourly maintenance. Identical retries do not extend retention. Owner-only receipt deletion, in authenticated Dashboard SQL Editor:

```sql
select reporting_private.delete_report('RECEIPT_UUID'::uuid);
```

Returns true if removed, false if absent. No public deletion/list/admin endpoint. Handle requests through rhyshorner@gmail.com using the receipt; a later explicit submission can be stored again. Operator must triage reports and monitor quota/failures/Cron. No report-body/raw-IP application diagnostic logging is added; owner confirms infrastructure metadata and no external drains/extra backup services/report exports. See the published [policy source](../PRIVACY.md) and [Play preparation](../docs/store/GOOGLE_PLAY.md). Final packages now include verified production resources; real Android reporting/metadata verification remains required.

## Health monitoring

[Reporting backend health](../.github/workflows/reporting-health.yml) runs every eight hours at 00:23, 08:23 and 16:23 UTC, and supports `workflow_dispatch`. It uses the runner's Node runtime, no checkout, no token permissions and no secrets. One anonymous HTTPS GET must return 200 and exactly `{"ok":true}` as JSON. TLS verification is enabled, redirects fail, the total request deadline is 10 seconds and the response is bounded to 64 bytes. Any connection/timeout/status/body failure produces a failed workflow with a generic error, never upstream details.

The new `/functions/v1/submit-report/health` route shares the existing reporting Edge Function. It makes a 3-second, read-only PostgREST GET to `public.ww_reporting_health()`, whose STABLE/security-invoker SQL is only `select true`. Its migration grants execution only to service_role; existing report grants/RLS remain unchanged. The route returns uncached 200 `{"ok":true}` or 503 `{"ok":false}`; no report contents, metadata, credentials, synthetic reports or limiter writes are involved. This tests connectivity, not report capacity, submission writes or Cron health.

**Owner confirms health verification/manual run #1 passed and failed-workflow-only emails are configured. Scheduled execution and actual email delivery are not verified.** The original activation steps below are retained as reference; do not redeploy to repeat documentation checks:

1. After separate backend deployment approval, from the authenticated linked checkout confirm only the new health migration is pending:

   ```powershell
   npx supabase migration list --remote
   npx supabase db push --dry-run --remote
   ```

   Review the target `ioaeedofjucocjetdkmb` and pending migration `20261216000300_reporting_health.sql`, then apply and update the existing function:

   ```powershell
   npx supabase db push --remote
   npx supabase functions deploy submit-report --project-ref ioaeedofjucocjetdkmb --no-verify-jwt
   curl.exe --fail --max-time 10 --proto '=https' https://ioaeedofjucocjetdkmb.supabase.co/functions/v1/submit-report/health
   ```

   Require HTTP 200 with `{"ok":true}` without an app key/JWT. Missing migration/credentials or an unreachable database fails health; do not weaken grants to make it pass.

2. Owner separately publishes the committed workflow to GitHub's default `main` branch, enables Actions if needed, then selects **Actions → Reporting backend health → Run workflow → main**. Require a green manual run before relying on the schedule, and enable failure notifications in personal Actions settings. No GitHub secrets or paid service are required; retain existing spending limits.

Scheduled [GitHub workflows](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#schedule) can be delayed/dropped and public-repository schedules are disabled after 60 days without repository activity; check that monitoring itself remains enabled. These real database requests **may mitigate Supabase Free inactivity pausing but cannot guarantee availability** or prevent every pause. Owner Dashboard resume remains necessary if paused. No additional keep-alive or automatic resume is implemented.

## Local verification

Installed tools used: PostgreSQL17.11, Deno2.9.7, .NET10 and Node24 (workflow tests need Node18+). No Supabase CLI/authentication or full Docker stack is needed for these focused tests.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File supabase/tests/Verify-Local.ps1
```

Creates/stops its own loopback-only trust-authenticated disposable PostgreSQL cluster under ignored `.cache/supabase-tests/`, not the owner's installed database. Applies storage migration as postgres and creates local Supabase-role equivalents. SQL assertions passed for validation, actual persistence/receipt, identical/conflicting retries, persistent rate limits, quota, receipt deletion,30-day expiry/fresh preservation, effective role denials and forced RLS. The initial six Deno tests passed, including8 concurrent real-database duplicate submissions and the **actual C# HttpReportSender serializer/consent/receipt/retry/conflict path** over local HTTP. The PostgREST transport boundary is adapted to psql; this does not prove hosted TLS, gateway authentication or deployed PostgREST. Function type/format/lint checks passed. Installed PostgreSQL lacks pg_cron; scheduler execution is recorded separately from hosted owner evidence, while the real expiry helper was exercised locally.

Monitoring verification: the same script now also applies the health migration and checks execution inside an actual read-only transaction, anon/authenticated denials, unchanged private grants and zero report/counter state. All 9 Deno tests and 10 Node workflow tests passed, including real reporting/client regressions, the 3-second health deadline, healthy/unhealthy results and generic failure output. Type/format/lint checks passed. Hosted reporting/Cron and subsequent owner-confirmed health/manual-run results are separately recorded in [HOSTED_ACCEPTANCE.md](HOSTED_ACCEPTANCE.md).

## Owner deployment steps — reference

The owner has completed deployment and CLI setup; do not redeploy for acceptance. CLI 3.6.0 was authenticated and linked during the hosted checks. The original setup steps below remain a reference.

1. Install the current [Supabase CLI](https://supabase.com/docs/guides/local-development/cli/getting-started) (Windows Scoop, or `npx supabase` with Node20+; Node24 is present here). From repository root, authenticate interactively; never paste credentials into chat:

   ```powershell
   npx supabase --version
   npx supabase login
   npx supabase link --project-ref ioaeedofjucocjetdkmb
   npx supabase migration list --remote
   npx supabase db push --dry-run --remote
   ```

   Confirm the displayed target is exactly this existing Free project. If migrations already exist remotely, reconcile their history before applying these two migrations. Do not reset the remote database. Any password prompt is handled locally by the owner. Configured `project_id` is a local identifier, not a remote project selection. Current [CLI targeting guidance](https://supabase.com/docs/guides/local-development/local-and-hosted-projects) uses explicit `--remote` for database changes; inspect help if using an older CLI.

2. After owner deployment authorisation and review of the dry run, apply migrations and deploy the function (no paid resources needed by this implementation):

   ```powershell
   npx supabase db push --remote
   npx supabase functions deploy submit-report --project-ref ioaeedofjucocjetdkmb --no-verify-jwt
   ```

   Do not run `config push` or enable unrelated services. The second migration enables [pg_cron](https://supabase.com/docs/guides/cron/install) and schedules only database retention maintenance, never HTTP keep-alive traffic. Confirm the function has its built-in service-role environment value without exposing it; no custom production secret is supplied here.

3. In owner Dashboard SQL Editor, verify the job and client permissions:

   ```sql
   select jobname, schedule, command, active from cron.job where jobname = 'ww-expire-reports';
   select has_schema_privilege('anon','reporting_private','USAGE') as must_be_false,
     has_table_privilege('authenticated','reporting_private.reports','SELECT') as must_be_false,
     has_function_privilege('anon','public.ww_submit_report(jsonb)','EXECUTE') as must_be_false,
     has_function_privilege('service_role','public.ww_submit_report(jsonb)','EXECUTE') as must_be_true;
   ```

   Confirm active schedule `17 * * * *`, and inspect `cron.job_run_details` after an hourly run. Owner can invoke `select reporting_private.expire_reports();` once to verify maintenance. Submit a harmless report to the public HTTPS endpoint **without Authorization/apikey**, verify one private row and matching201 receipt, retry it, reject changed data/invalid/oversize payloads, verify100/min boundary and unauthorised Data API access using the project's public key. Delete the test report by receipt. This live gateway/permissions/Cron check is required; local tests do not substitute for it.

4. Owner-authorised production reporting.json and amended policy are verified inside both final16 December packages; public policy verification passed. No Supabase key is embedded. **Owner confirms current S22 report receipt/persistence and has signed the existing AAB.** Preserve the explicit unexecuted exceptions and remove the production acceptance report; Play validation/splits,16KB runtime and other owner gates remain in the [handover](../docs/PLAY_RELEASE_HANDOVER.md). No backend redeployment was needed for this build or documentation update.

## Free plan availability

Supabase can pause Free projects after low database activity over7 days; resume is an owner action in the Dashboard ([official pausing guidance](https://supabase.com/docs/guides/platform/free-project-pausing)). Rare reports may not keep this project active; the optional eight-hour health monitor may mitigate pausing but does not guarantee availability. During a pause or quota exhaustion, reporting cannot promise acceptance; the existing client reports failure/unknown receipt while offline chat remains independent. Cleanup also cannot execute while the database is paused: overdue data is removed after resume on the next job/submission, so this is not a guaranteed30-day physical-deletion deadline during pauses. Monitor owner emails and verify Cron after resuming. The owner must decide whether this availability/retention behaviour is acceptable before publication; no upgrade/cost is authorised here. There is no separate keep-alive traffic or automatic resume.
