param([Parameter(Mandatory=$true)][string]$Package, [string]$AndroidSdk = $env:ANDROID_HOME)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = Split-Path $PSScriptRoot -Parent
$packagePath = (Resolve-Path -LiteralPath $Package).Path
$manifest = Get-Content (Join-Path $root 'models/qwen15.json') -Raw | ConvertFrom-Json
$zip = [System.IO.Compression.ZipFile]::OpenRead($packagePath)
try {
    $native = @($zip.Entries | Where-Object { $_.FullName -match '(^|/)lib/[^/]+/[^/]+\.so$' })
    if (!$native.Count) { throw 'No native libraries in package.' }
    if (@($native | Where-Object { $_.FullName -notmatch '/?lib/arm64-v8a/' }).Count) { throw 'Unexpected native ABI.' }
    foreach ($required in @('libllama.so','libggml.so','libggml-base.so','libggml-cpu.so','libSkiaSharp.so')) {
        if (!@($native | Where-Object Name -eq $required).Count) { throw "Missing $required" }
    }
    $details = @()
    foreach ($entry in $native) {
        $stream = $entry.Open()
        $memory = New-Object System.IO.MemoryStream
        try { $stream.CopyTo($memory); $bytes = $memory.ToArray() } finally { $stream.Dispose(); $memory.Dispose() }
        if ($bytes[0] -ne 127 -or $bytes[1] -ne 69 -or $bytes[4] -ne 2 -or $bytes[5] -ne 1 -or [BitConverter]::ToUInt16($bytes,18) -ne 183) { throw "Not little-endian ARM64 ELF: $($entry.FullName)" }
        $offset = [BitConverter]::ToUInt64($bytes,32)
        $stride = [BitConverter]::ToUInt16($bytes,54)
        $count = [BitConverter]::ToUInt16($bytes,56)
        $loads = 0; $relro = $false; $writable = @(); $relroEnds = @()
        for ($i=0; $i -lt $count; $i++) {
            $position = [int]($offset + $i*$stride)
            $type = [BitConverter]::ToUInt32($bytes,$position)
            $address = [BitConverter]::ToUInt64($bytes,$position+16)
            $size = [BitConverter]::ToUInt64($bytes,$position+40)
            if ($type -eq 1) {
                $alignment = [BitConverter]::ToUInt64($bytes,$position+48)
                $fileOffset = [BitConverter]::ToUInt64($bytes,$position+8)
                if ($alignment -lt 16384 -or ($fileOffset % 16384) -ne ($address % 16384)) { throw "16 KB LOAD alignment failure: $($entry.FullName)" }
                $loads++
                if (([BitConverter]::ToUInt32($bytes,$position+4) -band 2) -ne 0) { $writable += @(@($address,($address+$size))) }
            }
            if ($type -eq 1685382482) {
                $relro = $true
                $relroEnds += ($address + $size)
            }
        }
        if (!$loads) { throw "No LOAD segments: $($entry.FullName)" }
        foreach ($end in $relroEnds) {
            $roundedEnd = [uint64]([math]::Ceiling($end / 16384.0) * 16384)
            foreach ($range in $writable) {
                if ($range[0] -lt $roundedEnd -and $range[1] -gt $end) { throw "RELRO rounding would protect later writable data: $($entry.FullName)" }
            }
        }
        $details += [pscustomobject]@{ library = $entry.FullName; loads = $loads; relro = $relro; aligned16K = $true }
    }
    $modelEntries = @($zip.Entries | Where-Object { $_.Name -eq $manifest.fileName })
    if ($modelEntries.Count -ne 1 -or $modelEntries[0].Length -ne $manifest.sizeBytes) { throw 'Bundled model missing, duplicated or wrong size.' }
    $modelStream = $modelEntries[0].Open()
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try { $hash = ([BitConverter]::ToString($sha.ComputeHash($modelStream))).Replace('-','').ToLowerInvariant() } finally { $sha.Dispose(); $modelStream.Dispose() }
    if ($hash -ne $manifest.sha256) { throw 'Packaged model checksum mismatch.' }
    if ([System.IO.Path]::GetExtension($packagePath) -eq '.aab' -and $modelEntries[0].FullName -notlike 'wizard_model/assets/*') { throw 'AAB model must be in install-time wizard_model asset pack.' }
    $details | Format-Table -AutoSize
    Write-Host "Verified ARM64 natives/ELF/RELRO and model SHA-256 in $packagePath"
} finally { $zip.Dispose() }
if ([System.IO.Path]::GetExtension($packagePath) -eq '.apk') {
    if (!$AndroidSdk) { throw 'Set ANDROID_HOME to check APK ZIP alignment and manifest.' }
    $tools = Get-ChildItem (Join-Path $AndroidSdk 'build-tools') -Directory | Sort-Object Name -Descending | Select-Object -First 1
    & (Join-Path $tools.FullName 'zipalign.exe') -c -P 16 4 $packagePath
    if ($LASTEXITCODE) { throw 'APK ZIP alignment failed.' }
    $badging = & (Join-Path $tools.FullName 'aapt2.exe') dump badging $packagePath
    if ($LASTEXITCODE) { throw 'Cannot inspect Android manifest.' }
    $unexpectedPermissions = @($badging | Where-Object { $_ -match 'uses-permission:' -and $_ -notmatch "(com\.rhyshorner\.wanderingwizard\.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION|android\.permission\.INTERNET)'" })
    if ($unexpectedPermissions.Count) { throw "Unexpected Android permission: $unexpectedPermissions" }
    if (!($badging -match "targetSdkVersion:'36'")) { throw 'Unexpected target SDK.' }
    Write-Host 'APK target API 36, no unexpected permissions (INTERNET for confirmed reports and AndroidX private receiver permission allowed), ZIP 16 KB alignment passed.'
}
