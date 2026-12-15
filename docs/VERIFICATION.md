# Verification record

Local execution, 15 December 2026. Development host Windows x64 10.0.26300, .NET SDK 10.0.400, Intel Core 5 210H (8 cores / 12 logical), 33,943,740,416 bytes RAM. Exact candidate hashes/provenance and inference outputs are retained in model manifests and docs/evaluation. No remote CI, store certification or physical Android acceptance occurred.

| Check | Actual result / limit |
|---|---|
| Locked solution restore | Passed `dotnet restore WanderingWizard.slnx --locked-mode --ignore-failed-sources` |
| Core tests | 26 passed, 0 failed, 0 skipped; isolated generation stubs, real checksum computations |
| Shared UI tests | 4 passed, 0 failed; compiled Skia/headless layouts, missing-model recovery, genuine model streaming/copy/stop/new and safety routing |
| Windows build | Release succeeded; final application builds have zero warnings/errors |
| Real Windows inference | Passed CLI evaluations and native lifecycle checks; actual GGUF, CPU only |
| Cancellation lifecycle | Cancelled after first actual fragment, recovered, completed two turns, disposed twice, rejected use after disposal |
| Urgent first-use routing | UI regression passed: guard responds without calling a deliberately failing model resolver, before Android extraction/model preparation |
| Native Windows process startup | Hidden executable remained alive for smoke interval; hidden window handle unavailable; no claim of manual GUI interaction |
| Windows self-contained package | Publish succeeded; ZIP/MSIX payload checks verify .NET host/runtime, app, CPU natives, app-local VC CRT, notices and model hash |
| MSIX | MakeAppx validation/creation succeeded; unsigned testing identity with special OID; installation not performed |
| Android native engine | ARM64 NDK r28c build succeeded for exact pinned llama.cpp revision |
| Android Debug APK | Build succeeded; test signed, ARM64 only, model bundled; debug-network permission removed by final configuration |
| Android release AAB | Publish succeeded, unsigned collected artifact, install-time wizard_model pack; signed SDK byproduct intentionally not collected |
| AAB schema and signing audit | SDK bundletool validate passed; install-time pack manifest inspected; collected AAB has no signature certificate and includes dependency notice inventory |
| Android packaged native audit | Packaged .NET/Skia/HarfBuzz/llama/ggml ELF64 ARM64, LOAD alignment and safe RELRO rounding checked |
| APK ZIP alignment and permissions | `zipalign -c -P 16 4` passed; target API 36; only AndroidX private signature permission, no Internet/storage/microphone/camera permission |
| Model integrity | Acquired models verified against immutable SHA-256; bundled models hashed from ZIP/APK/AAB streams |
| Offline behaviour | Real CLI/UI inference operates from local files in restricted-network environment; Android manifest prevents network; full native device offline acceptance still pending |
| Dependency licences | 101 restored runtime/build package records exported with SPDX/file declarations, hashes, upstream copyrights/commits and shipped notices; Inter/engine/model texts retained |
| Model evaluation | Three full 60-case comparisons, final selected model another 60 cases; additional candidates/variants have ten-case smoke results; qualitative quality target **failed** |
| Artifact checksums | Platform SHA256SUMS files generated and independently rehashed after collection |

The final selected-model run has 52 genuinely generated cases and eight deterministic safety-guard cases, all nonempty and <=100 words. These are structural results, not successful humour/lore scores. Subjective scores remain null. Median generated reply approximately 1.943 s; first-request first chunk 2.667 s; peak process working set 1,134.3 MiB. Other builds/tests overlapped some timing; no isolated benchmark or minimum-hardware guarantee. See MODEL_CARD.md for setup and known failures.

Resolved findings: mismatched binding API names; missing clipboard extension namespace; Android resource filename constraints; xUnit v2/v3 adapter mismatch; standard debug keystore outside the workspace (relocated to ignored .cache); debug Internet permission; overly strict RELRO audit; un-disposed sampling pipeline (now deterministic `using`). Compilation and relevant tests were repeated after fixes. The final recording of unsigned MSIX structure checks includes Microsoft's required testing publisher OID.

Not executed / blocked: Android device or emulator (none available), 16 KB runtime inference, mobile heat/battery/memory pressure, actual Play asset split installation, low-RAM Windows 4/8 GB testing, manual assistive-technology/DPI interaction, MSIX installation/update/uninstall, clean-machine runtime dependency verification, Windows App Certification Kit, remote GitHub Actions and all store/account submissions. These are tracked in docs/ACCEPTANCE.md. AI-reporting policy and legal/name approval are release gates, not skipped tests silently counted as passes.
