# Progress

## Current work package: M0 — environment and feasibility

Objective: preserve requirements, inspect tools, research maintained bindings, models and current platform requirements.

Acceptance: recovery files exist; installed SDK/workloads and missing prerequisites recorded; dependency and model approach supported by official sources; next package has actionable commands.

## Evidence

- 2026-12-15 (Australia/Sydney): empty Git repository on main, no commits.
- .NET SDK 10.0.400; Android workload 36.1.135 installed; Windows x64 host, OS 10.0.26300; 12 logical processors reported by environment.
- Android SDK directory present at the standard Visual Studio location. No cmake, ninja, clang, java or adb on PATH. Hardware WMI queries denied in sandbox; RAM/CPU model not yet measured.
- Original complete owner specification copied byte-for-byte from the supplied attachment.

## Milestones

| Milestone | Status |
|---|---|
| M0 Environment/feasibility | In progress |
| M1 Architecture/scaffolding | Pending |
| M2 Real model inference/evaluation | Pending |
| M3 Functional Windows application | Pending |
| M4 Android integration | Pending |
| M5 Visual design | Pending |
| M6 Verification | Pending |
| M7 Distribution | Pending |
| M8 Documentation/portfolio | Pending |
| M9 Release audit | Pending |

## Work package M1/M2 — scaffolding and inference proof

Objective: implement shared bounded conversation logic and a real CPU inference adapter, download two licence-verified GGUFs, run original evaluation prompts, and establish Windows/Android build hosts.

Acceptance: core/inference/CLI/tests compile; real model produces retained outputs; model manifest contains immutable revision, byte count and SHA-256; cancellation and checksum failures have tests; Android native binary approach documented. No runtime or distribution acceptance has passed yet.

Research: LLamaSharp 0.30.0 (MIT) pins llama.cpp c0c7e147e7efa6c5858754b47259ba4880f8a906; its CPU package contains no Android binaries, although binding build props have Android support. Android NDK 28.2.13676358 and SDK API 36/build-tools 36.0.0 installed. `adb devices` lists no device/emulator. Avalonia templates 12.2.1 installed. Qwen2.5 0.5B official Q4_K_M and Qwen3 0.6B bartowski Q4_K_M metadata/licences inspected. Network and .git writes require sandbox escalation; the first authorised local commit succeeded with escalation.

## M1/M2 evidence and M3/M4 current package

- Core, inference and evaluation CLI build Release with zero warnings/errors after correcting binding API names against the actual package.
- Both original candidate models downloaded and SHA-256 verified. Genuine CPU inference executed for ten prompts each with the initial and revised few-shot personalities. Outputs saved under ignored artifacts; initial quality is inadequate (weak analogies, lore fabrication). Added third candidate Qwen2.5-1.5B-Instruct, bartowski Q4_K_M, 986,048,768 bytes, Apache-2.0 verified from original model. Initial ten outputs improve some comparisons but remain inconsistent. Quality acceptance has not passed.
- `dotnet test tests/WanderingWizard.Tests -c Release`: 23 passed, 0 failed, 0 skipped. Isolated stubs only; separate CLI results are genuine model inference.
- Android native backend built successfully with NDK 28.2.13676358, baseline ARMv8-A, no OpenMP, static C++ runtime. `llvm-readelf` confirms libllama.so LOAD alignment 0x4000 and padded RELRO; full APK native audit pending.
- Shared chat UI and Windows/Android hosts implemented; first UI build identified missing Avalonia clipboard extension namespace, now corrected. Android JDK found via installed tools.

Current objective: compile and exercise complete Windows chat, Android packages and lifecycle; produce original branding, automation evidence and release scripts.

Acceptance: both hosts compile; genuine inference, stop/new/error paths exercised; Android assets/native libraries verified; actual runtime results distinguished from structural checks; portable/MSIX/APK/AAB prepared where feasible.
