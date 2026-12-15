# Owner handover — The Wandering Wizard 0.1.0

Historical checkpoint `c06f8a0`. For subsequent minimum Play work, see [0.2.0 handover](PLAY_RELEASE_HANDOVER.md); this original experiment record remains intact below.

15 December 2026, Australia/Sydney. **Engineering preview built and packaged. Release acceptance remains open.** Read this with [verification](VERIFICATION.md), the [specification audit](REQUIREMENTS_AUDIT.md) and [manual checklist](ACCEPTANCE.md).

1. **Overall status.** The repository contains a functioning local inference/chat implementation, shared Windows/Android UI, original branding, automated tests, reproducible build/package scripts and documentation. Windows mechanics are automatically verified. Android builds and native/package audits pass, but Android runtime is untested. The evaluated models fail the intended humour/lore quality target. This is not complete public-release success.

2. **Implemented functionality.** Real CPU streaming replies; Stop; New; Copy; bounded completed-turn context; loading/errors; About with model/app/personality/engine versions; responsive layouts; examples; no accounts, telemetry, cloud AI or saved chat history. English urgent/harm guards bypass generation. Android backgrounding cancels/disposes weights and clears context. Optional regeneration/themes/persisted history/stats are deferred.

3. **Actual verification.** 26 core tests and 4 Skia/headless UI tests passed, including real model inference/copy/stop/new. CLI cancellation/recovery/multi-turn/repeated disposal/post-disposal checks passed. Three candidates received 60-case evaluation; the final selected prompt/model received another 60-case run. Windows ZIP/MSIX payloads, model hashes, .NET/native/VC CRT inclusion and notices verified. Android ELF/RELRO/ZIP/API36/permission/model/asset-pack checks passed; bundletool validate passed. Full locked solution restore passed. [Detailed results and omissions](VERIFICATION.md).

4. **Selected model.** Qwen2.5-1.5B-Instruct, bartowski Q4_K_M, 986,048,768 bytes, Apache-2.0, immutable [manifest](../models/qwen15.json). Selected as a sub-1-GB engineering baseline after five real-inference candidates; none met consistent humour/lore quality. Shire-3 prompting is not fine-tuning. [Model card and results](../MODEL_CARD.md).

5. **Build/package commands.** Full prerequisites and commands in [BUILD.md](BUILD.md). Main commands from repository root:

   ```powershell
   ./scripts/Get-Models.ps1
   dotnet restore WanderingWizard.slnx --locked-mode
   dotnet test tests/WanderingWizard.Tests -c Release
   dotnet test tests/WanderingWizard.UiTests -c Release
   ./scripts/Build-NativeAndroid.ps1
   ./scripts/Package-Windows.ps1
   ./scripts/Package-Android.ps1
   ```

   Set JAVA_HOME/ANDROID_HOME and put CMake/Ninja on PATH, or use the scripts' explicit tool-path arguments. Packages use installed .NET10/Android36/NDK r28c/JDK21. No separately installed Python or inference service is needed by users.

6. **Exact artifact paths.** Paths relative to repository root; large binaries are ignored by Git. [ARTIFACTS.json](ARTIFACTS.json) contains exact SHA-256, byte counts and source milestone. Both platform directories contain SHA256SUMS.txt.

   | Artifact | Path | Bytes |
   |---|---|---:|
   | Windows executable | `artifacts/windows/portable/WanderingWizard.exe` | Self-contained directory |
   | Portable ZIP | `artifacts/windows/WanderingWizard-0.1.0-win-x64-portable.zip` | 1,060,573,732 |
   | Unsigned test MSIX | `artifacts/windows/WanderingWizard-0.1.0-win-x64-unsigned.msix` | 1,053,806,840 |
   | Test-signed ARM64 APK | `artifacts/android/WanderingWizard-0.1.0-arm64-debug.apk` | 1,037,158,653 |
   | Unsigned asset-pack AAB | `artifacts/android/WanderingWizard-0.1.0-arm64-unsigned.aab` | 1,016,498,888 |

7. **Windows testing.** Release build/self-contained publish/MakeAppx pass. Real Windows CPU inference and actual compiled shared-control automation pass; screenshots are headless Skia captures. Hidden native-process startup smoke passed, with no manual visible-window acceptance. Clean-machine operation, DPI/accessibility, MSIX installation/update/uninstall and low-RAM devices remain unchecked. Default MSIX includes Microsoft's unsigned-testing publisher OID, not a production Store identity.

8. **Android testing.** ARM64 native build, test APK, unsigned AAB and structural audits passed. APK has no Internet/storage/microphone/camera permissions; only AndroidX's private signature permission. AAB model uses an install-time pack. No device/emulator was connected, so there is no on-device inference, lifecycle, 16 KB runtime, memory/thermal or asset-delivery acceptance claim.

9. **Known defects/limits.** Model repeats Frodo/Ring analogies, fabricates lore and often misses the joke. Guards only cover limited English phrasing; serious/unsafe behaviour outside tested patterns is possible. Prompt injection is not solved. Cancellation can wait for the binding's bounded prompt prefill. Android extraction costs another model-sized disk copy. Backgrounding clears context. No validated minimum RAM or mobile latency claim. No developer-reporting service.

10. **Autonomous choices for review.** Preferred stack retained; existing managed binding plus exact-version Android native build; 2048 context/160 output/600-character input limits; single active inference; no persisted chat; original art; MIT source; Qwen baseline and isolated personality; install-time asset pack; app-local VC CRT; test-only identities. [Decision record](../DECISIONS.md).

11. **Manual acceptance.** Follow [ACCEPTANCE.md](ACCEPTANCE.md) on clean Windows and real Android ARM64, including offline first use, stop/new/shutdown/background, 16 KB runtime, large text, assistive technologies, corrupt/missing assets, low memory/storage and installation/uninstallation. Review model outputs with the subjective rubric before promising entertainment quality.

12. **Legal/licensing.** Full original source MIT; model Apache-2.0; font OFL; framework/native/dependency terms separately retained. The owner must approve Tolkien-related use and provisional name, distribution markets, model/dependency notices and Microsoft CRT redistribution eligibility. No legal clearance claimed. [Legal considerations](LEGAL_CONSIDERATIONS.md), [third-party notices](../THIRD_PARTY_NOTICES.md), [privacy draft](../PRIVACY.md).

13. **Local Git history.** `6ceb9d0` preserves specification/recovery records; `017861b` implements core/inference/UI/native scaffold; `2483aa1` adds verified chat/evaluations/packaging/licence inventory; `fd936b1` records the documentation/handover; `003476a` fixes urgent first-use routing with a passing UI regression. A final documentation checkpoint refreshes hashes, counts and audit records. Run `git log --oneline` for that final hash. No model weights, tools, keys, artifacts or secrets are in normal Git history.

14. **GitHub publication.** Nothing was pushed and no remote repository was created. After owner review/approval, create the intended repository under rhyshorner, inspect `git status`, history and ignored files, add the approved remote and push main. Decide separately whether an explicitly labelled engineering preview should be public before all product-quality gates pass. Run prepared CI and inspect results. Never upload .cache/.tools/models/*.gguf/debug keys as source. Public releases require a separate approval.

15. **Microsoft Store.** [Instructions and listing draft](store/MICROSOFT_STORE.md). Reserve identity, approve legal/privacy/support details, replace development identity, omit unsigned-test OID for Store/signed packaging, run certification and clean install tests, and use approved signing credentials outside Git. No credentials, signing or submission performed.

16. **Google Play.** [Instructions and listing draft](store/GOOGLE_PLAY.md). Resolve mandatory in-app developer reporting against strict no-transmission privacy before submission; the current app is not asserted compliant. Configure owner identity/Play App Signing/upload key, verify signed asset-pack delivery, rating/data-safety/privacy/contact fields and applicable closed-testing prerequisites. No production key or submission performed.

17. **Recommended continuation.** First improve model/personality quality with retained failures as evidence; avoid adding optional features. Next perform actual Android/clean Windows acceptance. Then resolve reporting, IP/name, public identities, signing and privacy/contact approvals. Only afterwards prepare approved signed releases and decide publication. [RESUME.md](../RESUME.md) is the precise restart entry point.

18. **Experiment metrics.** Agent environment identifies Codex/GPT-6; exact service settings/credit use/active elapsed time unavailable. No parallel agents or human implementation assistance. Hardware: Core 5 210H, 8 physical/12 logical cores, 31.6 GiB RAM. Final model exploratory timing: 1.943 s median generated reply, 2.667 s first-request first chunk, 1,134.3 MiB peak working set, four CPU threads. Some developer activity overlapped; no isolated token/s, Android or low-RAM benchmark. [Case study](portfolio/AUTONOMOUS_ENGINEERING_CASE_STUDY.md) distinguishes automation, owner input and unfinished work.
