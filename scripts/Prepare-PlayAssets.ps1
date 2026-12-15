# Format conversion only: retain the original artwork, emit Play's required opaque 24-bit feature PNG.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot -Parent
$source = [System.Drawing.Image]::FromFile((Join-Path $root 'assets/store/feature-1024x500.png'))
$target = New-Object System.Drawing.Bitmap(1024,500,([System.Drawing.Imaging.PixelFormat]::Format24bppRgb))
$graphics = [System.Drawing.Graphics]::FromImage($target)
try {
    $graphics.DrawImageUnscaled($source,0,0)
    $target.Save((Join-Path $root 'assets/store/feature-1024x500-play.png'),[System.Drawing.Imaging.ImageFormat]::Png)
} finally { $graphics.Dispose(); $target.Dispose(); $source.Dispose() }
Write-Host 'Prepared opaque 24-bit Play feature graphic from unchanged original artwork.'
