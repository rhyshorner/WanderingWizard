# Contributing

Read AGENTS.md and SPECIFICATION.md before changing scope. .NET 10.0.400, Android workload/API 36, NDK 28.2.13676358, JDK 21, CMake and Ninja are the baseline tools. See docs/BUILD.md for commands.

Keep presentation separate from conversation and native inference. Preserve offline operation and avoid saving private prompts. Add meaningful tests for lifecycle, safety, corruption and packaging changes. Do not commit model binaries, tool downloads, build outputs or keys. Run core tests, relevant UI tests and genuine inference checks after engine/prompt changes. Record skipped hardware tests honestly. Changes to model identity require immutable metadata, licence review, checksum verification and product evaluation.

Pull requests should describe the concrete behaviour change and actual validation. Use the MIT licence for original contributions and declare third-party material. External publication and production signing remain owner actions.
