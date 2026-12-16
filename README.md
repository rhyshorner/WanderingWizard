<p align="center"><img src="assets/readme-banner.svg" alt="The Wandering Wizard — a little perspective, a rather long journey" /></p>

**Current: [Google Play candidate 0.2.0](docs/PLAY_RELEASE_HANDOVER.md)** has final ARM64 test-signed APK and owner-signed upload AAB built from9e40a4c, with production reporting, amended privacy policy and final UI polish. Owner confirms S22 upgrade/startup/model/UI/keyboard/offline inference/relaunch and report receipt/private persistence. Physical failure/retry, receipt deletion and fresh install were accepted without execution. Keystore backup confirmation, Play bundle/split validation, actual16KB runtime, final Console/testing requirements, acceptance-report cleanup and the post-submission journal remain outstanding. No release was submitted. Historical experiment evidence below preserves `c06f8a0`; current sizes/hashes and evidence provenance are in [PLAY_ARTIFACTS.json](docs/PLAY_ARTIFACTS.json).

Your inbox has become a royal council. Your printer guards a dragon's hoard. Your Monday has wandered into an enchanted forest.

**The Wandering Wizard** is an original fantasy-themed offline novelty AI that turns everyday predicaments into playful comparisons with wizards, dragons, enchanted forests, ancient kingdoms, taverns and magical quests. It uses C#, .NET 10, Avalonia and llama.cpp. No account, cloud AI or telemetry. A little perspective. A rather long journey.

**Original experiment status at c06f8a0: engineering preview, not release ready.** Windows inference and shared UI automation worked; Windows ZIP/MSIX and Android ARM64 APK/AAB packaging were implemented. Android was not device-tested at that checkpoint. The evaluated small models repeatedly invented lore and produced weak comparisons, so the original personality quality target remained unmet. Nothing was submitted to a store. See [current progress](PROGRESS.md), [baseline verification](docs/VERIFICATION.md) and [original owner handover](docs/OWNER_HANDOVER.md).

<p align="center"><img src="docs/screenshots/desktop-welcome.png" width="720" alt="Compiled desktop welcome screen with forest green and antique gold styling" /></p>

These are actual compiled Avalonia controls captured using Skia on the headless Windows test platform. [Compact layout](docs/screenshots/compact-welcome.png) and [real inference chat capture](docs/screenshots/desktop-chat.png) are also available. The compact view is not an Android device screenshot. [Capture provenance](docs/screenshots/README.md).

### What works

- Shared desktop and touch layout with original path-and-staff artwork.
- Genuine CPU generation with streamed text, Stop, New and Copy reply.
- Bounded recent conversation context; completed turns only.
- Integrity checks, loading/error states, a simple About page and visible app/model versions.
- Limited English urgent-situation guards that bypass the entertainment model.
- Bundled model, no runtime downloads and no saved conversation files.

The model is prompted, not custom-trained. It can be repetitive, irrelevant or wrong. Current response quality is owner-accepted for the initial release, subject to safety requirements. Historical franchise-specific experiments and failures remain in the [original prompts, outputs and rubric](docs/evaluation/RUBRIC.md). Current personality `fantasy-1` requests original general fantasy comparisons; no further model research or tuning was performed.

### Try the preview

Local artifacts are under `artifacts/`; this repository has no public release/download URL.

Windows: verify SHA256SUMS.txt, extract the entire portable ZIP and run `WanderingWizard.exe`. The self-contained build includes .NET, CPU native libraries, app-local Visual C++ runtime files and the verified model. Keep the extracted files together. Delete that directory to uninstall. The unsigned MSIX is for owner testing; see [Windows instructions](docs/store/MICROSOFT_STORE.md) before installation.

Android: use the test-signed ARM64 APK on Android 12/API31 or newer; target API36. Owner-confirmed current S22 acceptance and unexecuted exceptions are distinguished from earlier device evidence in the [handover](docs/PLAY_RELEASE_HANDOVER.md). The owner-signed AAB retains the install-time model pack; Play validation/split delivery and actual16KB runtime remain outstanding. Uninstall through Android Settings. See [Android instructions](docs/store/GOOGLE_PLAY.md).

The selected model is approximately 986 MB before packaging. Android additionally copies it into private storage for mmap inference. No validated minimum RAM specification exists. Tests used an Intel Core 5 210H with about 31.6 GiB installed RAM; 8 GB/4 GB Windows and mobile performance remain untested. The final 60-case Windows evaluation measured roughly **1.94 seconds median per generated reply** and **1.11 GiB peak process working set**, using four CPU threads. These are observations on the development machine, not device guarantees or decode-only benchmarks. See [model evaluation](MODEL_CARD.md).

### Build and test

```powershell
./scripts/Get-Models.ps1
dotnet restore WanderingWizard.slnx --locked-mode
dotnet test tests/WanderingWizard.Tests -c Release
dotnet test tests/WanderingWizard.UiTests -c Release
dotnet run --project src/WanderingWizard.Desktop -c Release
```

.NET SDK 10.0.400 is pinned. Android additionally requires the Android workload, SDK API 36, NDK r28c, JDK 21, CMake and Ninja. [Full build, genuine inference evaluation and packaging commands](docs/BUILD.md) include prerequisites and paths. CI is prepared and deliberately never publishes releases or submits to stores; remote CI execution has not occurred.

### Inside the wizard

```mermaid
flowchart LR
    Windows[Windows x64] --> UI[Shared Avalonia UI]
    Android[Android ARM64] --> UI
    UI --> Core[Bounded conversation and safety guard]
    Core --> Binding[LLamaSharp 0.30.0]
    Binding --> Engine[llama.cpp CPU]
    Engine --> Model[Local verified GGUF]
```

The [architecture notes](docs/architecture/ARCHITECTURE.md) explain cancellation, native ownership, context bounds and Android lifecycle handling. Models are acquired reproducibly at immutable revisions and excluded from Git. Preview model: Qwen2.5-1.5B-Instruct, bartowski Q4_K_M, Apache-2.0. Five candidates were investigated with real inference; three received full 60-case evaluation. [Model card](MODEL_CARD.md).

### Privacy, limitations and the experiment

The [development journal](docs/DEVELOPMENT_JOURNAL.md) explains the project's history, technical decisions and reusable workflows through its first Google Play closed testing submission (in review).

Inference and unreported conversations stay on the device, with no accounts, advertising, analytics SDKs or automatic conversation uploads. When enabled, optional reporting sends only the reviewed report data over HTTPS to Rhys Horner through Supabase; provider connection/diagnostic processing is described in the [privacy policy](PRIVACY.md). Android backgrounding cancels generation and releases conversation context. Copy uses the system clipboard; OS clipboard history/sync is outside this app's control. [Safety limitations](docs/SAFETY.md), [security](SECURITY.md).

This repository was produced from a single detailed human specification as an autonomous engineering experiment. Its useful result includes evidence of what failed: a working inference pipeline and attractive UI did not automatically yield an entertaining small model. The [case study — One Prompt, Two Platforms](docs/portfolio/AUTONOMOUS_ENGINEERING_CASE_STUDY.md) separates AI implementation, automated checks, owner input and unverified work.

Original code/artwork: [MIT](LICENSE). Models, fonts, runtimes and dependencies retain their [separate licences](THIRD_PARTY_NOTICES.md). The working name, generated content and public distribution require [owner/IP review](docs/LEGAL_CONSIDERATIONS.md); no legal clearance is claimed. Current positioning uses an original general fantasy identity. Historical experiment documents retain their original context.
