# Build and packaging

Current0.2.0 Play candidate commands/configuration are in [PLAY_RELEASE_HANDOVER.md](PLAY_RELEASE_HANDOVER.md) and [REPORTING.md](REPORTING.md). Android packaging now writes `artifacts/android/play-0.2.0/` and supports `-BundleOnly`/`-RequireConfiguredReporting`. The Windows and original preview instructions below remain historical compatibility references; this release task performs no new Windows packaging.

Android startup correction: dynamic JNI registration is explicit in the project. When switching from the old static mode, clean the Android Release intermediates once before rebuilding. The native script now pins the actual LLamaSharp0.30-compatible engine `815a2a59`; the old c0c7 Android libraries have incompatible parameter layouts and must be rebuilt. A CMake cache from the old source directory must be archived or cleaned before configuring the corrected revision. See [physical investigation](ANDROID_STARTUP_FIX.md).

Windows host baseline verified: .NET SDK 10.0.400, .NET Android workload 36.1.135 (workload set 10.0.405.1), API 36, build-tools 36.0.0, NDK 28.2.13676358, JDK 21, CMake/Ninja from installed Visual Studio. global.json pins SDK feature band; central packages and checked-in NuGet lock files pin dependencies. Tool downloads and packaging still depend on upstream availability. Byte-identical signed packages are not claimed.

Use PowerShell from the repository root. On systems restricting local scripts, use `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Get-Models.ps1` for a process-scoped script run; this does not change machine execution policy. Build scripts require network for dependency/model acquisition only. Runtime uses bundled assets offline.

```powershell
dotnet --info
dotnet workload install android --version 10.0.405.1
# Set JAVA_HOME to JDK 21, ANDROID_HOME to your SDK.
# Install platforms;android-36, build-tools;36.0.0 and ndk;28.2.13676358 via SDK Manager.
./scripts/Get-Models.ps1
dotnet restore WanderingWizard.slnx --locked-mode
dotnet test tests/WanderingWizard.Tests -c Release --no-restore
dotnet build src/WanderingWizard.Desktop -c Release --no-restore
dotnet run --project src/WanderingWizard.Desktop -c Release
```

No Python or separately installed inference service is required. The desktop development run uses the installed .NET SDK; release publish includes .NET. GGUFs are ignored by Git and checked before download completion and every model load. Default selected model is models/qwen15.json. Optional `Get-Models.ps1 -Model all` acquires the original three evaluated models; `-Model qwen17` and `-Model qwen35` acquire additional exploratory candidates. No runtime model-management UI is provided.

```powershell
dotnet test tests/WanderingWizard.UiTests -c Release
# Without the model: add --filter 'Category!=RealInference'.
dotnet run --project src/WanderingWizard.Evaluate -c Release -- models/qwen15.json models/Qwen2.5-1.5B-Instruct-Q4_K_M.gguf --verify
dotnet run --project src/WanderingWizard.Evaluate -c Release -- models/qwen15.json models/Qwen2.5-1.5B-Instruct-Q4_K_M.gguf docs/evaluation/prompts.json artifacts/evaluation.json
./scripts/Build-NativeAndroid.ps1
./scripts/Package-Windows.ps1
./scripts/Package-Android.ps1
./scripts/Test-WindowsPackage.ps1
./scripts/Test-AndroidPackage.ps1 -Package artifacts/android/WanderingWizard-0.1.0-arm64-debug.apk
./scripts/Test-AndroidPackage.ps1 -Package artifacts/android/WanderingWizard-0.1.0-arm64-unsigned.aab
./scripts/Test-ReleaseIntegrity.ps1 -Directory artifacts/windows
./scripts/Test-ReleaseIntegrity.ps1 -Directory artifacts/android
```

Pass `-Cmake`, `-Ninja`, `-AndroidSdk` to the native script if tools are not on PATH. Pass `-JavaSdk` / `-AndroidSdk` to the Android package script if environment variables are unset. Windows packaging locates MakeAppx and the licensed Visual Studio x64 Redist/MSVC CRT; explicit `-MakeAppx` and `-VcRedistDirectory` override discovery. It never copies Windows system DLLs. The owner must verify Microsoft redistribution eligibility before public release.

Outputs: artifacts/windows/portable/WanderingWizard.exe, portable ZIP, unsigned development-identity MSIX, Android test-signed standalone APK, unsigned release AAB with install-time wizard_model asset pack, and per-platform SHA256SUMS.txt. No production certificates are created. Standard Android debug key is generated only in ignored .cache/android for tests; never promote it to production. The SDK may also generate a `-Signed.aab` using its debug identity; the collection script deliberately selects the unsigned `.aab`.

MSIX installation/signing and public identifiers are owner actions. Verify clean-machine Windows operation and native VC runtime loading; verify Android on real ARM64 hardware, including 16 KB devices. AAB structure checks are not proof of Play acceptance. See docs/ACCEPTANCE.md and docs/store.

The final UI regression test also proves urgent first messages bypass platform model preparation, including Android extraction and missing models. It runs with the ordinary headless suite and requires no GGUF.

CI workflows are prepared but have not run remotely. ci.yml builds Windows and runs unit/headless tests without downloading a model. package.yml is manual-only and prepares testing artifacts, verifies real inference and native packages, then uploads workflow artifacts; it never creates releases, pushes or submits to stores. Runner SDK/tool availability may change; inspect failures rather than assuming local success means CI success.
