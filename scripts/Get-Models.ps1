param([ValidateSet('qwen25','qwen3','qwen15','qwen17','qwen35','all')][string]$Model = 'qwen15')
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$root = Split-Path $PSScriptRoot -Parent
$names = if ($Model -eq 'all') { @('qwen25','qwen3','qwen15') } else { @($Model) }
foreach ($name in $names) {
    $manifest = Get-Content (Join-Path $root "models/$name.json") -Raw | ConvertFrom-Json
    $target = Join-Path $root "models/$($manifest.fileName)"
    if (!(Test-Path -LiteralPath $target)) {
        $partial = "$target.partial"
        $url = "https://huggingface.co/$($manifest.repository)/resolve/$($manifest.revision)/$($manifest.fileName)"
        Write-Host "Acquiring $($manifest.id) ($($manifest.sizeBytes) bytes)..."
        Invoke-WebRequest $url -OutFile $partial -UseBasicParsing
        if ((Get-Item -LiteralPath $partial).Length -ne $manifest.sizeBytes -or (Get-FileHash -LiteralPath $partial -Algorithm SHA256).Hash.ToLowerInvariant() -ne $manifest.sha256) {
            throw "Integrity failure for $name. The untrusted partial file has not been installed."
        }
        Move-Item -LiteralPath $partial -Destination $target -Force
    }
    if ((Get-Item -LiteralPath $target).Length -ne $manifest.sizeBytes -or (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash.ToLowerInvariant() -ne $manifest.sha256) { throw "Integrity failure: $target" }
    Write-Host "Verified $($manifest.id): $($manifest.sha256)"
}
