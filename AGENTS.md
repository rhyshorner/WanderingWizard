# Engineering instructions

Read SPECIFICATION.md, PROGRESS.md, RESUME.md, DECISIONS.md and git status before continuing. The complete owner brief is preserved verbatim in SPECIFICATION.md.

Build The Wandering Wizard: C#/.NET 10, shared Avalonia Windows x64 and Android ARM64 application, genuine offline llama.cpp inference, short original Middle-earth analogies. MIT original source; model/dependency licences remain separate. Provisional name; unofficial and unaffiliated.

Priorities: real inference, reliable lifecycle/cancellation, simple UI, both platforms, reproducible packaging, maintainability, visual quality and accurate documentation. Never substitute canned answers for inference or invent tests, benchmarks, screenshots or Android runtime acceptance. Deterministic safety responses are permitted and must be clearly documented as safeguards.

No telemetry, remote AI, accounts, browsing, tools or prompt logging. No production signing secrets. No external publication, pushes, deployments, purchases or store submissions without explicit owner approval. Ordinary implementation, dependency/model acquisition, local builds, tests and meaningful local commits are authorised.

Before each substantial work package record objective and acceptance criteria in PROGRESS.md. Afterwards record evidence, problems and next step; update RESUME.md and EXPERIMENT_LOG.md. Keep large models and build output out of Git. Verify checksums before model use and release packaging. Keep personality isolated and bound input, context and output. Do not block the UI thread with inference or checksum work. Dispose native resources only after active inference ends.

Use evidence-driven bounded retries. Continue independent work if a platform is blocked. Distinguish implemented, verified, partial, blocked and deferred work. The handover must honestly identify all remaining acceptance gates.
