# Decisions

## D017 — Authorised source reporting and evidence-based metadata declarations

Owner publication/rendering confirmation and explicit configuration instruction authorise production reporting.json now; installed/collected APK/AAB remain unchanged and need a future configured rebuild/device check. New disclosure revision must be published separately before release. Use optional, non-ephemeral approximate-location/client-ID/diagnostic declarations from observed network/TLS/location metadata; operational troubleshooting/reliability falls within Google's Analytics purpose despite no app analytics SDK. Supabase's DPA covers associated logs under processor instructions, supporting the scoped service-provider sharing exception. Do not infer universal absence of precise location from one null-coordinate GET405, or Android acceptance from that request. Record no actual client metadata values.

## D016 — Privacy disclosures before application reporting activation

Use the approved owner/contact and Supabase endpoint in policy/preparation, while keeping production reporting.json disabled until the revised policy is approved and publicly accessible. Separate entirely local inference from optional network reporting and provider connection/diagnostic processing. Thirty days is live-report expiry subject to cleanup/service availability, not a provider-wide deletion guarantee; Sydney is the database region, not universal processing residency. Proposed Play collection is optional, non-ephemeral for retained data, with final provider-log/location/ID and service-provider-exception assessment required before submission. No new processor retention period or legal guarantee is invented.

## D015 — Read-only reporting health monitoring

Owner requests eight-hour/manual GitHub Actions checks; this supersedes the earlier blanket no-monitoring-traffic guidance without adding a separate keep-alive. Reuse the reporting Edge Function with a public status-only health route, calling a service-role-only STABLE/security-invoker SELECT true RPC through read-only PostgREST GET. No report access/state or client credentials. No checkout/GitHub token permissions/secrets; short deadlines and generic failures. Monitoring may mitigate Free inactivity pauses, but provider pausing and delayed/disabled Actions prevent any availability guarantee. Backend deployment and workflow publication remain separate owner actions; no changes to private report security.

## D014 — Supabase instead of planned self-hosted reporting

Owner selects existing Free/Sydney project ioaeedofjucocjetdkmb. Public Edge Function uses server-only service-role credential and atomic privileged PostgreSQL RPC; no app key/account/direct table access. Forced RLS and explicit schema/table/function revocations. Keep current JSON/receipt semantics, including accepting then discarding computed client isValid. Use persistent global100/min rather than trusting caller-forwarded IPs; no IP fingerprint storage.10k quota, idempotent retries/conflict rejection, owner-only receipt deletion and30-day hourly/submit-time cleanup. Free pauses interrupt availability and cleanup; no artificial keep-alive. C# receiver remains alternative. Do not enable the app endpoint or rebuild binaries before separately authorised live deployment/acceptance and privacy updates.

## D013 — final usability and original general fantasy

Owner authorised fast-forward to main and accepted current response quality for initial release subject to safety. Use Avalonia12.2.1's existing InputPaneAwareDecorator only on Android, clear mobile focus on Send/New, and retain desktop automatic focus. Keep normal manual focus/Back and multiline input. General fantasy personalityfantasy-1 removes franchise-specific direction without model changes or optimisation. Public source/About/listings updated; historical evidence preserved. Same native engine, identity assets, tagline, privacy/reporting/safety and packaging architecture. Targeted S22 acceptance plus70 tests passed; publication gates remain separate.

## D012 — physical Android JNI and native ABI correction

S22 testing reproduced missing startup JNI callbacks in incremental static marshal-method output. Disable AndroidEnableMarshalMethods using supported dynamic registration; keep trimming/AOT settings. Real inference then exposed the original native pin error: c0c7e147 matches LLamaSharp0.28, not the installed0.30. Correct the source/checksum to815a2a5915f22ce6a760c676389c5dfe8535c08f per the actual NuGet README. This supersedes D004's incorrect revision assertion. Rebuild the same CPU ARM64 libraries with16KB flags; retain model/personality/API/asset delivery. See docs/ANDROID_STARTUP_FIX.md for observed evidence and acceptance scope.

## D010 — minimum Play candidate scope (supersedes earlier offline-reporting conflict)

The new owner brief permits HTTPS only for explicitly confirmed user reports. Keep inference offline and existing Qwen2.5 1.5B, native integration and identity. Add a small anonymous report API with bounded payloads, rate limits, private file storage, quota and expiry; no app secret, analytics, prompt/history or device ID transmission. Endpoint is deliberately unconfigured until owner deploys/configures an approved destination/contact/retention. No infrastructure deployed. One prompt revision uses concise original fantasy comparisons, with familiar Middle-earth references optional; storefront avoids franchise branding. Keep c06f8a0 intact and work on a local release branch.

## D011 — bounded implementation outcome

Trail-1 is the only prompt revision:18 reused prompts,14 actual generated replies,4 guarded, no extra models/tuning. Better simple fantasy connections, with some weak/non-fantasy replies retained honestly. Output uses a192-character rolling review window, so short replies may appear complete and longer safe ones still stream; matches are withheld/replaced and not remembered. English topic guards are deliberately conservative and are not comprehensive semantic moderation. Preserve ordinary streaming/cancellation/copy/new mechanics and native code. Android0.2.0/code2 retains API36/ARM64/install-time model delivery, adds explicit INTERNET for reports, and checks extraction free space. Reporting deployment/actual-device acceptance/privacy/IP/signing decisions remain mandatory. No Windows packaging was performed; shared compatibility build passed.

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

## D007 — preview model and unresolved quality

Qwen2.5-1.5B-Instruct bartowski Q4_K_M is the engineering-preview baseline, under 1 GB, but not a successful final quality selection. Five candidates were measured; smaller models often abandon the domain, while 1.7B Qwen3 did not justify its size and 0.8B Qwen3.5 remained confused. Shire-3 uses a compact system prompt and explicit per-user analogy task at temperature .5. Retain all outputs and known failures. Do not expand optional UI features as a substitute for improving model quality. No model fine-tuning performed.

## D008 — Android delivery and debug configuration

Use an install-time model asset pack for AAB and a standalone bundled model for local APK testing. AssetManager extraction into app-private storage is integrity checked and does not require network permission, at the cost of extra disk usage. Disable the debug mode that inserts Internet permission; keep standard test signing in ignored workspace storage. Production signing remains separate. PublishTrimmed/AOT disabled for initial compatibility; smaller release size can follow actual device verification.

## D009 — packaging provenance and testing identity

Windows self-contained publishing includes app-local VC CRT release files from the licensed Visual Studio Redist directory, not system DLLs. Export package metadata/available notices and retain font/native/model licences. Default MSIX is explicitly unsigned-testing with Microsoft's special publisher OID; the Store identity template omits it. No keys or installers are installed on the host. Final package hashes are generated after collection and checked independently.
