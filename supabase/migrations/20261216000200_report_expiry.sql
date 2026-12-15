-- This must succeed on the hosted project; don't silently omit automatic expiry.
begin;
create extension if not exists pg_cron with schema pg_catalog;
grant usage on schema cron to postgres;
grant all privileges on all tables in schema cron to postgres;
select cron.schedule('ww-expire-reports', '17 * * * *', 'select reporting_private.expire_reports();');
commit;
