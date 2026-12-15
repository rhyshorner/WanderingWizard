# Google Play candidate 0.2.0

Prepared locally from c06f8a0, checked15 December2026. No submission, deployment, production key or release publication. **The supplied AAB is unsigned and reporting is unconfigured.** See [release handover](../PLAY_RELEASE_HANDOVER.md) and [reporting setup](../REPORTING.md).

## Minimum listing draft

Title: **The Wandering Wizard** (working name; owner approval).

Short description: **A playful offline AI wizard for everyday predicaments and fantasy comparisons.**

Full description:

> Bring an overflowing calendar, a stubborn printer or a mountain of laundry to The Wandering Wizard. Wander through enchanted forests, ancient kingdoms and chaotic taverns, with wizards, dragons and magical quests as playful comparisons for everyday life. This original fantasy-themed novelty AI uses a small language model on your device's CPU.
>
> Read replies as they appear, stop a thought, copy an answer or start fresh. Ordinary chat works offline after installation. No account, ads, analytics or remote AI calls. The model is included in the installation; first use needs extra space to prepare it locally.
>
> Use Report on a reply to review and voluntarily send that selected reply, a reason, optional comments and app/model versions to the developer over HTTPS. Your question and other chat messages are not included. Nothing is automatically sent.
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
| AI safety/reporting | [Chatbots must prevent restricted content and provide in-app developer reporting](https://support.google.com/googleplay/android-developer/answer/13985936?hl=en); input/output guards, confirmation/client/receiver implemented and tested; live endpoint and device delivery not accepted |
| Restricted content | [Official examples](https://support.google.com/googleplay/android-developer/answer/14094294?hl=en) include child exploitation, harmful conduct, deception, bullying and malicious code; targeted guards/tests are proportionate English phrase checks, not comprehensive semantic moderation; owner adversarial acceptance required |
| 16KB native compatibility | [Official guidance](https://developer.android.com/guide/practices/page-sizes); packaged ARM64 LOAD/RELRO inspected, same engine as baseline; actual16KB runtime is still unverified |
| Delivery/size | [Limits](https://support.google.com/googleplay/android-developer/answer/9859372?hl=en): base500MB compressed, each pack1.5GB, cumulative install-time4GB. One install-time wizard_model pack; current base uncompressed119,872,058 bytes, model pack986,049,431 bytes, comfortably below those ceilings even before compression. ZIP-compressed sizes are estimates, not Play-calculated download sizes. Verify final Console sizes. |
| Permissions | INTERNET only for explicitly confirmed reports plus AndroidX private receiver signature permission. No storage/camera/mic/location/ad-ID permission. Backups and cleartext traffic disabled. Inference has no network call. |
| Version/identity | `com.rhyshorner.wanderingwizard`, code2/name0.2.0. Owner must approve permanent ID before first publication; increment code for any subsequently uploaded build. |
| Signing | Collected AAB is unsigned; debug-signed SDK byproducts/test APK are not upload keys. Owner supplies approved protected upload key and Play App Signing. |

## Data safety and privacy guidance

Use actual deployed behaviour and [Google's Data safety definitions](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en), not a copied “offline = no data” answer. Optional reports transmit selected generated text/comments, reason, versions and random report ID; server receipt time is stored. Treat report contents under the relevant **App activity / Other user-generated content** category; assess whether report action/reason needs Other actions. Optional collection, purposes app functionality/safety/abuse prevention, HTTPS in transit. No account/device/ad identifier or location field is collected by this implementation. No ads or analytics.

The receiving host necessarily sees IP, used transiently by the supplied abuse limiter. Provider/proxy logs and backups may change required identifier/location/security declarations; owner must inspect them and actual processor relationships. Do not assert universal “no sharing” without assessing whether each host qualifies as a service provider. Free-form report data may itself include personal information. No reports are public. Retention proposed30 days/hourly expiry; owner must approve and align server/app/policy, provider logs and backups. Deletion contact and receipt-based process are required.

`PRIVACY.md`, bundled in-app policy and `docs/store/privacy.html` describe the implementation with explicit owner placeholders. Run `scripts/New-PrivacyHtml.ps1` after filling approved details. Host a public HTTPS non-login HTML page, not a PDF; configure its URL/contact/destination/retention in the app. [Review guidance requires a public policy and in-app access](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en). The app has a full offline policy view; no browser/network is needed to read it.

## Content rating and audience

Proposed target audience **18+ only**; not Families/Designed for Families, no child-directed marketing. [Audience selection and content rating are separate declarations](https://support.google.com/googleplay/android-developer/answer/9867159?hl=en). Complete IARC for actual generative behaviour: text AI responses can contain fantasy peril/dark humour (including a dragon “roasting” a council in evaluation); do not answer all violence/language questions “none” solely because the prompts/guards intend harmless output. There is no public social feed, user-to-user chat, purchases, ads, location sharing or accounts. The private developer report is not a public UGC platform. Review the precise current questionnaire wording, target markets and any AI content questions; no rating is assigned here. If prohibited output survives acceptance tests, block release and fix it rather than adjusting the rating to excuse it.

## Owner submission sequence

1. Deploy/approve the report receiver and configure endpoint/privacy contact/retention/public policy as in REPORTING.md. Do not submit an AAB with unavailable Report.
2. Approve working name/IP, original assets, model/dependency attribution and listing text. Current personality requests original general fantasy and avoids named fictional properties; model output cannot be guaranteed to follow every instruction. No trademark search or legal clearance is claimed. Initial response quality is owner-accepted subject to safety; further personality optimisation is not a release requirement.
3. Complete the concise device checklist in the release handover, including offline first-use/model extraction, streaming/stop, backgrounding, live reporting, low memory/storage and16KB runtime. Capture actual Android screenshots and review content/safety quality.
4. Rebuild with `Package-Android.ps1 -BundleOnly -RequireConfiguredReporting`; verify integrity. Owner signs the AAB with an approved upload key outside Git using the installed JDK's `jarsigner`, verifies the signature, and configures Play App Signing. Never use `.cache/android/debug.keystore` as production identity. Keep signing passwords/certificates out of shell history, source and this chat.
5. In Play Console create/select the app, verify permanent ID, upload only the signed AAB to internal testing, inspect delivery/size/page warnings and install all asset splits. No credentials, restricted app access or account are needed to use chat; give reviewers explicit Report steps and disclose the model preparation delay.
6. Fill approved title/descriptions/contact/privacy URL/assets/release notes, ads=No, Data safety and target-audience/IARC declarations based on actual deployment. Resolve App content “Needs attention.” Meet applicable [new personal-account testing prerequisites](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en), currently12 continuous opted-in testers/14 days where applicable, then apply for production access.
7. Review pre-launch/device reports and require explicit owner publication approval. Latest usability/positioning changes are local only; no service deployment, artifact publication or store submission occurred. Earlier source pushes were separately owner-authorised.
