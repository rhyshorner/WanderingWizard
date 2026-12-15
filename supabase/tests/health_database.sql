\set ON_ERROR_STOP on
begin read only;
do $$
declare principal text;
begin
  if current_setting('transaction_read_only') <> 'on' then raise exception 'Health test must be read-only'; end if;
  if (select provolatile <> 's' or prosecdef from pg_proc where oid='public.ww_reporting_health()'::regprocedure)
    then raise exception 'Health function must be STABLE/security invoker'; end if;
  foreach principal in array array['anon','authenticated'] loop
    execute format('set local role %I',principal);
    begin
      perform public.ww_reporting_health();
      raise exception 'Client health RPC access allowed';
    exception when insufficient_privilege then null;
    end;
    execute 'reset role';
  end loop;
  execute 'set local role service_role';
  if public.ww_reporting_health() is not true then raise exception 'Database health failed'; end if;
  execute 'reset role';
  if has_schema_privilege('service_role','reporting_private','USAGE')
     or has_table_privilege('service_role','reporting_private.reports','SELECT')
     then raise exception 'Health must not grant report access'; end if;
  if exists(select from reporting_private.reports) or exists(select from reporting_private.rate_windows)
    then raise exception 'Health created report/rate state'; end if;
end;
$$;
rollback;
\echo 'Health RPC read-only execution, role denials and unchanged private grants/state passed.'
