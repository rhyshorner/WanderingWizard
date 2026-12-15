begin;
do $$ begin
  if current_user <> 'postgres' then raise exception 'Apply reporting migrations as trusted postgres owner'; end if;
end $$;

-- PostgREST GET executes this STABLE function in a read-only transaction.
-- No report/table access, counters, timestamps or database metadata are needed.
create function public.ww_reporting_health() returns boolean
language sql stable security invoker set search_path = '' as $$ select true; $$;
alter function public.ww_reporting_health() owner to postgres;
revoke all on function public.ww_reporting_health() from public, anon, authenticated, service_role;
grant execute on function public.ww_reporting_health() to service_role;
commit;
