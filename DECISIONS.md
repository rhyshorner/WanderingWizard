# Decisions

## D001 — baseline

Use the owner's preferred .NET 10 / Avalonia / llama.cpp stack unless a measured blocker requires a documented change. This machine already has .NET 10 and Android workloads. Investigate maintained bindings before custom interop.

## D002 — privacy and distribution

No network use in the runtime application. Acquire checksum-pinned models with developer packaging scripts and bundle a verified model. No persisted conversation history in V1. Model and engine licensing are independent of MIT application source.

## D003 — release gates

Windows/Android runtime verification and store policy compliance are separate gates. Package production alone is not runtime acceptance. No signing, publication or legal-clearance claims without evidence and owner approval.
