param([string]$MakeAppx = '', [string]$VcRedistDirectory = '', [switch]$StoreCandidate)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$output = Join-Path $root 'artifacts/windows'
$publish = Join-Path $output 'portable'
New-Item -ItemType Directory -Force $output | Out-Null
$manifest = Get-Content (Join-Path $root 'models/qwen15.json') -Raw | ConvertFrom-Json
$model = Join-Path $root "models/$($manifest.fileName)"
if (!(Test-Path -LiteralPath $model)) { throw 'Run scripts/Get-Models.ps1 first.' }
if ((Get-FileHash -LiteralPath $model -Algorithm SHA256).Hash.ToLowerInvariant() -ne $manifest.sha256) { throw 'Model checksum mismatch.' }
& dotnet publish (Join-Path $root 'src/WanderingWizard.Desktop') -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -p:PublishTrimmed=false -o $publish
if ($LASTEXITCODE) { throw 'Windows publish failed.' }
if (!$VcRedistDirectory) {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    if (Test-Path -LiteralPath $vswhere) {
        $vs = & $vswhere -latest -products '*' -property installationPath
        $candidates = Get-ChildItem (Join-Path $vs 'VC/Redist/MSVC') -Directory -ErrorAction SilentlyContinue | Where-Object Name -match '^14\.' | Sort-Object Name -Descending
        if ($candidates) { $VcRedistDirectory = (Get-ChildItem (Join-Path $candidates[0].FullName 'x64') -Directory | Where-Object Name -match '\.CRT$' | Select-Object -First 1).FullName }
    }
}
if (!$VcRedistDirectory -or !(Test-Path -LiteralPath "$VcRedistDirectory/msvcp140.dll")) { throw 'Pass -VcRedistDirectory pointing to the licensed Visual Studio x64 Redist/MSVC CRT directory. Do not copy system DLLs.' }
foreach ($dll in @('msvcp140.dll','msvcp140_1.dll','msvcp140_2.dll','msvcp140_atomic_wait.dll','vcruntime140.dll','vcruntime140_1.dll')) {
    Copy-Item -LiteralPath (Join-Path $VcRedistDirectory $dll) -Destination $publish -Force
}
& (Join-Path $PSScriptRoot 'Export-DependencyNotices.ps1') -Output 'artifacts/windows/portable/notices'
Copy-Item -Path (Join-Path $root 'LICENSE'),(Join-Path $root 'PRIVACY.md'),(Join-Path $root 'THIRD_PARTY_NOTICES.md') -Destination $publish -Force
$zip = Join-Path $output 'WanderingWizard-0.1.0-win-x64-portable.zip'
Add-Type -AssemblyName System.IO.Compression.FileSystem
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip }
[System.IO.Compression.ZipFile]::CreateFromDirectory($publish,$zip,[System.IO.Compression.CompressionLevel]::Fastest,$false)
if (!$MakeAppx) {
    $sdk = Get-ChildItem (Join-Path ${env:ProgramFiles(x86)} 'Windows Kits/10/bin') -Directory | Where-Object Name -match '^10\.' | Sort-Object Name -Descending | Select-Object -First 1
    if ($sdk) { $MakeAppx = Join-Path $sdk.FullName 'x64/makeappx.exe' }
}
if (!$MakeAppx -or !(Test-Path -LiteralPath $MakeAppx)) { throw 'Windows SDK MakeAppx.exe is required for the unsigned MSIX. Portable ZIP was produced.' }
# Reuse portable directory as staging without another 1 GB model copy.
$assetOutput = Join-Path $publish 'Assets'
New-Item -ItemType Directory -Force $assetOutput | Out-Null
foreach ($asset in @(@(50,'StoreLogo'),@(150,'Square150x150Logo'),@(44,'Square44x44Logo'))) {
    Copy-Item -LiteralPath (Join-Path $root "src/WanderingWizard.App/Assets/wizard-$($asset[0]).png") -Destination (Join-Path $assetOutput "$($asset[1]).png") -Force
}
Copy-Item -LiteralPath (Join-Path $root 'packaging/windows/AppxManifest.xml') -Destination $publish -Force
if (!$StoreCandidate) {
    $manifestPath = Join-Path $publish 'AppxManifest.xml'
    [xml]$msixManifest = Get-Content -LiteralPath $manifestPath -Raw
    $msixManifest.Package.Identity.Publisher += ', OID.2.25.311729368913984317654407730594956997722=1'
    $msixManifest.Save($manifestPath)
}
& $MakeAppx pack /d $publish /p (Join-Path $output 'WanderingWizard-0.1.0-win-x64-unsigned.msix') /o *> (Join-Path $output 'makeappx.log')
if ($LASTEXITCODE) { throw 'MSIX validation/packaging failed.' }
Get-ChildItem -LiteralPath $output -File | Where-Object Extension -in @('.zip','.msix') | Get-FileHash -Algorithm SHA256 | ForEach-Object { "$($_.Hash.ToLowerInvariant())  $([System.IO.Path]::GetFileName($_.Path))" } | Set-Content (Join-Path $output 'SHA256SUMS.txt') -Encoding ASCII
Write-Host "Unsigned testing artifacts: $output. No production signing or installation performed."
