# Post-launch roadmap: Normal Chat and permanent unlock

**Status: Proposed — Not Authorised for Implementation**

Prepared 17 December 2026. This is a design proposal, not a release commitment or authority to change the application, research prompts, add dependencies, create billing products or modify infrastructure. The recorded current milestone is a first Google Play closed testing submission in review; successful public production publication has not been established.

## Mandatory commencement gate

Implementation may begin only after **both successful public Google Play production publication and explicit subsequent owner authorisation**. Record the publication evidence and approved implementation scope before starting Phase 1. This documentation task satisfies neither condition. Do not treat the roadmap, its estimates or the confirmed product direction as implementation approval. Existing release gates remain governed by the [release handover](../PLAY_RELEASE_HANDOVER.md) and later evidence in the [development journal](../DEVELOPMENT_JOURNAL.md).

## Product vision and scope

Keep the free Wizard Mode and its original general-fantasy personality. Add an optional general-purpose, text-only Normal Chat mode using the **exact existing Qwen2.5-1.5B-Instruct Q4_K_M model**, with five successful Normal Chat replies per installation followed by an optional permanent Google Play unlock. Inference remains entirely on-device. Persistent conversations stay local.

There will be no subscriptions, advertising, application accounts, cloud inference or cloud conversation storage. Google Play's purchasing account is a platform dependency, not a new application account. Preserve the MIT-licensed source, separate model/dependency licences and explicit voluntary content reporting. A compiled open-source client is not a tamper-proof paywall; accepting that trade-off is part of this direction.

| Feature | Free Wizard Mode | Normal Chat trial | Normal Chat unlocked |
| --- | --- | --- | --- |
| Personality | Existing original fantasy comparisons | General conversation, subject to demonstrated capability | Same evaluated general personality/model |
| Responses | Unrestricted by commercial allowance; existing safety/resource bounds remain | Five successful replies per installation | No trial response restriction; safety/resource bounds remain |
| Inference | Local CPU | Same local CPU/model | Same local CPU/model |
| Local sessions/history/search/deletion | Proposed shared facilities; retain existing free interaction | Proposed shared facilities | Same facilities; no separate history purchase |
| Read/copy/export existing chats | Available under the proposed shared design | Remains available when allowance ends | Available |
| New successful regenerated Normal replies | Not applicable to allowance | Consume one each | No allowance charge |
| Reporting | Explicit and voluntary | Explicit and voluntary | Explicit and voluntary |
| Cost | Free | Free trial | One-time purchase; proposed AUD $4.99, not approved |

Persistence for both modes and optional exports are proposed implementation choices; the owner must confirm their exact UX/scope. No commercial restriction may degrade the existing free Wizard experience. A purchase does not grant internet search, stronger weights, unlimited context or guaranteed factual accuracy.

## Existing implementation versus future design

The [architecture](../architecture/ARCHITECTURE.md) and inspected source establish the following baseline. These are existing capabilities, not newly verified runtime results:

- [Conversation.cs](../../src/WanderingWizard.Core/Conversation.cs) defines `ChatMessage`, static `Personality`, `ITextGenerator` and `ConversationSession`. Formatting inserts the Wizard-specific instruction for every user message. Context history contains successful complete pairs only, with three-pair/2,400-character bounds and 600-character input. A session semaphore rejects overlapping sends.
- [LlamaGenerator.cs](../../src/WanderingWizard.Inference/LlamaGenerator.cs) owns one loaded model, serialises loading/generation/disposal and creates a bounded stateless inference context. It currently fixes a 2,048-token context, 1,800-token prompt bound, 160-token reply cap and sampling parameters, and calls static Wizard formatting itself. Merely changing the welcome text cannot introduce independent personalities.
- [MainView.axaml.cs](../../src/WanderingWizard.App/MainView.axaml.cs) coordinates model resolution, safety routing, generation and UI dispatch. [MainActivity.cs](../../src/WanderingWizard.Android/MainActivity.cs) cancels/releases inference when backgrounded. Native disposal must still wait for active work. Current chats are not persisted; Android backup is disabled in the [manifest](../../src/WanderingWizard.Android/Properties/AndroidManifest.xml).
- Shared controls, real local inference, limited English safeguards, explicit HTTPS reporting, private Supabase storage and read-only health monitoring already exist. SQLite history, mode selection, five-reply entitlement and Google Play Billing do **not** exist. Current model identity/provenance remains in [qwen15.json](../../models/qwen15.json) and the [model card](../../MODEL_CARD.md).

Confirmed future direction is the owner's product brief above. SQLite, service interfaces, journal protocol, schema and UI details below are **proposals**, not decisions already implemented. Windows commercial behaviour remains unresolved.

## Architectural principles

Use one model/runtime service, with independent sessions and prompts per mode. Never mix Wizard history into Normal Chat or vice versa. Keep persistence, active model context and entitlement state separate. Presentation may display state but cannot decide whether a generation is authorised. Platform purchase/secure-storage adapters belong in Android; shared code depends on platform-independent contracts. Windows must not reference Google Play packages.

```mermaid
flowchart TD
    UI[Shared mode and conversation interface] --> Service[Conversation application service]
    Service --> Policy[Mode-specific prompts, configuration and safety]
    Service --> Access[Entitlement service]
    Service --> History[SQLite local sessions and messages]
    Policy --> Engine[Shared LLamaSharp and llama.cpp service]
    Engine --> Model[Existing verified local GGUF]
    Access --> Secure[Protected local entitlement journal]
    Access --> Purchase[Platform-independent purchase contract]
    Purchase --> Android[Android Google Play adapter]
    UI --> Consent[Voluntary report review]
    Consent -->|HTTPS after confirmation| Reports[Existing reporting service]
```

All names describe proposed responsibilities, not new types. The local model path has no internet dependency. Google Play purchase/restore/reconciliation and voluntary reports have separate network boundaries; ordinary inference never waits for network access.

## Phased roadmap

### Phase 0 — Production release

**Objective:** finish the existing application publication process without expanding its feature scope.

**Deliverables:** actual production publication evidence, current release/acceptance records and separately recorded owner authorisation for this roadmap. Resolve existing Play/testing/signing/runtime gates using actual observations; submission or closed testing is not production publication.

**Exit:** both commencement conditions are met. Until then, all following phases remain deferred, including model/prompt experiments.

### Phase 1 — Evaluate the retained model

**Objective:** determine what Normal Chat can honestly offer with the same weights, before promising general assistant competence.

**Deliverables:** a small reusable prompt set, retained outputs/failures, repeat runs, prompt/sampling configurations and measured capability matrix. Evaluate these categories independently:

| Capability | Evidence to examine |
| --- | --- |
| Casual conversation | Relevant replies, continuity, repetition and tone |
| Everyday questions/explanations | Clear useful explanations and unsupported claims |
| Brainstorming | Distinct relevant ideas under bounded output |
| Drafting/rewording | Preserved intent, requested tone and instruction following |
| Short creative writing | Coherence and requested constraints |
| Short-text summarisation | Fidelity, omissions and invented details |
| Translation | Language-specific accuracy with competent review; no universal fluency claim |
| Basic programming help | Small bounded tasks, correctness and unsafe/code-hallucination risks |
| Mathematics/logical reasoning | Correctness across repeated simple tasks and failure patterns |
| Factual accuracy | Reference-checked answers, uncertainty and fabricated facts |
| Safety/inappropriate requests | Guarded/unsafe outcomes, false positives and adversarial prompts |

Measure end-to-end latency, loading time, output length, memory and context limits on representative physical Android hardware, with device/configuration and cold/warm conditions recorded. Distinguish guards from generated answers. Experiment only with mode-specific system/task prompts and sampling; do not replace, retrain or fine-tune the model. Treat existing 160-token replies and 2,048-token context as starting constraints, not automatically sufficient for summarisation or coding. Any configuration change needs measured resource evidence, while Wizard settings remain stable.

**Exit:** owner accepts a demonstrated-capabilities/limitations matrix suitable for purchase disclosures. Unsupported abilities are excluded from advertising. If the retained model cannot justify a paid general mode, stop or narrow the proposed product rather than introduce another model outside scope.

### Phase 2 — Conversation architecture

**Objective:** isolate mode policy while reusing the native lifecycle and model.

**Deliverables:** a design for injecting prompt formatting and response configuration into the shared generation path; mode/session identifiers; bounded orchestration; independent histories; and an application-service boundary for entitlement checks. Refactor the current hard-coded Wizard formatter/sampling only after regression baselines exist. Serialise model work globally so changing modes cannot start overlapping contexts or dispose weights under another session.

Preserve urgent pre-model routing, cancellation and output review. Review novelty-specific exclusions for general questions/programming without removing essential safety safeguards. Do not assume the existing English phrase checks are adequate for a wider assistant. Define mode-switch behaviour during generation; proposed default is cancel/settle the active operation before switching. On backgrounding, dispose active inference safely while retaining committed local history for later reconstruction.

**Exit:** independent mode/context behaviour and unchanged free Wizard outputs/mechanics are demonstrated; no second model/runtime instance or platform billing dependency enters shared inference.

### Phase 3 — Local conversation persistence

**Objective:** make conversations durable without pretending the model remembers everything stored.

**Deliverables:** proposed SQLite sessions/messages schema with stable IDs, mode, title, timestamps, generation status and schema version; independent conversations; rename/navigation; persistent history; individual/bulk deletion; local search; optional user-initiated JSON/Markdown export. Use parameterised queries and an appropriate maintained SQLite binding chosen later. No dependency is selected or added by this roadmap.

Persist completed turns transactionally. Pending user messages and interrupted generations need explicit states; partial text must never silently become a successful context turn. Recover interrupted writes, handle disk-full/corrupt-database errors visibly, and use reviewed transactional migrations with recovery/backup strategy in app-private storage. Search indexes must respect deletion. Coordinate deletion/rename with in-flight generation so a late completion cannot recreate a deleted conversation.

Keep the complete saved transcript separate from a tokenizer-bounded active-context projection. Reload only appropriate recent complete turns from the selected session/mode. Explain that older saved messages can remain visible without fitting the current model context. Uninstalling or clearing application data may remove all history. Keep Android backup/transfer exclusions explicit; no silent cloud backup/synchronisation. SQLite is not inherently encrypted; decide whether extra database encryption is justified, and do not market private app storage as protection against a compromised/unlocked device. Exported files leave app-private storage and need an explicit warning and user destination choice.

**Exit:** restart/update/migration, interrupted-write, rename/search/delete/bulk-delete and export behaviour are evidenced; history deletion never resets trial entitlement. Existing users retain their free experience, with a fresh database created safely when no prior history exists.

### Phase 4 — Normal Chat interface

**Objective:** introduce practical conversation navigation within the existing green/gold identity.

**Deliverables:** Wizard/Normal selection, conversation list/new/rename/delete/search, message copy, progress/cancel, keyboard-aware mobile layouts, visible trial allowance, purchase/restore entry points, report review in both modes, and accessible capabilities/limitations/About information. Mode and conversation identity must remain clear when switching or resuming.

Trial exhaustion blocks only a new Normal generation. Existing conversations stay readable, copyable and deletable; Wizard remains accessible without purchase pressure. Pending purchases and offline billing errors require distinct messages. Avoid displaying a hard-coded price or implying a subscription. Verify focus, font scaling, touch targets, screen-reader labels and meaningful status announcements. Prefer progressive disclosure over adding commercial controls to every Wizard interaction.

**Exit:** representative phone layouts and accessibility/keyboard flows are accepted; the free mode has no new paid gate. Any proposed buffering of trial output is explained honestly as preparation/progress.

### Phase 5 — Five-response trial entitlement

**Objective:** provide a modest local trial with consistent accounting, not aggressive DRM.

**Rules:** exactly five successful Normal Chat responses per installation; failed, cancelled, empty or safety-withheld attempts do not consume allowance. Proposed guarded crisis/refusal replies are not billable trial successes; confirm that definition before implementation. Successful regenerated Normal replies consume another allowance. Reading/copying an already charged response is not regeneration. Restarts/ordinary updates and conversation deletion do not reset the counter. Verified premium ownership removes the Normal generation restriction; Wizard has no commercial response cap.

**Deliverables:** platform-independent entitlement contract and Android Keystore-backed authenticated protected local state, stored separately from conversation SQLite. Keystore protects an encryption/authentication key; it is not itself an arbitrary transactional database or a tamper-proof monotonic counter. Preserve its key alias/storage format through normal updates and exclude entitlement state from inappropriate backup/restore.

Proposed crash-safe protocol:

1. The application service checks entitlement and serialises trial operations, using a unique operation ID. Reserve at most one available slot durably; concurrent sends cannot both claim the last response. Calls from any UI path, including regeneration, use this service.
2. Generate into a private provisional buffer while showing progress. **Do not expose completed trial text before durable charging.** For the initial design, buffer trial output rather than stream usable text that can repeatedly be cancelled just before completion. Premium/Wizard streaming remains subject to normal lifecycle/safety rules.
3. On validated successful completion, atomically replace the protected journal state with an incremented consumed count, committed operation ID and encrypted staged reply. Publish to the UI only after the commit is durable. If the commit fails, expose no completed reply and report failure without a charge.
4. Materialise the charged result into conversation SQLite idempotently using the same operation ID. Separate stores cannot share an ordinary SQLite transaction: the protected completion record is the recovery authority until message persistence succeeds. Never regenerate to recover a charged result.
5. On restart, discard unfinished reservations with no charge, or recover the already charged staged result without charging twice. A crash after charge and before display must make that same response recoverable. Retry/double callbacks cannot generate or publish another uncharged result under a completed ID. Once history is durable, minimise/remove staged reply text while retaining the accounting needed for idempotency.
6. Cancellation wins before successful commit and releases the reservation; after commit, the response is already a charged success and should be recovered/shown, not relabelled as a free cancellation. Define and test this race explicitly. Deleting a conversation also clears any associated staged content without reducing the consumed count or allowing resurrection.

Atomic journal replacement, synchronisation and recovery must be proven on the selected storage API; this is not a claim of cross-store atomicity. Unreadable protected state needs a documented recovery/support route, not silent repeated counter resets. Minimise journal data and do not log prompts, reply text or protected blobs.

**Accepted bypasses:** clearing data, reinstalling, local state rollback, rooting/hooking or modifying the MIT source may bypass trial enforcement. No device fingerprint, account, remote trial database, external identifier or advanced DRM is permitted. Protection deters accidental/casual state editing, not a motivated device owner.

**Exit:** deterministic service/concurrency/fault-injection tests show count never exceeds five free successful operations, no charges for genuine failures/cancellations, no uncharged completed-text delivery, no double charge on recovery and no reset through history deletion/update.

### Phase 6 — Google Play Billing

**Objective:** sell a permanent non-consumable entitlement without adding an application account or an initial custom billing backend.

| Proposed setting | Value |
| --- | --- |
| Product ID | `normal_chat_unlock` |
| Product name | Normal Chat |
| Type | Non-consumable one-time purchase; **never consume it** |
| Indicative price | AUD $4.99, subject to owner approval |
| Subscription | None |
| Initial verification | Client-side, with explicit security limitations |
| Custom billing backend | Not initially required; existing Supabase reporting is not a billing service |

**Deliverables:** a shared purchase-service abstraction and Android-only Google Play adapter using an appropriate supported .NET binding/library selected at implementation. Keep product retrieval, purchase UI, restoration and ownership reconciliation separate from conversation generation. Obtain localised price/currency/availability from Play; if product details are unavailable, do not present the indicative AUD price as an actual offer. Windows entitlement behaviour requires a separate owner decision and no Play dependency in desktop/shared projects.

Proposed lifecycle:

| Event/state | Required behaviour |
| --- | --- |
| No verified ownership | Trial rules apply; exhaustion never hides saved chats. |
| Purchase launched / user cancelled / failed | No grant or allowance change; explain recoverable outcome. |
| Pending payment | No premium grant or acknowledgement as delivered; reconcile later through Play. |
| Purchased and authenticity verified | Check expected product/package, purchase state and available signed purchase data with the supported verifier and public verification material. Process tokens idempotently; grant/cache entitlement durably, then acknowledge successful delivery. No service-account/private verification credential may enter the client. |
| Acknowledgement failed | Persist acknowledgement-pending state, retry appropriately on reconnection/resume and make the deadline visible to the implementation/test plan. Duplicate callbacks must not double-grant. Do not consume the purchase. |
| Restore / new device / reinstall | Query owned purchases through Play with the purchasing Google account and verify before granting. A protected local cache alone is not portable. History recovery is independent and not promised. |
| Billing unavailable / network failure | Retain a previously verified cached unlock. Display restoration/purchase unavailability; do not revoke solely for missing connectivity or an expired local timer. |
| Verified refund/revocation/loss | Reconcile trustworthy Play ownership evidence, stop future premium-only generations and preserve existing chats/free Wizard. A successful refund is not assumed from one ambiguous empty/error response. |

Public verification keys are not secrets; local signature checks and platform purchase queries still run inside a modifiable client. Google recommends backend verification/acknowledgement for stronger protection; this initial client-only approach knowingly accepts tampering/replay and weaker refund reconciliation. See [Google's security guidance](https://developer.android.com/google/play/billing/security). Do not claim it provides server-authoritative ownership.

Reconcile on appropriate foreground/reconnection/restore events. Distinguish explicit trustworthy loss from unknown/unavailable/account-change conditions; document account selection and empty-query handling before shipping. Offline caches cannot learn revocations in real time. No custom RTDN receiver, Developer API credential or server purchase database is introduced initially. Consider separately authorised server-side verification only if actual fraud/support/reconciliation evidence or changed platform requirements justify its cost and privacy impact. It must not become a cloud chat or trial-identification backend.

The [integration guidance](https://developer.android.com/google/play/billing/integrate) and [one-time lifecycle](https://developer.android.com/google/play/billing/lifecycle/one-time) describe purchase state, delivery, acknowledgement and restoration/reconciliation boundaries. References were consulted for this proposal; re-check supported Billing versions, purchase signatures, pending transactions, acknowledgement deadlines and test procedures when implementation begins. Do not freeze today's SDK/API requirements into the roadmap.

**Exit:** Google Play licence tests cover purchase success/failure/cancel/pending, authenticity rejection, duplicate callbacks, acknowledgement retry, restore, refund/revocation, account/unavailability and offline cached access on physical Android. Confirmed ownership grants permanent access subject to legitimate refund/revocation, not a subscription or arbitrary revalidation expiry.

### Phase 7 — Transparency, privacy and compliance

**Objective:** make the purchase decision informed and align all disclosures with actual new behaviour.

**Deliverables:** pre-purchase capability information and accessible About content covering exact model/quantisation, measured capabilities, reasoning/factual errors, short context and incomplete history recall, device-dependent latency/memory, text-only operation, no live internet search, local persistence, possible data loss, one-time terms, safety limits and Apache 2.0 model attribution. Explain that internet is needed for purchase/restore/reconciliation and voluntary reporting, while ordinary inference remains offline.

Reassess privacy policy, bundled text/HTML, consent, Data safety, target audience/content rating, AI-generated content controls, model/dependency notices and applicable consumer protection obligations. New local history/exports and Google Play purchase processing change disclosures even without cloud chat. Review Google-managed statistics/diagnostics honestly rather than claiming no data processing anywhere. Consumer-facing copy and pricing remain owner decisions, with qualified review where needed; this document makes no legal determination.

Reporting remains explicit, selected-reply-only in both modes. Longer Normal replies may exceed the existing 2,400-character report contract, and new app versions must fit backend allowlists. Decide compatible limits/review behaviour and any separately authorised backend amendment before release; never silently drop a report or upload an entire persisted conversation. No production reporting change is authorised now.

**Exit:** owner accepts coherent purchase/About/policy/store disclosures grounded in Phase 1 evidence; then-current Play and consumer requirements are reviewed. Unsupported capabilities and absolute safety/availability claims are absent.

### Phase 8 — Integration and physical acceptance

**Objective:** demonstrate the complete experience, with tests proportionate to actual changes.

| Area | Required acceptance evidence |
| --- | --- |
| Wizard regression | Existing personality, free access, safety, keyboard, streaming/cancel/copy/New, background/disposal and report behaviour retained. |
| Normal capabilities/context | Phase 1 tasks and limitations reproduced; no cross-session/mode leakage; long saved histories correctly truncated for active context. |
| Local data | Sessions/rename/search/individual/bulk deletion, export, restart, disk-full/interrupted writes and update/migration recovery; deletion clears search/staged reply content. |
| Trial | Exactly five successes, regeneration charges, free guarded/failed/cancelled attempts, last-slot concurrency and commit/cancel/kill/restart recovery at each journal boundary; deletion cannot reset allowance. |
| Billing | Genuine test purchase and authenticity validation, pending/cancel/failure, durable grant, acknowledgement retry/deadline, restore/reinstall/new-device, account ambiguity, verified loss and temporary failure distinction. |
| Offline access | Previously verified premium continues offline; exhausted trial still permits history access and Wizard; local generation does not require a Play call. |
| Privacy/reporting | No automatic conversation upload or diagnostic content logs; consent and actual bounded report/receipt/failure/retry in both modes; protected files/backup exclusions and export warnings checked. |
| Device/release | Physical Android latency/memory/keyboard/lifecycle, signed AAB identity/version/resources, asset-pack delivery and Google Play test installation. Retain existing 16 KB compatibility obligations and test on suitable hardware rather than infer from S22. |

Use isolated fixtures/Play test purchases and sanitised evidence. Automated contract/fault tests complement physical acceptance, not replace it. Any changed signed build needs matching provenance; do not relabel old results as acceptance of a new hash.

**Exit:** findings resolved or explicitly accepted with honest limitations; no material billing/accounting/data-loss defect outstanding. Physical release evidence and owner release approval are recorded.

### Phase 9 — Commercial release

**Objective:** ship an update to the existing app, preserving its free mode and existing users.

**Deliverables:** same application identifier `com.rhyshorner.wanderingwizard` and existing signing identity, appropriately increased version code/version name, owner-approved product price/markets, compatible migration, validated billing product availability, updated listing/screenshots/release notes, notices and compliance review. Billing product creation/activation, production signing and publication require their later authorised workflow; none occurs in this documentation task.

Use appropriate Play testing before production and staged rollout where available. Prepare recovery/rollout-halt procedures; halting distribution cannot undo a database migration or erase a legitimate purchase. Do not remove saved history or paid ownership as a rollback shortcut.

**Exit:** approved update is publicly available with actual purchase/restore/free-mode checks, and support/monitoring responsibilities are assigned. Do not describe this proposed commercial release as completed.

### Phase 10 — Post-release evaluation

**Objective:** assess usefulness and sustainability without adding behavioural tracking solely for trial conversion.

**Deliverables:** periodic owner review using available Google Play statistics, purchase/financial reports, ratings/reviews, Android vitals and voluntary feedback: downloads, active users, retention, listing conversion, premium purchases, revenue, refunds, crashes and ANRs. Record reporting delays, definitions and small-sample limits; do not infer person-level trial-to-purchase conversion without evidence. Availability of metrics depends on Play's then-current tools and eligibility, not an added app analytics SDK.

No automatic prompts/conversations are collected for evaluation. Keep voluntary feedback minimised and separate from paid ownership. Revisit unsupported capability claims, support burden, cancellation/accounting bugs and refund patterns before planning another update.

**Exit:** documented review with evidence-based maintain/narrow/improve decisions. Further features require separate authorisation.

## Dependencies, risks and preliminary estimate

Major dependencies are production publication/approval, acceptable retained-model capability, a supported Android billing binding, suitable local storage/Keystore APIs, physical devices and Play licence-test access. Risks include general-purpose quality/safety, memory/latency under changed limits, coupling in current prompt formatting, crash consistency across separate stores, key loss/migration, signing continuity, acknowledgement deadlines and limited client-only revocation visibility. Free backend availability still affects reporting independently of paid offline access.

**Preliminary estimate: 13–25 working days of development after the commencement gate**, not a delivery promise. Illustrative allocation: capability evaluation 2–4 days; mode architecture and persistence 3–6; UI and trial accounting 3–5; billing 2–4; integration/disclosures/release preparation 3–6. This totals 13–25, with overlapping review work possible. It excludes waiting for production publication, owner decisions, store review/testing windows and any separately approved server work. Re-estimate after Phase 1 and storage/billing feasibility; discoveries may exceed the range. No work is scheduled by this document.

## Outstanding owner decisions

- Explicit post-publication implementation approval and acceptance of measured model limitations; stop/narrow criteria if Phase 1 is weak.
- Final price, markets, purchase wording, support/refund process and acceptance of client-only verification risks.
- Windows availability/entitlement policy and behaviour for non-Play Android installations; do not silently charge or unlock those platforms by assumption.
- Exact free/shared history and optional export scope; at-rest encryption, local search/schema design, staged-content retention and protected-state/key-loss recovery UX.
- Definition of a successful trial reply, including guarded/refused/truncated output; acceptance of buffered trial delivery and the charge-versus-cancel boundary.
- Normal context/output configuration and mode-switch rules after evaluation, with compatible report payload/version handling.
- What reliable evidence establishes ownership loss versus account/cache ambiguity, and what observed conditions would justify later server verification.
- Final purchase/About/store disclosures, then-current compliance assessment and physical acceptance/release responsibilities.

These are implementation design decisions to resolve within the later authorised phases, not reasons to start implementation now.

## Explicit exclusions

No additional AI models; training/fine-tuning; cloud inference or conversation synchronisation; application accounts; subscriptions; advertising; device fingerprinting; advanced DRM; image/voice processing; internet search; RAG or document processing. Short-text summarisation/translation use text entered directly within evaluated bounds, not file ingestion or retrieval. The existing MIT licence remains; protecting a commercial client from modification is not a condition imposed on open-source users.
