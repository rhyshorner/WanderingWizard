# Resume

1. Read AGENTS.md, SPECIFICATION.md, PROGRESS.md, DECISIONS.md and EXPERIMENT_LOG.md.
2. Inspect `git status --short`, `git log -5 --oneline`, existing source and artifacts before repeating work.
3. Current package: M3/M4 host integration. Core/inference/CLI already build; 23 unit tests passed. Three models acquired and verified in ignored models/*.gguf. Initial ten-prompt results in artifacts: smaller models insufficient; third 1.5B candidate also needs quality review. Do not claim product quality acceptance.
4. UI/desktop/Android source and original assets exist. Run `dotnet build src/WanderingWizard.Desktop -c Release`; compile errors from first attempt corrected (clipboard extension namespace). Android build needs JavaSdkDirectory pointing at the installed JDK (or JAVA_HOME); Android SDK and NDK r28c installed. Native libs already built under native/build/android-arm64/bin. Use scripts/Build-NativeAndroid.ps1 with explicit CMake/Ninja paths if not on PATH. Run full model evaluation, complete integration tests, packaging and documentation next.
5. Do not publish anything externally or create production signing credentials. Continue automatically between internal milestones. Only report actual verification.

Original brief: SPECIFICATION.md. Machine-specific environment paths belong in ignored diagnostics only, not build configuration.
