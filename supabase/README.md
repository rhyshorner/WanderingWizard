# Supabase reporting

Owner deployed both migrations and the Edge Function for Free/Sydney project `ioaeedofjucocjetdkmb`. [Hosted acceptance evidence, 16 December 2026](HOSTED_ACCEPTANCE.md) verifies HTTPS, anonymous submissions, the C# contract, validation, duplicates/rate limits, access restrictions, receipt deletion and expiry behavior. The hourly Cron job is active but had no recorded runs yet; scheduled execution remains outstanding. App reporting is still unconfigured; existing Android/native artifacts were not rebuilt. The C# receiver remains an undeployed alternative.

Public endpoint: `https://ioaeedofjucocjetdkmb.supabase.co/functions/v1/submit-report`.

## Contract and storage

Anonymous `POST application/json`, no app API key/account/JWT. `verify_jwt=false` is intentional ([function configuration](https://supabase.com/docs/guides/functions/function-configuration)). Payload uses the existing `ContentReport`: `id`, `response`, `reason`, optional `comments`, `appVersion`, `modelVersion`. The C# serializer's computed `isValid` is accepted and discarded; it never controls validation. No prompt/history/device ID is accepted. Unknown fields fail400. Case-insensitive field/reason names and numeric enum values0–5 normalize to the existing contract. Current allowlist: app0.2.0 and Qwen2.5-1.5B-Instruct Q4_K_M; update/test it alongside future client versions.

Limits:16KiB streamed UTF-8 body (including missing/false Content-Length),5s body deadline,2400 response/500 comment UTF-16 units matching .NET. Invalid JSON/blank response/invalid receipt/versions/reason fail400; unsupported media415, wrong method405, oversized body413. NUL/unpaired surrogate text is rejected because PostgreSQL cannot store it. The internal RPC has independent validation and table constraints. Its response is bounded and failures never expose upstream details.

The Edge Function reads platform-provided `SUPABASE_URL` and `SUPABASE_SERVICE_ROLE_KEY` **only server-side** ([default secrets](https://supabase.com/docs/guides/functions/secrets)); no SDK/downloaded runtime dependency or application secret is needed. It calls only `public.ww_submit_report`. The migration grants that RPC solely to `service_role`; private schema/tables/functions deny PUBLIC,anon,authenticated and direct service-role access. Both tables have forced RLS with only an owner policy. Migrations must run as trusted `postgres`. Keep `reporting_private` out of exposed Data API schemas. Never put service-role/secret keys or database passwords in app files, Git or chat.

Successful durable insert or identical retry returns **201 `{"accepted":true,"receipt":"<same-id>"}`**. Conflicting data under the same ID returns409. An atomic database advisory lock and primary key serialize duplicate, quota and limiter checks across Edge isolates. Global100 validated submissions/minute, including retries/conflicts; excess429/Retry-After60. Counts persist in PostgreSQL and saturate at101. Unlike the C# alternative's per-IP limiter, this is a shared limit: no IP/header fingerprint is read or stored. One caller can consume the shared allowance. Rate limiting happens after Edge invocation and cannot prevent invocation-quota exhaustion. No automatic retry/queue. Storage quota10000 reports returns503, never success.

Hourly Cron deletes reports aged30 days; submissions also remove overdue rows before processing. Rate counters older than2 minutes are cleaned on submission/hourly maintenance. Identical retries do not extend retention. Owner-only receipt deletion, in authenticated Dashboard SQL Editor:

```sql
select reporting_private.delete_report('RECEIPT_UUID'::uuid);
```

Returns true if removed, false if absent. No public deletion/list/admin endpoint. Validate deletion requests through the approved contact; a later explicitly submitted report can be stored again, as with the C# alternative. Operator must triage private reports and monitor quota, failures, Cron, provider logs and backups. Neither function code nor tables log/store raw IPs or request bodies as diagnostics; Supabase infrastructure still sees connection IPs and may retain metadata/errors. Before release, update/approve PRIVACY.md, offline/HTML disclosures and Play Data safety for the actual Supabase processor/log/backup/processing-region practices. No current app privacy/config resource was changed in this task.

## Local verification

Installed tools used: PostgreSQL17.11, Deno2.9.7, .NET10. No Supabase CLI/authentication or full Docker stack was needed for these focused tests.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File supabase/tests/Verify-Local.ps1
```

Creates/stops its own loopback-only trust-authenticated disposable PostgreSQL cluster under ignored `.cache/supabase-tests/`, not the owner's installed database. Applies storage migration as postgres and creates local Supabase-role equivalents. SQL assertions passed for validation, actual persistence/receipt, identical/conflicting retries, persistent rate limits, quota, receipt deletion,30-day expiry/fresh preservation, effective role denials and forced RLS. Six Deno tests passed, including8 concurrent real-database duplicate submissions and the **actual C# HttpReportSender serializer/consent/receipt/retry/conflict path** over local HTTP. The PostgREST transport boundary is adapted to psql; this does not prove hosted TLS, gateway authentication or deployed PostgREST. Function type/format/lint checks passed. Installed PostgreSQL lacks pg_cron, so the second migration's registration/scheduler execution remains a hosted acceptance check; the real expiry function itself was exercised locally.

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

4. Only after live acceptance: fill `src/WanderingWizard.App/Assets/reporting.json` with the endpoint above, approved developer contact, retention30 and hosted HTTPS privacy policy URL. Approve/regenerate/host the privacy policy as described above. A future separately authorised Android rebuild and real-device voluntary-report check are required to enable it in distributed binaries. **Existing APK/AAB remain reporting-unconfigured.** Do not embed any Supabase key in the app.

## Free plan availability

Supabase can pause Free projects after low database activity over7 days; resume is an owner action in the Dashboard ([official pausing guidance](https://supabase.com/docs/guides/platform/free-project-pausing)). Rare reports may not keep this project active. During a pause or quota exhaustion, reporting cannot promise acceptance; the existing client reports failure/unknown receipt while offline chat remains independent. Cleanup also cannot execute while the database is paused: overdue data is removed after resume on the next job/submission, so this is not a guaranteed30-day physical-deletion deadline during pauses. Monitor owner emails and verify Cron after resuming. The owner must decide whether this availability/retention behaviour is acceptable before publication; no upgrade/cost is authorised here. **No artificial keep-alive traffic is implemented or recommended.**
