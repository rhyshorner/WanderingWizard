param([string]$Output = 'artifacts/notices')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$destination = [System.IO.Path]::GetFullPath((Join-Path $root $Output))
New-Item -ItemType Directory -Force $destination | Out-Null
$packages = @{}
foreach ($project in @('WanderingWizard.Core','WanderingWizard.Inference','WanderingWizard.App','WanderingWizard.Desktop','WanderingWizard.Android')) {
    $assetsPath = Join-Path $root "src/$project/obj/project.assets.json"
    if (!(Test-Path -LiteralPath $assetsPath)) { throw "Restore $project first." }
    $assets = Get-Content -LiteralPath $assetsPath -Raw | ConvertFrom-Json
    $packageRoot = $assets.packageFolders.PSObject.Properties.Name | Select-Object -First 1
    foreach ($library in $assets.libraries.PSObject.Properties) {
        if ($library.Value.type -ne 'package' -or $packages.ContainsKey($library.Name)) { continue }
        $directory = Join-Path $packageRoot $library.Value.path
        $nuspec = Get-ChildItem -LiteralPath $directory -Filter '*.nuspec' | Select-Object -First 1
        [xml]$xml = Get-Content -LiteralPath $nuspec.FullName -Raw
        $metadata = $xml.package.metadata
        $licenseValue = if ($metadata.license) { $metadata.license.InnerText } else { [string]$metadata.licenseUrl }
        $entry = [ordered]@{ package = $library.Name; license = $licenseValue; licenseType = [string]$metadata.license.type; authors = [string]$metadata.authors; copyright = [string]$metadata.copyright; projectUrl = [string]$metadata.projectUrl; repository = [string]$metadata.repository.url; repositoryCommit = [string]$metadata.repository.commit; contentHash = $library.Value.sha512 }
        $packages[$library.Name] = [pscustomobject]$entry
        $safeName = $library.Name.Replace('/','-')
        $entry | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $destination "$safeName.json") -Encoding UTF8
        if ($metadata.license.type -eq 'file') {
            $licensePath = Join-Path $directory $licenseValue
            if (!(Test-Path -LiteralPath $licensePath)) { throw "Missing licence file for $($library.Name)" }
            Copy-Item -LiteralPath $licensePath -Destination (Join-Path $destination "$safeName-LICENSE.txt") -Force
        }
        # Native/font packages often carry additional notices beyond the package SPDX expression.
        Get-ChildItem -LiteralPath $directory -File -Recurse | Where-Object { $_.Name -match '^(LICENSE|LICENCE|COPYING|NOTICE|THIRD.?PARTY|OFL)' -and $_.Extension -notin @('.dll','.so','.pdb') } | ForEach-Object {
            $relative = $_.FullName.Substring($directory.Length).TrimStart('\','/').Replace('\','_').Replace('/','_')
            Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $destination "$safeName-$relative") -Force
        }
    }
}
$inventory = @($packages.Values | Sort-Object package)
$inventory | ConvertTo-Json -Depth 6 | Set-Content (Join-Path $destination 'inventory.json') -Encoding UTF8
$inventory | Export-Csv (Join-Path $destination 'inventory.csv') -NoTypeInformation -Encoding UTF8
# Full common SPDX texts plus each package's upstream copyright/author metadata.
Copy-Item -LiteralPath (Join-Path $root 'LICENSE') -Destination (Join-Path $destination 'Application-MIT.txt') -Force
Get-ChildItem -LiteralPath (Join-Path $root 'docs/licenses') -File | ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination $destination -Force }
Write-Host "Exported $($inventory.Count) dependency records and available upstream notices to $destination"
