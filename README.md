<p align="center">
  <img src="assets/readme-banner.svg" width="960" alt="The Wandering Wizard — A little perspective. A rather long journey." />
</p>

# The Wandering Wizard

*A little perspective. A rather long journey.*

The Wandering Wizard is an original fantasy-themed AI entertainment application that turns everyday predicaments into playful comparisons with wizards, dragons and enchanted forests. Built in C# with a shared Windows and Android interface, it runs a bundled language model locally on the device's CPU. Ordinary conversations stay on the device; sending a content report is a separate, voluntary action.

[![.NET 10](https://img.shields.io/badge/.NET-10-253e2e?style=flat)](global.json)
[![Avalonia 12.2.1](https://img.shields.io/badge/Avalonia-12.2.1-253e2e?style=flat)](Directory.Packages.props)
[![llama.cpp](https://img.shields.io/badge/inference-llama.cpp-253e2e?style=flat)](docs/architecture/ARCHITECTURE.md)
[![MIT licence](https://img.shields.io/badge/licence-MIT-d9ba78?style=flat)](LICENSE)

**Release status:** Android 0.2.0 has been installed through Google Play internal testing. Its first Australia-only closed testing release has been submitted and is in review, as confirmed by the owner. Public production release is pending. [Development and distribution history](docs/DEVELOPMENT_JOURNAL.md).

## Application showcase

### Shared desktop interface

<p align="center">
  <img src="docs/screenshots/play/desktop-welcome.png" width="720" alt="Current desktop welcome layout with the green-and-gold wizard identity, privacy notice and question input" />
</p>

Current welcome UI, captured from actual compiled Avalonia controls using headless Skia on Windows. This is a genuine application render, rather than a native Windows session capture. [Desktop capture provenance](docs/screenshots/play/README.md).

### Android on a physical device

<p align="center">
  <img src="docs/screenshots/android-usability/response.png" width="300" alt="Galaxy S22 showing a real locally generated fantasy reply, Copy and Report controls, and the question input" />
</p>

Genuine Galaxy S22 capture from 15 December 2026, showing a real CPU-generated reply. This earlier 0.2.0 build predates the final welcome and placeholder polish; it is historical device evidence. [Device capture provenance](docs/screenshots/android-usability/README.md).

For a fully current showcase, the remaining assets are native Windows welcome/chat captures and final Google Play-installed S22 welcome/chat captures. Compact headless renders are not Android screenshots. [Capture guidance](docs/store/GOOGLE_PLAY_ASSETS.md).

## Engineering highlights

- **Shared presentation:** Avalonia controls serve Windows x64 and Android ARM64, with Android keyboard and lifecycle integration where platform behaviour differs.
- **Local AI and native interop:** LLamaSharp connects C# to llama.cpp for on-device CPU inference. Physical debugging resolved both JNI startup registration and a managed/native ABI mismatch. [Investigation](docs/ANDROID_STARTUP_FIX.md).
- **Reproducible model handling:** immutable model revisions, SHA-256 verification and quantised GGUF weights make acquisition and packaging traceable. Android delivers the model through an install-time asset pack.
- **Responsive execution:** asynchronous loading and streaming keep inference off the UI thread. Bounded context, cancellation and coordinated disposal protect native resources during backgrounding and shutdown.
- **Explicit reporting and private storage:** reviewed reports travel over HTTPS to a Supabase Edge Function. PostgreSQL grants, forced row-level security, idempotent receipts, rate limits and expiry protect the reporting boundary; the app contains no privileged backend key.
- **Operational and release workflows:** read-only backend health monitoring is scheduled through GitHub Actions. Owner upload signing and Play internal distribution are recorded separately from local package checks and the pending closed-test review.

## System architecture

```mermaid
flowchart TD
    subgraph Local[On the device — ordinary chat works offline]
        Windows[Windows x64 host] --> UI[Shared Avalonia presentation]
        Android[Android ARM64 host] --> UI
        UI --> Core[Conversation bounds and safety logic]
        Core --> Binding[LLamaSharp]
        Binding --> Engine[llama.cpp CPU inference]
        Engine --> Model[Verified local GGUF model]
    end

    UI -. Selected reply .-> Consent[Report review and explicit consent]
    Consent -->|HTTPS — only after confirmation| Edge[Supabase Edge Function]
    Edge --> Database[Private PostgreSQL report storage]
```

The reporting path operates independently of model generation. There is no remote AI service, automatic conversation upload or application account. [Architecture and resource ownership](docs/architecture/ARCHITECTURE.md) · [Reporting contract and backend](docs/REPORTING.md).

## Technology stack

| Area | Technology |
| --- | --- |
| Application | C# / .NET 10, Avalonia 12.2.1 |
| Platforms | Windows x64; Android ARM64, Android 12/API 31 minimum, target API 36 |
| Inference | LLamaSharp 0.30.0 and a matching pinned llama.cpp CPU backend |
| Model | Qwen2.5-1.5B-Instruct, Q4_K_M GGUF quantisation |
| Reporting | Supabase Edge Functions in TypeScript/Deno; PostgreSQL and scheduled retention cleanup |
| Verification | xUnit, Avalonia headless tests, real inference checks, package audits and backend contract/permission tests |
| Automation | PowerShell tooling and GitHub Actions build/test and health workflows |

## Build and explore

From the repository root in PowerShell, with .NET SDK 10.0.400 installed:

```powershell
./scripts/Get-Models.ps1
dotnet restore WanderingWizard.slnx --locked-mode
dotnet run --project src/WanderingWizard.Desktop -c Release
```

The model download is approximately 986 MB. Android also prepares a private model copy, so installation requires additional storage. A validated minimum RAM specification has not been established. The full solution additionally needs the Android workload; SDK, native tools, tests and packaging prerequisites are in the [build guide](docs/BUILD.md).

Build output and model weights are excluded from Git. There is no public binary release download; Google Play testing access is managed separately.

## Privacy and limitations

Inference and unreported conversations remain local, with no saved chat history, advertising or analytics SDK. Optional reports include the selected reply, reason, comments and app/model versions; provider connection and diagnostic processing is disclosed in the [privacy policy](PRIVACY.md). Reporting availability and retention depend on the hosting service.

The model is prompted, not custom-trained. It can be repetitive, irrelevant or wrong, and the conservative English content guards do not provide comprehensive moderation. Actual 16 KB Android runtime compatibility and broader device acceptance remain open. [Model evaluation](MODEL_CARD.md) · [Safety limitations](docs/SAFETY.md) · [Release evidence](docs/PLAY_RELEASE_HANDOVER.md).

## Development story and documentation

The project began as an autonomous AI-assisted engineering experiment from a detailed owner specification. Later owner-guided work brought physical device debugging, privacy engineering, a reporting backend and Google Play distribution. The original checkpoint, `experiment-c06f8a0`, and failed model evaluations remain preserved alongside later improvements.

- [Development journal](docs/DEVELOPMENT_JOURNAL.md) — chronological decisions, troubleshooting and reusable workflows through the first closed testing submission.
- [Engineering case study](docs/portfolio/AUTONOMOUS_ENGINEERING_CASE_STUDY.md) — scope and evidence from the original autonomous experiment.
- [Backend operations](supabase/README.md) — deployment reference, security boundaries and Free-tier monitoring limits.
- [Progress and remaining work](PROGRESS.md) — detailed engineering records and acceptance gates.

## Licence

Original source and artwork are released under the [MIT licence](LICENSE). Models, fonts, runtimes and dependencies retain their [separate licences and notices](THIRD_PARTY_NOTICES.md).
