# 0.2.0 capture provenance

These are actual compiled Avalonia controls rendered by headless Skia on Windows, not Android-device screenshots. `desktop-chat.png` contains genuine Qwen2.5 1.5B output from the UI integration test. `compact-welcome.png` is the same shared layout at390×844. `compact-report.png` exercises confirmation with a **reserved test destination and fake transport**; it is not evidence of live reporting. Reproduce with `dotnet test tests/WanderingWizard.UiTests -c Release`.

Use these for engineering/design review. **Replace them for Play submission with actual device captures** after Android runtime acceptance, with the approved real destination/contact and no test/placeholder data. Capture at least welcome, ordinary chat and report-review screens. Do not present fake transport as real receipt evidence. The original0.1 captures remain in the parent directory and c06f8a0.
