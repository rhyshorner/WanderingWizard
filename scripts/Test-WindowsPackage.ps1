param([string]$Directory = 'artifacts/windows')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = Split-Path $PSScriptRoot -Parent
$manifest = Get-Content (Join-Path $root 'models/qwen15.json') -Raw | ConvertFrom-Json
foreach ($fileName in @('WanderingWizard-0.1.0-win-x64-portable.zip','WanderingWizard-0.1.0-win-x64-unsigned.msix')) {
    $path = Join-Path $Directory $fileName
    $zip = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $path).Path)
    try {
        $names = @($zip.Entries | ForEach-Object { $_.FullName.Replace('\','/') })
        foreach ($required in @('WanderingWizard.exe','WanderingWizard.dll','coreclr.dll','hostfxr.dll','hostpolicy.dll','msvcp140.dll','vcruntime140.dll','vcruntime140_1.dll','models/model.json','PRIVACY.md','LICENSE','THIRD_PARTY_NOTICES.md','notices/inventory.json','notices/Inter-OFL-1.1.txt')) {
            if ($names -notcontains $required) { throw "Missing $required in $fileName" }
        }
        foreach ($dll in @('llama.dll','ggml.dll','ggml-base.dll','ggml-cpu.dll')) {
            if (!@($names | Where-Object { $_ -match "/win-x64/native/avx2/$([regex]::Escape($dll))$" }).Count) { throw "Missing AVX2 CPU $dll in $fileName" }
        }
        $entry = $zip.Entries | Where-Object { $_.FullName.Replace('\','/') -eq "models/$($manifest.fileName)" } | Select-Object -First 1
        if (!$entry -or $entry.Length -ne $manifest.sizeBytes) { throw "Incorrect model in $fileName" }
        $stream = $entry.Open(); $sha = [System.Security.Cryptography.SHA256]::Create()
        try { $hash = ([BitConverter]::ToString($sha.ComputeHash($stream))).Replace('-','').ToLowerInvariant() } finally { $stream.Dispose(); $sha.Dispose() }
        if ($hash -ne $manifest.sha256) { throw "Model integrity failure in $fileName" }
        if ($fileName.EndsWith('.msix')) {
            $entry = $zip.GetEntry('AppxManifest.xml')
            $reader = New-Object System.IO.StreamReader($entry.Open())
            try { [xml]$msix = $reader.ReadToEnd() } finally { $reader.Dispose() }
            if (!$msix.Package.Identity.Publisher.Contains('OID.2.25.311729368913984317654407730594956997722=1')) { throw 'Testing MSIX requires the unsigned-package publisher OID.' }
            if ($names -contains 'AppxSignature.p7x') { throw 'Expected an unsigned development MSIX.' }
        }
        Write-Host "Verified self-contained payload, native dependencies, model and notices: $fileName"
    } finally { $zip.Dispose() }
}
