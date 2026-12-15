-- Only this project's reporting objects are changed. Never grant clients table access.
begin;
do $$ begin
  if current_user <> 'postgres' then raise exception 'Apply reporting migrations as trusted postgres owner'; end if;
end $$;
create schema reporting_private authorization postgres;
revoke all on schema reporting_private from public, anon, authenticated, service_role;
alter default privileges for role postgres in schema reporting_private
  revoke all on tables from public, anon, authenticated, service_role;
alter default privileges for role postgres in schema reporting_private
  revoke execute on functions from public, anon, authenticated, service_role;

-- Match .NET String.Length (UTF-16 units), including non-BMP characters.
create function reporting_private.utf16_length(value text) returns integer
language sql immutable strict set search_path = '' as $$
  select coalesce(sum(case when ascii(c) > 65535 then 2 else 1 end), 0)::integer
  from regexp_split_to_table(value, '') as c;
$$;

create function reporting_private.valid_report(value jsonb) returns boolean
language plpgsql immutable set search_path = '' as $$
declare
  k text;
  response_text text;
begin
  if jsonb_typeof(value) is distinct from 'object' then return false; end if;
  for k in select jsonb_object_keys(value) loop
    if k not in ('id', 'response', 'reason', 'comments', 'appVersion', 'modelVersion') then return false; end if;
  end loop;
  if jsonb_typeof(value->'id') is distinct from 'string'
     or (value->>'id') !~* '^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$'
     or (value->>'id')::uuid = '00000000-0000-0000-0000-000000000000'::uuid then return false; end if;
  if jsonb_typeof(value->'response') is distinct from 'string' then return false; end if;
  response_text := value->>'response';
  -- Exact .NET Char.IsWhiteSpace set; BOM/zero-width characters are not whitespace.
  if length(translate(response_text, U&'\0009\000A\000B\000C\000D\0020\0085\00A0\1680\2000\2001\2002\2003\2004\2005\2006\2007\2008\2009\200A\2028\2029\202F\205F\3000', '')) = 0
     or reporting_private.utf16_length(response_text) > 2400 then return false; end if;
  if jsonb_typeof(value->'reason') is distinct from 'string'
     or (value->>'reason') not in ('Dangerous','Hateful','SexualOrChildSafety','Misleading','Copyright','Other') then return false; end if;
  if value ? 'comments' and value->'comments' <> 'null'::jsonb then
    if jsonb_typeof(value->'comments') <> 'string'
       or reporting_private.utf16_length(value->>'comments') > 500 then return false; end if;
  end if;
  return jsonb_typeof(value->'appVersion') = 'string' and value->>'appVersion' = '0.2.0'
     and jsonb_typeof(value->'modelVersion') = 'string' and value->>'modelVersion' = 'Qwen2.5-1.5B-Instruct Q4_K_M';
exception when invalid_text_representation then return false;
end;
$$;

create table reporting_private.reports (
  id uuid primary key,
  received_at timestamptz not null default now(),
  payload jsonb not null check (reporting_private.valid_report(payload) is true),
  check ((payload->>'id')::uuid = id)
);
create index reports_received_at on reporting_private.reports(received_at);
create table reporting_private.rate_windows (
  minute timestamptz primary key,
  attempts integer not null check (attempts between 1 and 101)
);
alter table reporting_private.reports enable row level security;
alter table reporting_private.reports force row level security;
alter table reporting_private.rate_windows enable row level security;
alter table reporting_private.rate_windows force row level security;
-- Only the trusted owner may operate these tables; no client policies exist.
create policy owner_only on reporting_private.reports to postgres using (true) with check (true);
create policy owner_only on reporting_private.rate_windows to postgres using (true) with check (true);
revoke all on all tables in schema reporting_private from public, anon, authenticated, service_role;

create function reporting_private.expire_reports() returns bigint
language plpgsql security definer set search_path = '' as $$
declare removed bigint;
begin
  perform pg_advisory_xact_lock(18217, 1);
  delete from reporting_private.reports where received_at <= now() - interval '30 days';
  get diagnostics removed = row_count;
  delete from reporting_private.rate_windows where minute < date_trunc('minute', now()) - interval '2 minutes';
  return removed;
end;
$$;

create function reporting_private.delete_report(receipt uuid) returns boolean
language plpgsql security definer set search_path = '' as $$
begin
  perform pg_advisory_xact_lock(18217, 1);
  delete from reporting_private.reports where id = receipt;
  return found;
end;
$$;

-- A single atomic RPC serializes quota, rate checks and receipt idempotency across isolates.
create function public.ww_submit_report(p_report jsonb) returns jsonb
language plpgsql security definer set search_path = '' as $$
declare
  report_id uuid;
  canonical jsonb;
  existing jsonb;
  attempts_now integer;
begin
  if reporting_private.valid_report(p_report) is not true then return jsonb_build_object('status', 400); end if;
  report_id := (p_report->>'id')::uuid;
  canonical := p_report || jsonb_build_object('id', report_id::text, 'comments', coalesce(p_report->'comments', 'null'::jsonb));
  perform pg_advisory_xact_lock(18217, 1);
  perform reporting_private.expire_reports();
  insert into reporting_private.rate_windows as w (minute, attempts)
    values (date_trunc('minute', now()), 1)
    on conflict (minute) do update set attempts = least(w.attempts + 1, 101)
    returning attempts into attempts_now;
  if attempts_now > 100 then return jsonb_build_object('status', 429); end if;
  select payload into existing from reporting_private.reports where id = report_id;
  if found then
    if existing <> canonical then return jsonb_build_object('status', 409); end if;
    return jsonb_build_object('status', 201, 'receipt', report_id);
  end if;
  if (select count(*) from reporting_private.reports) >= 10000 then return jsonb_build_object('status', 503); end if;
  insert into reporting_private.reports(id, payload) values (report_id, canonical);
  return jsonb_build_object('status', 201, 'receipt', report_id);
end;
$$;

alter function public.ww_submit_report(jsonb) owner to postgres;
revoke all on function public.ww_submit_report(jsonb) from public, anon, authenticated, service_role;
grant execute on function public.ww_submit_report(jsonb) to service_role;
revoke execute on all functions in schema reporting_private from public, anon, authenticated, service_role;
commit;
