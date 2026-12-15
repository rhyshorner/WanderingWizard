param(
    [string]$AndroidSdk = $env:ANDROID_HOME,
    [string]$Cmake = 'cmake',
    [string]$Ninja = 'ninja',
    [string]$NdkVersion = '28.2.13676358'
)
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$root = Split-Path $PSScriptRoot -Parent
if (!$AndroidSdk) { $AndroidSdk = Join-Path ${env:ProgramFiles(x86)} 'Android/android-sdk' }
$ndk = Join-Path $AndroidSdk "ndk/$NdkVersion"
if (!(Test-Path -LiteralPath "$ndk/build/cmake/android.toolchain.cmake")) { throw "Install Android NDK $NdkVersion in $AndroidSdk/ndk (or pass -AndroidSdk)." }
if (!(Get-Command $Cmake -ErrorAction SilentlyContinue)) { throw 'CMake required. Pass -Cmake with the full path to cmake.exe.' }
if (!(Get-Command $Ninja -ErrorAction SilentlyContinue)) { throw 'Ninja required. Pass -Ninja with the full path to ninja.exe.' }
$revision = 'c0c7e147e7efa6c5858754b47259ba4880f8a906'
$archive = Join-Path $root '.tools/llama-source.zip'
$source = Join-Path $root ".tools/llama.cpp-$revision"
New-Item -ItemType Directory -Force (Join-Path $root '.tools') | Out-Null
if (!(Test-Path -LiteralPath $archive)) { Invoke-WebRequest "https://codeload.github.com/ggml-org/llama.cpp/zip/$revision" -OutFile $archive }
if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash.ToLowerInvariant() -ne '0a6970e97565093ec59aa3b7b9e77b92b18f4ed8edcff47c18ea5a3112dbf298') { throw 'llama.cpp source checksum mismatch.' }
if (!(Test-Path -LiteralPath $source)) { Expand-Archive -LiteralPath $archive -DestinationPath (Join-Path $root '.tools') }
$build = Join-Path $root 'native/build/android-arm64'
& $Cmake -S $source -B $build -G Ninja "-DCMAKE_MAKE_PROGRAM=$Ninja" "-DCMAKE_TOOLCHAIN_FILE=$ndk/build/cmake/android.toolchain.cmake" `
    -DANDROID_ABI=arm64-v8a -DANDROID_PLATFORM=android-31 -DANDROID_STL=c++_static -DCMAKE_BUILD_TYPE=Release `
    -DBUILD_SHARED_LIBS=ON -DGGML_NATIVE=OFF -DGGML_CPU_ARM_ARCH=armv8-a -DGGML_OPENMP=OFF -DGGML_BACKEND_DL=OFF `
    -DLLAMA_BUILD_COMMON=OFF -DLLAMA_BUILD_TESTS=OFF -DLLAMA_BUILD_TOOLS=OFF -DLLAMA_BUILD_EXAMPLES=OFF `
    -DLLAMA_BUILD_SERVER=OFF -DLLAMA_BUILD_APP=OFF -DLLAMA_BUILD_UI=OFF -DLLAMA_OPENSSL=OFF `
    '-DCMAKE_SHARED_LINKER_FLAGS=-Wl,-z,max-page-size=16384 -Wl,-z,common-page-size=16384' "-DLLAMA_BUILD_COMMIT=$revision"
if ($LASTEXITCODE) { throw 'Native configure failed.' }
& $Cmake --build $build --target llama --parallel 4
if ($LASTEXITCODE) { throw 'Native build failed.' }
Write-Host "Android ARM64 native libraries: $build/bin"
