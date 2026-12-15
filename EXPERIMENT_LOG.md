# Autonomous engineering record

## 2026-12-16 — Backend health monitoring

Recorded owner-confirmed natural Cron run1/succeeded/1 row,2026-12-15 22:17:00.149724–22:17:00.153549 UTC; scheduler acceptance passed (owner evidence, not newly queried). Prepared eight-hour/manual credential-free GitHub workflow with HTTPS verification, no redirects,10-second deadline, bounded status-only output and failed exit on unhealthy. Reused submit-report Edge runtime; new GET /health calls a service-role-only STABLE/security-invoker SELECT true RPC with3-second deadline. No report access or limiter writes; existing RLS/grants retained.

Local PostgreSQL read-only/grant checks,9 Deno tests (including real C# reporting regressions),10 actual workflow-script Node tests and type/format/lint passed. All databases isolated/loopback-only; no hosted requests, synthetic hosted reports, deployment, app/native builds, paid services or push. Exact owner deployment/Actions activation and Free/Actions availability limits documented in supabase/README.md. Health is prepared, not live or remotely verified.

## 2026-12-16 — Hosted Supabase acceptance

Owner had deployed both migrations/function and linked authenticated CLI 3.6.0. Synthetic real HTTPS checks passed for public gateway/no app key, validation/status/size limits, durable matching receipts, duplicates/conflicts, actual C# consent/serializer/receipt contract and persistent rate limiting (100 HTTP 201 and one HTTP 429 with Retry-After 60 in one minute; counter 101). Public-key Data API and actual SQL role checks confirmed restrictions; forced RLS/postgres policies matched migrations. Hosted expiry removed a 31-day synthetic row and preserved a fresh row in a rolled-back transaction. Both synthetic receipts then returned true/false deletion; independent final query confirmed zero acceptance reports. No unrelated report data was exposed or deletion committed.

pg_cron 1.6.4 job active at `17 * * * *` (GMT) under postgres, but no execution history as of 09:03 AEDT; scheduled-run acceptance remains outstanding. Exact evidence/follow-up in supabase/HOSTED_ACCEPTANCE.md. No redeployment/configuration change, credentials disclosure, app/native rebuild, artifact change or push. App reporting remains unconfigured and publication gates remain.

## 2026-12-16 — Supabase reporting preparation

Owner requested a minimal backend for existing Free Sydney project, without deployment or Android/native rebuilds. Added private PostgreSQL migration, forced RLS/restrictive grants, service-role-only atomic storage RPC, public submit-report Edge Function and30-day Cron migration. Reused ContentReport/receipt/version/length semantics; actual C# integration exposed its serialized computed isValid getter, now accepted and ignored server-side. Persistent global100/min limit avoids trusting spoofable IP headers; duplicates/quota/expiry/deletion are serialized in PostgreSQL. C# receiver retained unchanged as an alternative.

Focused local verification used isolated loopback PostgreSQL17.11, Deno2.9.7 and the actual C# HttpReportSender.6 Deno tests plus SQL assertions passed for persistence, invalid/oversize rejection, concurrent duplicates/conflicts, persistent counters/429, unauthorised grants/RLS, deletion,30-day expiry and quota. Local PostgREST boundary adapted to psql; hosted TLS/gateway and pg_cron scheduler not tested. Type/format/lint checks passed. Prepared explicit owner CLI/login/deployment steps and Free-pausing/retention caveat; no keep-alive, project deployment, costs, secrets in chat, app changes, artifact rebuild or remote push.

## 2026-12-15 — final Android usability and fantasy positioning

Owner requested local integration into main, keyboard corrections and original general fantasy positioning, accepting initial quality subject to safety. Verified clean tree and fast-forwarded main fromc06f8a0 to6aef833 without rewriting history/tag. Reused built-in Avalonia keyboard resizing and Android-only focus changes; preserved desktop focus. Personalityfantasy-1/public text remove franchise direction; no model research/tuning, new dependencies or native rebuild.70 regressions passed. Small model-free diagnostic reused prepared private model; one final full AAB/test APK pair rebuilt and structurally validated.

Final APK on physical S22 passed launch without IME, visible multiline composer/Send above IME, dismissal on submission, real reply without automatic reopening (one24.1s turn), response scrolling, manual refocus, Back, New and cold relaunch. App-PID logs had no fatal events. Four captures exclude system bars/notification icons and contain only controlled test text. App remains installed. Source4d69bbd and following evidence commit are local only. Broader device/safety,16KB runtime/splits, live reporting/privacy and owner signing/declarations remain mandatory; no push/deployment/publication.

## 2026-12-15 — owner-reported physical Android crash

Owner reported a reproducible startup JNI exception and authorised app-scoped testing on an attached S22. Captured app-PID runtime messages and generated bindings; a model-free Release comparison isolated loss of static JNI exports during manifest-triggered incremental builds. Explicit dynamic registration fixed startup. Real inference then exposed the original engine pin mistake: c0c7e147 is the0.28 ABI, while installed LLamaSharp0.30 requires815a2a59. Native diagnostics showed invalid context values, unsupported context type and a null-context SIGSEGV. Corrected the pin/checksum, rebuilt only the existing Android CPU libraries with the same16KB/ARM64 flags, removed temporary logging and verified a real diagnostic reply using retained model storage.

Rebuilt full unsigned AAB and bundletool-derived test APK, verified model/native/ELF/RELRO/ZIP/API/permission/bundle integrity and refreshed hashes. All69 regressions passed. Final APK on S22/API36/4KB passed startup, visible UI, model preparation/recovery, real reply (single26.0s observation) and force-stop/cold relaunch; accepted process logs had no fatal events. App-only data reset was used; interrupted preparation recovered after Android reclaimed a background process. An unintended launcher capture was deleted and excluded. Actual app screenshots and limitations are documented in docs/ANDROID_STARTUP_FIX.md. No model/prompt changes, managed upgrades, production keys, push, deployment or publication; baselinec06f8a0 intact.16KB runtime, live reporting, split delivery and broader release gates remain open.

## 2026-12-15 — subsequent minimum Google Play release brief

Human supplied a second bounded release brief (docs/PLAY_RELEASE_BRIEF.md), permitting only explicit reporting network use and relaxing perfect lore/humour requirements. Preserved original experiment c06f8a0/tag, new local play-release-candidate branch. Implemented report review/confirmation, strict HTTPS receipt client and small undeployed ASP.NET receiver with private atomic storage, idempotency, size/rate/quota limits and expiry. Added English input/output guards, Unicode normalisation, rolling output review, extraction-space handling and full offline/HTML privacy. One trail-1 prompt revision, same model/engine:18 reused cases,14 real replies/4 guards; retained improvements and misses without claiming exceptional quality. No further models or tuning.

60 Core +4 receiver +5 UI tests passed, including real inference UI and consent/failure/retry/persistence/expiry cases. Android0.2/code2 AAB built unsigned; release-derived test-key APK generated with SDK bundletool and explicit aapt2 (the SDK jar omits bundled aapt2). Native/model/ZIP/manifest/version/permission/bundle validation and checksums passed. No connected device, live reporting, production signing, costs, push, deployment or store submission. Original artwork reused; Play feature format converted to opaque24-bit without visual changes. Store/privacy/contact/retention/device/IP/signing gates explicitly retained. This work is subsequent to, not part of, the original one-prompt experiment.

## 2026-12-15 — M0 started

Human input: comprehensive original specification supplied as one attachment; repository/environment context supplied by owner. Agent: Codex, GPT-6 per execution instructions; exact service configuration and credit use unavailable. No human implementation assistance at this point.

Inspected empty repository and installed .NET SDK/workloads. Preserved complete brief and created recovery documents. WMI hardware inspection denied; use alternative nonprivileged diagnostics where practical. Researching official Avalonia, inference binding, model and store requirements. No elapsed-time or credit metrics inferred.

## 2026-12-15 — M1/M2 evidence

Implemented bounded conversation state, prompt configuration, conservative urgent/harm phrase guard, checksum validation, serialised native lifecycle, inference CLI and 60 original evaluation cases. 23 isolated unit tests pass. Acquired three Apache-2.0 GGUFs with pinned revisions/checksums; executed genuine inference with two personality variants on the first two and the few-shot variant on the third. Smaller-model quality failed qualitative inspection. Third 1.5B candidate retains inconsistent lore and comparison quality; no fabricated scores assigned.

LLamaSharp CPU package lacks Android natives. Built its exact llama.cpp revision with installed Android NDK r28c and Visual Studio CMake/Ninja; inspected libllama ELF. Implemented shared Avalonia chat UI, About/privacy information, original SVG/PNG/ICO branding, Windows host and Android asset extraction/lifecycle host. Build-driven corrections: ModelParams API, explicit tokenizer encoding, clipboard extension namespace. No owner intervention beyond initial requirements; sandbox escalations used for authorised downloads/builds/local Git writes. No remote publication.

## 2026-12-15 — M3–M7 integration and distribution

Windows UI built and native startup smoke executed hidden. Added actual-control headless Skia tests/captures. Final unit count 26; UI count 4, including real model streaming/copy/stop/new and error/safety paths. Native lifecycle check passed cancellation/recovery/multi-turn/idempotent disposal/use-after-disposal. Fixed sampling-chain disposal after inspecting the binding API.

Evaluated Qwen2.5 0.5B, Qwen3 0.6B and Qwen2.5 1.5B against 60 original prompts. Added 1.7B Qwen3 and 0.8B Qwen3.5 ten-case comparisons. Tried long, few-shot and direct-wrapper prompts; inspected binding prompt tokenisation and tried a larger batch; no adequate lore/humour quality. Retained Qwen2.5 1.5B as preview baseline. Final shire-3 run: 60 outputs, eight deterministic guards, 1.943 s median generated reply, 1,134.3 MiB peak exploratory process working set. Subjective scores remain unassigned. Weak analogies and invented lore explicitly block quality acceptance.

Android build required valid resource filenames, actual installed JDK and an ignored workspace test keystore. Debug tooling unexpectedly added Internet permission; final configuration disables that debug mode and APK audit passes. Native ELF/RELRO/ZIP alignment audit implemented; corrected its overstrict assumption about the .NET assembly-store RELRO boundary after inspecting headers. Test APK and unsigned release AAB with install-time model pack built; bundletool validate passed. No device/emulator present, so no Android runtime success claimed.

Built Windows self-contained ZIP and unsigned MSIX, including licensed Visual Studio app-local CRT release files. Exported 101 dependency records and upstream notices, including Inter OFL and native notices. Added Microsoft's unsigned-testing publisher OID to default test MSIX; Store template remains owner-configurable. Full package/model/native/notices and checksum audits implemented. Rebuilt packages after source/licensing refinements so reviewable artifacts match the implementation. Production signing and all publication withheld.

## 2026-12-15 — M8/M9 documentation and audit

Created README/branding assets, real-control capture provenance, model card and raw evaluations, architecture/lifecycle diagrams, build scripts/CI instructions, privacy/security/contributing/changelog/source licence, licensing inventory, legal considerations, store drafts, physical/manual acceptance checklist and portfolio case study. Pinned official current GitHub Action commits; no remote CI execution. Requirement audit explicitly separates implementation from runtime/certification/legal/quality gates. Final artifact collection/checksum audit and local commits complete the handover work; exact commit IDs/artifact metadata recorded in owner handover after verification.

## 2026-12-15 — final safety review correction

Code review found UI model resolution (including Android first-use extraction) preceded the core urgent-message guard. Moved guard routing before model preparation and added a UI regression test whose model resolver must never be called. Ordinary generation still uses the same core safeguards and genuine inference path. Rebuilt source/tests and all four artifacts, refreshing integrity evidence; this closes a first-use safety-response latency defect without adding remote services.
