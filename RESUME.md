# Resume

1. Read AGENTS.md, SPECIFICATION.md, PROGRESS.md, DECISIONS.md and EXPERIMENT_LOG.md.
2. Inspect `git status --short`, `git log -5 --oneline`, existing source and artifacts before repeating work.
3. Current package: M0 feasibility. .NET 10 and Android workload exist. Investigate maintained LLamaSharp Android backend support and compatible Avalonia packages via official sources/NuGet. Inspect Android SDK/JDK/NDK availability.
4. Pin dependencies; create shared core, inference, Avalonia UI, desktop, Android, evaluation CLI and tests. Prove real CPU inference with a checksum-pinned GGUF before extensive UI work.
5. Do not publish anything externally or create production signing credentials. Continue automatically between internal milestones. Only report actual verification.

Original brief: SPECIFICATION.md. Machine-specific environment paths belong in ignored diagnostics only, not build configuration.
