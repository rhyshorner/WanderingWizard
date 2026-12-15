param([Parameter(Mandatory=$true)][string]$Directory)
$ErrorActionPreference = 'Stop'
$resolved = (Resolve-Path -LiteralPath $Directory).Path
foreach ($line in Get-Content -LiteralPath (Join-Path $resolved 'SHA256SUMS.txt')) {
    if ($line -notmatch '^([0-9a-f]{64})  ([^/\\]+)$') { throw 'Invalid checksum list.' }
    $expected = $Matches[1]; $fileName = $Matches[2]
    $actual = (Get-FileHash -LiteralPath (Join-Path $resolved $fileName) -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($actual -ne $expected) { throw "Release checksum mismatch: $fileName" }
    Write-Host "Verified $fileName"
}
