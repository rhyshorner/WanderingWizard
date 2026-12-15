# Google Play candidate 0.2.0

Prepared locally from c06f8a0, checked15 December2026. No submission, deployment, production key or release publication. **The supplied AAB is unsigned and reporting is unconfigured.** See [release handover](../PLAY_RELEASE_HANDOVER.md) and [reporting setup](../REPORTING.md).

Privacy/reporting update, 16 December 2026: developer Rhys Horner; public contact rhyshorner@gmail.com; proposed policy URL https://www.rhyshorner.com/wanderingwizard/privacy/. Supabase reporting is deployed and hosted checks/Cron are accepted. Owner confirms the health endpoint and manual Actions run #1 succeeded (9 seconds), with failed-workflow-only emails configured; natural scheduled Actions execution and actual failure email delivery remain unverified. Policy/consent source and standalone HTML are updated locally. Policy approval/public hosting, production app configuration, configured-device reporting and a future authorised rebuild remain release gates.

## Minimum listing draft

Title: **The Wandering Wizard** (working name; owner approval).

Short description: **A playful offline AI wizard for everyday predicaments and fantasy comparisons.**

Full description:

> Bring an overflowing calendar, a stubborn printer or a mountain of laundry to The Wandering Wizard. Wander through enchanted forests, ancient kingdoms and chaotic taverns, with wizards, dragons and magical quests as playful comparisons for everyday life. This original fantasy-themed novelty AI uses a small language model on your device's CPU.
>
> Read replies as they appear, stop a thought, copy an answer or start fresh. Ordinary chat works offline after installation. No account, ads, analytics or remote AI calls. The model is included in the installation; first use needs extra space to prepare it locally.
>
> Use Report on a reply to review and voluntarily send that selected reply, a reason, optional comments, app/model versions and a random receipt ID to Rhys Horner over HTTPS through Supabase. Your question and other chat messages are not attached separately, although a reply may repeat them. Reporting infrastructure processes connection information and diagnostic records as described in the privacy policy. Chat is never automatically uploaded.
>
> Small models can miss the joke, repeat themselves or invent details. This is adult-oriented fantasy entertainment, not professional advice, crisis care or a reliable factual reference. Content guards have limits.

Publish only after reporting is configured and accepted. Do not claim guaranteed humour/lore accuracy, comprehensive safety, low-RAM performance, zero data collection, or that every interaction stays offline. No marketing towards children. Category proposal: Entertainment; owner chooses Console category/tags and approves title/markets.

Release notes0.2.0: “Original fantasy comparisons; Android keyboard-friendly multiline chat; voluntary content reports with explicit confirmation; local content guards and first-use storage handling.” No prior public release is implied.

Assets:

- Icon: `assets/store/icon-512.png`, original512×512 PNG.
- Feature: `assets/store/feature-1024x500-play.png`, same original artwork encoded as24-bit RGB without alpha. Reproduce using `scripts/Prepare-PlayAssets.ps1`.
- Engineering captures: `docs/screenshots/play/` shows current compiled controls, including real-model chat. **These are headless Windows renders, not Android screenshots.** The reporting example uses a reserved test destination/fake transport. Current [physical S22 usability captures](../screenshots/android-usability/README.md) show general fantasy and corrected keyboard layout, excluding system bars/notification icons. Owner must review store suitability and capture configured real reporting before submission; never present test receipt evidence as live reporting.
- [Official asset requirements](https://support.google.com/googleplay/android-developer/answer/9866151?hl=en): feature1024×500 JPEG/24-bit PNG without alpha; screenshots JPEG/24-bit PNG, at least320px, max3840px and standard phone/tablet aspect ratio <=2.3. Capture at least two appropriate actual-device screens; inspect current Console form-factor requirements.
- Graphics are original procedural SVG/PNG/ICO written with agent assistance, not official artwork, film stills or actor likenesses. No image-generation model or altered-real-person imagery was used. Disclose the central AI text-chat feature and answer any current Console AI/asset questions truthfully; do not invent a blanket “no AI assistance” declaration or a non-existent questionnaire field.

## Current policy and package checks

| Area | Configuration / evidence / remaining acceptance |
|---|---|
| Target API | [New apps/updates currently require API36](https://support.google.com/googleplay/android-developer/answer/11926878?hl=en); target36, minimum31/Android12, ARM64 only |
| AI safety/reporting | [Chatbots must prevent restricted content and provide in-app developer reporting](https://support.google.com/googleplay/android-developer/answer/13985936?hl=en); guards/consent/client implemented, Supabase hosted checks/Cron accepted; configured Android device delivery still unverified |
| Restricted content | [Official examples](https://support.google.com/googleplay/android-developer/answer/14094294?hl=en) include child exploitation, harmful conduct, deception, bullying and malicious code; targeted guards/tests are proportionate English phrase checks, not comprehensive semantic moderation; owner adversarial acceptance required |
| 16KB native compatibility | [Official guidance](https://developer.android.com/guide/practices/page-sizes); packaged ARM64 LOAD/RELRO inspected, same engine as baseline; actual16KB runtime is still unverified |
| Delivery/size | [Limits](https://support.google.com/googleplay/android-developer/answer/9859372?hl=en): base500MB compressed, each pack1.5GB, cumulative install-time4GB. One install-time wizard_model pack; current base uncompressed119,872,058 bytes, model pack986,049,431 bytes, comfortably below those ceilings even before compression. ZIP-compressed sizes are estimates, not Play-calculated download sizes. Verify final Console sizes. |
| Permissions | INTERNET only for explicitly confirmed reports plus AndroidX private receiver signature permission. No storage/camera/mic/location/ad-ID permission. Backups and cleartext traffic disabled. Inference has no network call. |
| Version/identity | `com.rhyshorner.wanderingwizard`, code2/name0.2.0. Owner must approve permanent ID before first publication; increment code for any subsequently uploaded build. |
| Signing | Collected AAB is unsigned; debug-signed SDK byproducts/test APK are not upload keys. Owner supplies approved protected upload key and Play App Signing. |

## Data safety and privacy guidance

These are **proposed answers for a future reporting-enabled release**, not a submitted form or a claim that current unconfigured artifacts transmit reports. Recheck actual deployed behavior against [Google's definitions](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en), including processing by service providers. Solely on-device conversations are outside off-device collection; voluntarily sending a report is collection.

| Console question | Proposed answer / basis |
| --- | --- |
| Collect/share any listed user data types? | **Yes**: optional report content and associated service diagnostics. Do not select “no data collected” on the basis of offline inference. |
| Required or optional collection? | **Optional for every reporting-related type**: all users can decline reporting and keep using chat. Reply/reason/version/receipt fields are necessary to submit a report, not mandatory to use the app; comments can also be omitted. No mandatory collection during normal chat. |
| Processed ephemerally? | **No** for stored reports or retained provider logs. First-receipt report expiry targets 30 days, with hourly cleanup and service-availability delays. |
| Encrypted in transit? | **Yes**, HTTPS for report transmission; this is not end-to-end encryption against the operator/provider. |
| Shared with third parties? | Proposed **No under the service-provider exception**, only after owner confirms Supabase/subprocessor processing fits that exception. Provider transfer still counts as collection and must appear in the privacy policy. Any independent reuse outside the exception changes this answer. |
| Request deletion? | **Yes**: email rhyshorner@gmail.com with the report receipt, instructions at the proposed policy URL once public. Live-store deletion is subject to availability; provider records/copies are separately governed. |
| Accounts / ads / independent security review? | No account creation, no ads and no independent security-review badge claimed. Account-deletion requirements are not triggered by an accountless app; report deletion remains available. |

| Data type | Proposed classification and purpose |
| --- | --- |
| Messages → Other in-app messages | Selected assistant reply submitted as a report snapshot. **Collected, optional, not ephemeral**; app functionality and fraud prevention/security/compliance for safety review. Ordinary questions and unreported replies stay local. |
| App activity → Other user-generated content | Optional free-form report comments/feedback. **Collected, optional, not ephemeral**; same purposes. This separates feedback from the reported chat-message snapshot rather than classifying all conversations as uploaded. |
| App activity → Other actions | Submitted report reason/action. **Collected, optional, not ephemeral**; same purposes. No routine interaction tracking. |
| App info and performance → Diagnostics | Proposed **collected, optional, not ephemeral** for app/model versions and retained request status/latency/error diagnostics. Purposes app functionality/security; if logs are used to analyse app performance or diagnose/fix bugs, select Google's **Analytics** purpose too. That Console definition is broader than an installed analytics SDK; do not hide diagnostic use behind “no analytics SDK.” Owner must confirm actual logging/use. No automatic client crash-log upload. |
| Location → Approximate location; Device or other IDs | **Owner verification required** for provider IP handling. Supabase documents IP and IP-derived city/country/coordinate fields. Declare optional approximate location if those estimates are processed; assess IDs from actual IP use, and coordinate precision against Google's location definitions. Absence of Android location permissions does not settle these answers. Do not invent GPS collection or claim IP processing is absent. |

The random per-report receipt and request IDs relate to events, not an individual account/device; do not classify them as persistent device/user IDs solely because they are IDs. The computed isValid flag is also transmitted and discarded. Free-form reports can contain personal information supplied by the user or echoed from their question; no dedicated name/email/account fields are requested. Reassess additional categories if actual intended collection changes. Emailing the contact outside the app is separate correspondence, not an automatic in-app email-address upload.

Before final Console answers, owner must confirm retained provider log fields/uses, service-provider terms, and any manual exports, log drains or support/backup copies and their retention/deletion handling. The code creates no such export jobs. Supabase's published Free API/database log window is **one day**, not a guarantee for every internal/security/legal record. Free does **not** include customer automatic backups; do not infer absence of internal recovery copies or promise all copies disappear after 30 days. Sydney is the database region, while Edge/network/support processing can occur elsewhere.

[PRIVACY.md](../../PRIVACY.md), the bundled policy and [standalone HTML](privacy.html) now use the approved identity/contact and proposed URLs. Regenerate with `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/New-PrivacyHtml.ps1`. Owner must approve and host the page at the proposed URL before changing reporting.json. [Google requires an active, worldwide, non-login, non-editable policy webpage](https://support.google.com/googleplay/android-developer/answer/10144311?hl=en), accessible in-app too, not a PDF. The app's full policy view remains readable offline. Hosting/accessibility has not been verified by this task.

Official Supabase sources checked 16 December 2026: [log fields](https://supabase.com/docs/guides/observability/log-field-reference), [Free project-log retention](https://supabase.com/docs/guides/observability/logs), [backup plan entitlements](https://supabase.com/pricing), [backup practices](https://supabase.com/docs/guides/platform/backups), [regional Edge execution](https://supabase.com/docs/guides/functions/regional-invocation), [processing/transfers](https://supabase.com/legal/privacy-resources/data-residency-and-transfers-faq), [processor terms](https://supabase.com/legal/customer-resources/data-processing-addendum) and [Free pauses](https://supabase.com/docs/guides/platform/free-project-pausing). These establish published practices, not an audit of this project's unseen settings or an application security certification.

## Content rating and audience

Proposed target audience **18+ only**; not Families/Designed for Families, no child-directed marketing. [Audience selection and content rating are separate declarations](https://support.google.com/googleplay/android-developer/answer/9867159?hl=en). Complete IARC for actual generative behaviour: text AI responses can contain fantasy peril/dark humour (including a dragon “roasting” a council in evaluation); do not answer all violence/language questions “none” solely because the prompts/guards intend harmless output. There is no public social feed, user-to-user chat, purchases, ads, location sharing or accounts. The private developer report is not a public UGC platform. Review the precise current questionnaire wording, target markets and any AI content questions; no rating is assigned here. If prohibited output survives acceptance tests, block release and fix it rather than adjusting the rating to excuse it.

## Owner submission sequence

1. Approve the revised privacy policy/provider handling and publish it at the proposed URL; only then separately authorise app endpoint/contact/retention/policy configuration as in REPORTING.md. Supabase hosted reporting is already accepted. Do not submit an AAB with unavailable Report.
2. Approve working name/IP, original assets, model/dependency attribution and listing text. Current personality requests original general fantasy and avoids named fictional properties; model output cannot be guaranteed to follow every instruction. No trademark search or legal clearance is claimed. Initial response quality is owner-accepted subject to safety; further personality optimisation is not a release requirement.
3. Complete the concise device checklist in the release handover, including offline first-use/model extraction, streaming/stop, backgrounding, live reporting, low memory/storage and16KB runtime. Capture actual Android screenshots and review content/safety quality.
4. Rebuild with `Package-Android.ps1 -BundleOnly -RequireConfiguredReporting`; verify integrity. Owner signs the AAB with an approved upload key outside Git using the installed JDK's `jarsigner`, verifies the signature, and configures Play App Signing. Never use `.cache/android/debug.keystore` as production identity. Keep signing passwords/certificates out of shell history, source and this chat.
5. In Play Console create/select the app, verify permanent ID, upload only the signed AAB to internal testing, inspect delivery/size/page warnings and install all asset splits. No credentials, restricted app access or account are needed to use chat; give reviewers explicit Report steps and disclose the model preparation delay.
6. Fill approved title/descriptions/contact/privacy URL/assets/release notes, ads=No, Data safety and target-audience/IARC declarations based on actual deployment. Resolve App content “Needs attention.” Meet applicable [new personal-account testing prerequisites](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en), currently12 continuous opted-in testers/14 days where applicable, then apply for production access.
7. Review pre-launch/device reports and require explicit owner publication approval. Latest usability/positioning changes are local only; no service deployment, artifact publication or store submission occurred. Earlier source pushes were separately owner-authorised.
