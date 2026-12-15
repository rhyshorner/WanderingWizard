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
| Scheduled expiry | Both migration versions present. pg_cron 1.6.4; job 1 active, `17 * * * *`, timezone GMT, database/user postgres, command `select reporting_private.expire_reports();`. `cron.job_run_details` had **no runs** in both initial and final queries. Scheduled execution is outstanding, not passed. |

Synthetic run `f5d18c085bd643bda38c7b3fd4379705`; deleted receipts `1b20c967-a897-4564-ad93-1585f2b74651` and `5eab1349-3c9a-4242-ab68-5846693c4142`. Requests contained only invented fantasy text. Public key was held in process memory; credentials were not printed or committed. Temporary fixture/logs are ignored under `.cache/hosted-acceptance/`.

## Outstanding checks

After the next natural hourly run (first due after this check: 09:17 AEDT / 22:17 UTC), inspect actual history in the authenticated SQL Editor or `supabase db query --remote=ioaeedofjucocjetdkmb --read-only`:

```sql
select d.runid, d.status, d.return_message, d.start_time, d.end_time
from cron.job_run_details d
join cron.job j using (jobid)
where j.jobname = 'ww-expire-reports'
order by d.start_time desc
limit 5;
```

Require an actual `succeeded` result; investigate missing/failed runs before marking scheduler acceptance complete. No schedule change or keep-alive traffic was used to manufacture evidence. Free-plan pauses still interrupt availability and delay expiry as described in [README.md](README.md).

Current APK/AAB reporting remains unconfigured. Approved developer contact/privacy/processor/retention disclosures, future authorised application configuration/rebuild and physical-device voluntary reporting acceptance remain separate release gates. This check does not establish uptime or store readiness.
