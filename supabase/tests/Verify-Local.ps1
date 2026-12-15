param([string]$PostgresBin = 'C:\Program Files\PostgreSQL\17\bin', [string]$Deno = 'deno')
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Push-Location $root
$data = $null
$started = $false
try {
    $cache = Join-Path $root '.cache/supabase-tests'
    New-Item -ItemType Directory -Force $cache | Out-Null
    $data = Join-Path $cache ([Guid]::NewGuid().ToString('N'))
    # A new disposable cluster only; never use a hosted connection string or the owner's installed database.
    & (Join-Path $PostgresBin 'initdb.exe') -D $data -U postgres --encoding=UTF8 --locale=C --auth=trust *> (Join-Path $cache 'initdb.log')
    if ($LASTEXITCODE) { throw 'Local initdb failed; see ignored .cache/supabase-tests/initdb.log.' }
    $listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback,0)
    $listener.Start()
    $pgPort = $listener.LocalEndpoint.Port
    $listener.Stop()
    & (Join-Path $PostgresBin 'pg_ctl.exe') start -D $data -l (Join-Path $data 'server.log') -o "-h 127.0.0.1 -p $pgPort" -w
    if ($LASTEXITCODE) { throw 'Local PostgreSQL failed to start.' }
    $started = $true
    $env:WW_TEST_PSQL = Join-Path $PostgresBin 'psql.exe'
    $env:WW_TEST_PGPORT = [string]$pgPort
    $pgArgs = @('-X','-h','127.0.0.1','-p',"$pgPort",'-U','postgres','-d','postgres','-v','ON_ERROR_STOP=1')
    & $env:WW_TEST_PSQL @pgArgs -c 'create role anon nologin; create role authenticated nologin; create role service_role nologin bypassrls; grant usage on schema public to service_role;'
    if ($LASTEXITCODE) { throw 'Local role setup failed.' }
    & $env:WW_TEST_PSQL @pgArgs -f supabase/migrations/20261216000100_private_reports.sql
    if ($LASTEXITCODE) { throw 'Storage migration failed.' }
    & $env:WW_TEST_PSQL @pgArgs -f supabase/migrations/20261216000300_reporting_health.sql
    if ($LASTEXITCODE) { throw 'Health migration failed.' }
    & $env:WW_TEST_PSQL @pgArgs -f supabase/tests/health_database.sql
    if ($LASTEXITCODE) { throw 'Read-only health assertions failed.' }
    & $env:WW_TEST_PSQL @pgArgs -f supabase/tests/database.sql
    if ($LASTEXITCODE) { throw 'Database assertions failed.' }
    dotnet restore supabase/tests/client-contract --ignore-failed-sources
    if ($LASTEXITCODE) { throw 'Client fixture restore failed.' }
    & $Deno check supabase/functions/submit-report/index.ts
    if ($LASTEXITCODE) { throw 'Edge Function type check failed.' }
    & $Deno test --allow-net=127.0.0.1 --allow-run --allow-env supabase/tests
    if ($LASTEXITCODE) { throw 'Function/client integration tests failed.' }
    node --test supabase/tests/check-health-workflow.cjs
    if ($LASTEXITCODE) { throw 'Health workflow tests failed.' }
    Write-Output 'PASS: real local PostgreSQL + Edge handler + C# client. Hosted gateway and pg_cron not exercised.'
} finally {
    if ($started) { & (Join-Path $PostgresBin 'pg_ctl.exe') stop -D $data -m fast -w }
    Remove-Item Env:WW_TEST_PSQL -ErrorAction SilentlyContinue
    Remove-Item Env:WW_TEST_PGPORT -ErrorAction SilentlyContinue
    Pop-Location
}
