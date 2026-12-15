\set ON_ERROR_STOP on
begin;
do $$
declare
  report jsonb := jsonb_build_object('id','11111111-1111-1111-1111-111111111111','response','A dragon guards the inbox.',
    'reason','Other','comments',null,'appVersion','0.2.0','modelVersion','Qwen2.5-1.5B-Instruct Q4_K_M');
  result jsonb;
  n integer;
begin
  if reporting_private.utf16_length('🐉') <> 2 then raise exception 'UTF16 mismatch'; end if;
  if reporting_private.valid_report(report || jsonb_build_object('response',repeat('🐉',1201))) is true then raise exception 'Oversize accepted'; end if;
  if reporting_private.valid_report(report || jsonb_build_object('response',U&'\0085\2003')) is true then raise exception 'Whitespace accepted'; end if;
  if reporting_private.valid_report(report - 'modelVersion') is true then raise exception 'Missing version accepted'; end if;
  if reporting_private.valid_report(report || '{"history":[]}'::jsonb) is true then raise exception 'Unknown data accepted'; end if;
  result := public.ww_submit_report(report);
  if result->>'status' <> '201' or result->>'receipt' <> report->>'id' then raise exception 'No correct receipt'; end if;
  if (select count(*) from reporting_private.reports) <> 1 then raise exception 'Not persisted'; end if;
  if public.ww_submit_report(report)->>'status' <> '201' then raise exception 'Retry failed'; end if;
  if public.ww_submit_report(report || '{"comments":"changed"}'::jsonb)->>'status' <> '409' then raise exception 'Conflict accepted'; end if;
  for n in 1..97 loop perform public.ww_submit_report(report); end loop;
  if public.ww_submit_report(report)->>'status' <> '429' then raise exception 'Rate not persistent'; end if;
  if (select attempts from reporting_private.rate_windows) <> 101 then raise exception 'Rate counter wrong'; end if;
  if (select count(*) from reporting_private.reports) <> 1 then raise exception 'Duplicate inserted'; end if;

  if not reporting_private.delete_report((report->>'id')::uuid) then raise exception 'Receipt deletion failed'; end if;
  if reporting_private.delete_report((report->>'id')::uuid) then raise exception 'Unknown receipt deleted'; end if;
  truncate reporting_private.rate_windows;
  perform public.ww_submit_report(report);
  update reporting_private.reports set received_at = now() - interval '30 days';
  if reporting_private.expire_reports() <> 1 then raise exception 'Expiry failed'; end if;
  perform public.ww_submit_report(report);
  if reporting_private.expire_reports() <> 0 then raise exception 'Fresh report expired'; end if;

  foreach n in array array[1,2] loop
    -- Test effective permissions, not only catalog flags.
    execute format('set local role %I', case n when 1 then 'anon' else 'authenticated' end);
    begin perform public.ww_submit_report(report); raise exception 'Unprivileged RPC allowed'; exception when insufficient_privilege then null; end;
    begin perform * from reporting_private.reports; raise exception 'Private read allowed'; exception when insufficient_privilege then null; end;
    begin insert into reporting_private.reports(id,payload) values ((report->>'id')::uuid,report); raise exception 'Private write allowed'; exception when insufficient_privilege then null; end;
    begin delete from reporting_private.reports; raise exception 'Private deletion allowed'; exception when insufficient_privilege then null; end;
    begin perform reporting_private.delete_report((report->>'id')::uuid); raise exception 'Delete function allowed'; exception when insufficient_privilege then null; end;
    begin perform reporting_private.expire_reports(); raise exception 'Expiry function allowed'; exception when insufficient_privilege then null; end;
    execute 'reset role';
  end loop;
  execute 'set local role service_role';
  if public.ww_submit_report(report)->>'status' <> '201' then raise exception 'Service RPC denied'; end if;
  begin perform * from reporting_private.reports; raise exception 'Service direct read allowed'; exception when insufficient_privilege then null; end;
  begin perform reporting_private.delete_report((report->>'id')::uuid); raise exception 'Service delete allowed'; exception when insufficient_privilege then null; end;
  execute 'reset role';

  -- Even accidental schema/table grants must not give client roles access past RLS.
  grant usage on schema reporting_private to anon;
  grant select, insert, delete on reporting_private.reports to anon;
  execute 'set local role anon';
  select count(*) into n from reporting_private.reports;
  if n <> 0 then raise exception 'RLS leaked report'; end if;
  delete from reporting_private.reports;
  get diagnostics n = row_count;
  if n <> 0 then raise exception 'RLS permitted deletion'; end if;
  execute 'reset role';
  if not (select relrowsecurity and relforcerowsecurity from pg_class where oid='reporting_private.reports'::regclass)
    then raise exception 'RLS not forced'; end if;

  truncate reporting_private.reports, reporting_private.rate_windows;
  insert into reporting_private.reports(id,payload)
    select id, report || jsonb_build_object('id',id::text) from (select gen_random_uuid() id from generate_series(1,10000)) s;
  if public.ww_submit_report(report)->>'status' <> '503' then raise exception 'Quota exceeded'; end if;
end;
$$;
rollback;
\echo 'Database validation/receipt/duplicate/rate/deletion/expiry/grants/RLS/quota assertions passed.'
