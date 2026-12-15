# Android startup and first-inference crash investigation

15 December 2026; original failing candidate based on `3b5eeab`. Physical Galaxy S22 (SM-S901E), Android16/API36, ARM64, 1080×2340, 4096-byte pages. Testing targeted this package only. An unintended launcher screenshot during keyboard dismissal was deleted and excluded from evidence; no unrelated application was opened.

## Confirmed cause and minimal fix

The failing APK loaded `libmonosgen-2.0.so`, `libxamarin-app.so` and `libmonodroid.so`, then failed at `AvaloniaAndroidApplication_1.n_onCreate()`. Its `libxamarin-app.so` exported only the Java activation entry point, not the lifecycle callback. Generated Java declared the callback, `ApplicationRegistration` was empty, and generated marshal-method LLVM contained activation alone. This is a missing JNI callback registration/entry point before Avalonia managed initialisation, not a missing model or inference-library failure.

A model-free Release diagnostic, with unchanged application code, generated the callback and launched successfully. Touching only the manifest and rebuilding incrementally removed the callback and reproduced the identical physical-device crash. This isolates the installed .NET Android SDK36.1.135 static marshal-method/incremental output path with untrimmed assemblies. The exact upstream implementation defect has not been patched here.

The startup fix is one Android property: `AndroidEnableMarshalMethods=false`. It uses supported dynamic JNI registration, avoiding the failing static optimisation. Generated `ApplicationRegistration` now registers both WizardApplication and the Avalonia base; the base's `__md_methods` includes `n_onCreate:()V:GetOnCreateHandler`. Avalonia initialisation, trimming=false and AOT=false are unchanged. Microsoft documents the property and this fallback in [Android properties](https://learn.microsoft.com/en-us/dotnet/android/building-apps/build-properties#androidenablemarshalmethods) and [.NET10 marshal-method guidance](https://learn.microsoft.com/en-us/dotnet/maui/whats-new/dotnet-10?view=net-maui-10.0#marshal-methods-enabled-by-default).

Changing registration modes required clearing the Android Release intermediates once: stale generated Java initially lacked `__md_methods`, causing a javac error. A clean diagnostic build and subsequent manifest-touch incremental build both compiled and launched successfully with dynamic registration. Do not edit generated Java or add a redundant lifecycle override to conceal the missing callbacks.

## Reproduction and evidence

Local raw app-PID logs, generated-source snapshots, original native export inspection, build logs and temporary diagnostic APKs are under ignored `.cache/android/startup-fix/`. Diagnostic builds removed only the GGUF AndroidAsset through an ignored temporary MSBuild target; production packaging does not import that target. This avoided repeatedly packaging/transferring the model during isolation. No model or managed dependency was added or upgraded.

App-only initial crash excerpt:

```text
20:37:16.291 nativeloader: Load .../libmonosgen-2.0.so ...: ok
20:37:16.291 nativeloader: Load .../libxamarin-app.so ...: ok
20:37:16.292 nativeloader: Load .../libmonodroid.so ...: ok
20:37:16.385 wanderingwizard: No implementation found for void ...AvaloniaAndroidApplication_1.n_onCreate()
20:37:16.386 AndroidRuntime: FATAL EXCEPTION: main
```

## First-inference ABI mismatch

The first full release-derived APK with corrected JNI started and showed the UI, then crashed during inference: `SIGSEGV` at `llama_n_ctx+0`, null context address. Temporary native logging for the public built-in test prompt showed successful model loading, followed by `llama_init_from_model: failed to initialize the context: Unsupported ctx type` and an invalid `freq_base = -nan`. The logging change was removed before final packaging.

The original Android build script incorrectly pinned `c0c7e147` (LLamaSharp0.28's engine) while the managed and desktop backend packages are0.30.0. The [published compatibility table](https://www.nuget.org/packages/LLamaSharp/0.30.0) and its already-downloaded NuGet README specify `815a2a5915f22ce6a760c676389c5dfe8535c08f` for0.30.0. Comparing the old header to the actual binding exposes the shifted fields: `n_outputs_max` is absent in the old struct, so its `ctx_type` at byte28 reads the binding's batch-thread count4; its rope base reads the flash-attention enum as a NaN. Context creation fails; the binding then queries an invalid SafeHandle instead of treating it as failure, causing the native null dereference.

The fix corrects the native source revision and checksum pin and rebuilds the existing four Android libraries with the same NDK/ARMv8-A/CPU/16KB flags. This is an ABI correction for the existing binding, not a managed upgrade or model change. The source archive is revision-specific, preventing reuse of the old cached ZIP; SHA-256 `91e9d569322e866bed723ab512500c1bf04c57efb7dc7720dc62c0c34f66821d`. The old ignored build is retained at `native/build/android-arm64-c0c7e147`. About now displays the correct engine revision.

## Observed final release-derived acceptance

The final unsigned AAB was validated, then bundletool generated the full universal test-key APK. The collected AAB SHA matches the exact bundletool/audit source. Both packages passed model/native/ELF/RELRO checks; APK passed16KB ZIP alignment/API/permission checks. All69 regression tests passed (60 Core,4 receiver,5 UI). Builds used cached dependencies; NuGet vulnerability-feed checks emitted NU1900 due unavailable network access.

| Requested physical check | Observed result |
|---|---|
| Process starts / no fatal startup exception | Pass; final APK installed with `adb install --no-incremental -r`, package code2/name0.2.0/API36/ARM64 confirmed |
| Interface visible | Pass; actual welcome capture after resetting only this app's test data |
| Model preparation completes | Pass; the final APK's bundled model was prepared and integrity-checked, then used for real inference |
| Real local inference | Pass; built-in “Too many browser tabs” produced a full wizard/dragon reply; UI reported `Ready ·26.0s · All on your device` |
| Close / cold relaunch | Pass; force-stop terminated the inference process3509; cold launch created process5482 in1.830s and displayed welcome, no fatal logs |

Initial fresh-data preparation was interrupted by Back while capturing; Android later reclaimed that background process (exit reason LOW_MEMORY, not an app crash). Relaunch recovered and completed preparation/inference. This is limited recovery evidence, not a comprehensive low-memory acceptance pass. No device connectivity settings were changed, so an airplane-mode test is not claimed. App-PID logs for the accepted inference/relaunch contain no fatal exception/signal; native diagnostic logging is absent from the final source/package.

Actual captures and provenance: [android-s22](screenshots/android-s22/README.md). Refreshed bytes/hashes: [PLAY_ARTIFACTS.json](PLAY_ARTIFACTS.json); owner gates: [handover](PLAY_RELEASE_HANDOVER.md). The app remains installed for owner testing. A4KB S22 pass cannot establish16KB runtime compatibility, Play asset-split delivery, live reporting or production signing. No push, deployment or publication occurred for this fix.
