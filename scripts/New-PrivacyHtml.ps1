$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$source = Get-Content -LiteralPath (Join-Path $root 'PRIVACY.md') -Raw -Encoding UTF8
$paragraphs = @()
foreach ($block in ($source -split '\r?\n\s*\r?\n')) {
    $value = [System.Net.WebUtility]::HtmlEncode(($block -replace '\*\*','').Trim())
    # Link plain policy addresses after encoding; only HTTPS and mailto links are emitted.
    $value = [regex]::Replace($value, 'https://[A-Za-z0-9./_-]+', {
        param($match)
        $url = $match.Value.TrimEnd('.')
        '<a href="' + $url + '">' + $url + '</a>' + $match.Value.Substring($url.Length)
    })
    $value = [regex]::Replace($value, '[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}', {
        param($match)
        '<a href="mailto:' + $match.Value + '">' + $match.Value + '</a>'
    })
    if ($value.StartsWith('## ')) { $paragraphs += '<h2>' + $value.Substring(3) + '</h2>' }
    elseif ($value.StartsWith('# ')) { $paragraphs += '<h1>' + $value.Substring(2) + '</h1>' }
    elseif ($value) { $paragraphs += '<p>' + $value + '</p>' }
}
$html = '<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>The Wandering Wizard &mdash; Privacy policy</title><style>body{max-width:760px;margin:40px auto;padding:0 24px;font:18px/1.65 system-ui,sans-serif;color:#17271f;background:#fbf8ef}h1,h2{line-height:1.25}h2{margin-top:2em}p{overflow-wrap:anywhere}</style></head><body><main>' + ($paragraphs -join "`n") + '</main></body></html>'
[System.IO.File]::WriteAllText((Join-Path $root 'docs/store/privacy.html'),$html,[System.Text.UTF8Encoding]::new($false))
Copy-Item -LiteralPath (Join-Path $root 'PRIVACY.md') -Destination (Join-Path $root 'src/WanderingWizard.App/Assets/privacy.txt') -Force
Write-Host 'Generated standalone privacy.html and bundled policy. Owner approval and public hosting remain separate steps.'
