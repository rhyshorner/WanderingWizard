param([string]$AndroidSdk = $env:ANDROID_HOME, [string]$JavaSdk = $env:JAVA_HOME, [switch]$BundleOnly, [switch]$RequireConfiguredReporting)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if (!$AndroidSdk) { throw 'Set ANDROID_HOME or pass -AndroidSdk.' }
if (!$JavaSdk) { throw 'Set JAVA_HOME to JDK 21 or pass -JavaSdk.' }
$project = Join-Path $root 'src/WanderingWizard.Android'
$version = '0.2.0'
& (Join-Path $PSScriptRoot 'New-PrivacyHtml.ps1')
$output = Join-Path $root "artifacts/android/play-$version"
New-Item -ItemType Directory -Force $output,(Join-Path $root '.cache/android') | Out-Null
$model = Get-Content (Join-Path $root 'models/qwen15.json') -Raw | ConvertFrom-Json
if ((Get-FileHash -LiteralPath (Join-Path $root "models/$($model.fileName)") -Algorithm SHA256).Hash.ToLowerInvariant() -ne $model.sha256) { throw 'Model integrity failure.' }
# Standard .NET debug signing only; the ignored test keystore is never a production identity.
if ($RequireConfiguredReporting) {
    $reporting = Get-Content (Join-Path $root 'src/WanderingWizard.App/Assets/reporting.json') -Raw | ConvertFrom-Json
    $uri = $null
    $privacyUri = $null
    if (![Uri]::TryCreate($reporting.endpoint,[UriKind]::Absolute,[ref]$uri) -or $uri.Scheme -ne 'https' -or $uri.UserInfo -or $uri.Query -or $uri.Fragment -or $uri.IsLoopback -or $uri.Host -match '(?i)(\.(test|invalid|localhost)$|(^|\.)example\.(com|net|org)$)' -or !$reporting.developerContact -or $reporting.developerContact -match '(?i)(example|TODO|OWNER_)' -or $reporting.retentionDays -lt 1 -or $reporting.retentionDays -gt 90) {
        throw 'Configure an approved live HTTPS reporting endpoint, developer privacy contact and 1-90 day retention before a public candidate.'
    }
    if (![Uri]::TryCreate($reporting.privacyPolicyUrl,[UriKind]::Absolute,[ref]$privacyUri) -or $privacyUri.Scheme -ne 'https' -or $privacyUri.IsLoopback -or $privacyUri.Host -match '(?i)(\.(test|invalid|localhost)$|(^|\.)example\.(com|net|org)$)') { throw 'Configure the approved hosted HTTPS privacy policy URL.' }
} else { Write-Warning 'Unsigned candidate only. Unconfigured reporting/contact/deployment remain mandatory release blockers.' }
if (!$BundleOnly) {
& dotnet build $project -c Debug -p:AndroidPackageFormats=apk "-p:AndroidSdkDirectory=$AndroidSdk" "-p:JavaSdkDirectory=$JavaSdk"
if ($LASTEXITCODE) { throw 'Development APK build failed.' }
$apk = Join-Path $project 'bin/Debug/net10.0-android36.0/android-arm64/com.rhyshorner.wanderingwizard-Signed.apk'
Copy-Item -LiteralPath $apk -Destination (Join-Path $output "WanderingWizard-$version-arm64-debug.apk") -Force
}
# Install-time model pack keeps the ~986 MB GGUF out of Play's base module.
& dotnet publish $project -c Release -p:AndroidPackageFormats=aab -p:WizardAssetPack=true "-p:AndroidSdkDirectory=$AndroidSdk" "-p:JavaSdkDirectory=$JavaSdk"
if ($LASTEXITCODE) { throw 'Release AAB build failed.' }
$bundle = Join-Path $project 'bin/Release/net10.0-android36.0/android-arm64/com.rhyshorner.wanderingwizard.aab'
Copy-Item -LiteralPath $bundle -Destination (Join-Path $output "WanderingWizard-$version-arm64-unsigned.aab") -Force
& (Join-Path $PSScriptRoot 'Export-DependencyNotices.ps1') -Output "artifacts/android/play-$version/notices"
Get-ChildItem -LiteralPath $output -File | Where-Object Extension -in @('.apk','.aab') | Get-FileHash -Algorithm SHA256 | ForEach-Object { "$($_.Hash.ToLowerInvariant())  $([System.IO.Path]::GetFileName($_.Path))" } | Set-Content (Join-Path $output 'SHA256SUMS.txt') -Encoding ASCII
Write-Host "Artifacts: $output. AAB is unsigned; no production signing, deployment or submission performed."
