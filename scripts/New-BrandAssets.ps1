# Original vector artwork; Windows System.Drawing renders platform variants, no external assets.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot -Parent
$output = Join-Path $root 'src/WanderingWizard.App/Assets'
New-Item -ItemType Directory -Force $output | Out-Null
foreach ($size in @(44,50,128,150,256,310,512)) {
    $bitmap = New-Object System.Drawing.Bitmap($size,$size)
    $g = [System.Drawing.Graphics]::FromImage($bitmap)
    try {
        $g.SmoothingMode = 'AntiAlias'
        $g.ScaleTransform(($size/512.0),($size/512.0))
        $g.Clear([System.Drawing.ColorTranslator]::FromHtml('#14271e'))
        $ring = New-Object System.Drawing.Pen([System.Drawing.ColorTranslator]::FromHtml('#607354'),7)
        $gold = New-Object System.Drawing.Pen([System.Drawing.ColorTranslator]::FromHtml('#d9ba78'),23)
        $staff = New-Object System.Drawing.Pen([System.Drawing.ColorTranslator]::FromHtml('#e8dfc8'),17)
        $brush = New-Object System.Drawing.SolidBrush([System.Drawing.ColorTranslator]::FromHtml('#d9ba78'))
        try {
            $gold.StartCap = 'Round'; $gold.EndCap = 'Round'; $staff.StartCap = 'Round'; $staff.EndCap = 'Round'
            $g.DrawEllipse($ring,56,56,400,400)
            $path = New-Object System.Drawing.Drawing2D.GraphicsPath
            try { $path.AddBezier(154,373,149,299,274,293,264,228); $path.AddBezier(264,228,259,200,226,195,237,158); $g.DrawPath($gold,$path) } finally { $path.Dispose() }
            $g.DrawLine($staff,321,155,321,348)
            [System.Drawing.PointF[]]$star = @((New-Object System.Drawing.PointF(321,93)),(New-Object System.Drawing.PointF(334,128)),(New-Object System.Drawing.PointF(369,141)),(New-Object System.Drawing.PointF(334,154)),(New-Object System.Drawing.PointF(321,189)),(New-Object System.Drawing.PointF(308,154)),(New-Object System.Drawing.PointF(273,141)),(New-Object System.Drawing.PointF(308,128)))
            $g.FillPolygon($brush,$star); $g.FillEllipse($brush,159,165,14,14); $g.FillEllipse($brush,370,279,10,10)
        } finally { $ring.Dispose(); $gold.Dispose(); $staff.Dispose(); $brush.Dispose() }
        $bitmap.Save((Join-Path $output "wizard-$size.png"),[System.Drawing.Imaging.ImageFormat]::Png)
    } finally { $g.Dispose(); $bitmap.Dispose() }
}
$icon = [System.IO.File]::Create((Join-Path $output 'wizard.ico'))
$writer = New-Object System.IO.BinaryWriter($icon)
try {
    $sizes = @(44,128,256)
    $writer.Write([uint16]0); $writer.Write([uint16]1); $writer.Write([uint16]$sizes.Count)
    $offset = 6 + 16*$sizes.Count
    foreach ($size in $sizes) {
        $bytes = [System.IO.File]::ReadAllBytes((Join-Path $output "wizard-$size.png"))
        $dimension = if ($size -eq 256) { 0 } else { $size }
        $writer.Write([byte]$dimension); $writer.Write([byte]$dimension); $writer.Write([byte]0); $writer.Write([byte]0)
        $writer.Write([uint16]1); $writer.Write([uint16]32); $writer.Write([uint32]$bytes.Length); $writer.Write([uint32]$offset)
        $offset += $bytes.Length
    }
    foreach ($size in $sizes) { $writer.Write([System.IO.File]::ReadAllBytes((Join-Path $output "wizard-$size.png"))) }
} finally { $writer.Dispose(); $icon.Dispose() }
Write-Host 'Generated original PNG and ICO variants.'
$androidIcons = Join-Path $root 'src/WanderingWizard.Android/Resources/drawable'
New-Item -ItemType Directory -Force $androidIcons | Out-Null
Copy-Item -LiteralPath (Join-Path $output 'wizard-512.png') -Destination (Join-Path $androidIcons 'wizard.png') -Force
$storeOutput = Join-Path $root 'assets/store'
New-Item -ItemType Directory -Force $storeOutput | Out-Null
$feature = New-Object System.Drawing.Bitmap(1024,500)
$canvas = [System.Drawing.Graphics]::FromImage($feature)
$title = New-Object System.Drawing.Font('Georgia',38,[System.Drawing.FontStyle]::Regular)
$caption = New-Object System.Drawing.Font('Segoe UI',16,[System.Drawing.FontStyle]::Regular)
$titleBrush = New-Object System.Drawing.SolidBrush([System.Drawing.ColorTranslator]::FromHtml('#F3EDDF'))
$captionBrush = New-Object System.Drawing.SolidBrush([System.Drawing.ColorTranslator]::FromHtml('#D9BA78'))
$mark = [System.Drawing.Image]::FromFile((Join-Path $output 'wizard-512.png'))
try {
    $canvas.SmoothingMode = 'AntiAlias'; $canvas.TextRenderingHint = 'AntiAliasGridFit'
    $canvas.Clear([System.Drawing.ColorTranslator]::FromHtml('#101B18'))
    $canvas.DrawImage($mark,60,100,300,300)
    $canvas.DrawString("The Wandering`nWizard",$title,$titleBrush,405,135)
    $canvas.DrawString('A little perspective. A rather long journey.',$caption,$captionBrush,409,300)
    $feature.Save((Join-Path $storeOutput 'feature-1024x500.png'),[System.Drawing.Imaging.ImageFormat]::Png)
} finally { $mark.Dispose(); $title.Dispose(); $caption.Dispose(); $titleBrush.Dispose(); $captionBrush.Dispose(); $canvas.Dispose(); $feature.Dispose() }
Copy-Item -LiteralPath (Join-Path $output 'wizard-512.png') -Destination (Join-Path $storeOutput 'icon-512.png') -Force
