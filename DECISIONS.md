# Decisions

## D001 — baseline

Use the owner's preferred .NET 10 / Avalonia / llama.cpp stack unless a measured blocker requires a documented change. This machine already has .NET 10 and Android workloads. Investigate maintained bindings before custom interop.

## D002 — privacy and distribution

No network use in the runtime application. Acquire checksum-pinned models with developer packaging scripts and bundle a verified model. No persisted conversation history in V1. Model and engine licensing are independent of MIT application source.

## D003 — release gates

Windows/Android runtime verification and store policy compliance are separate gates. Package production alone is not runtime acceptance. No signing, publication or legal-clearance claims without evidence and owner approval.

## D004 — inference binding

Use LLamaSharp 0.30.0, MIT, backed by its pinned llama.cpp revision c0c7e147e7efa6c5858754b47259ba4880f8a906. Windows uses the matching CPU NuGet package. Android requires a reproducible native build at the same revision because the CPU package lacks Android assets. Keep managed binding rather than custom ABI structs. Stateless execution with a bounded recent-turn prompt avoids cross-conversation KV cache leakage and simplifies cancellation.

## D005 — candidate models

Compare official Qwen2.5-0.5B-Instruct Q4_K_M (491,400,032 bytes) and bartowski quantisation of Qwen3-0.6B Q4_K_M (484,220,320 bytes). Both base models use Apache-2.0. Pin repository revisions, retain licences and record quantisation provenance. Qwen3 must disable thinking using the model's supported prompt convention. Selection follows actual inference evidence.

## D006 — Android store policy

Official Google Play pages checked 2026-12-15 require target API 36 for new submissions and in-app reporting of offensive generated content to developers. The offline/no-transmission specification conflicts with a remote reporting implementation. Prepare testing artifacts but block public Play submission until the owner approves a compliant, explicitly disclosed reporting design. A local flag alone must not be represented as compliant developer reporting. Native 16 KB page/RELRO/ZIP alignment and on-device tests remain separate acceptance gates.
