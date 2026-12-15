# WanderingWizard — Minimum Viable Google Play Release

## Objective

Prepare the existing WanderingWizard engineering preview for its first Google Play release using the minimum necessary implementation effort.

The objective is a functional, safe, compliant novelty AI application, not a comprehensive or sophisticated AI product.

Preserve commit `c06f8a0` as the original autonomous engineering experiment checkpoint.

## Scope and efficiency

- Prioritise productive implementation over planning, narration and reporting.
- Minimise token consumption, unnecessary tool calls and redundant work.
- Reuse existing components, documentation, tests, scripts and verification evidence.
- Inspect only relevant files.
- Make reasonable implementation decisions independently.
- Avoid architectural overhauls, speculative features, repeated audits and excessive documentation.
- Perform targeted verification proportionate to risk.
- Continue independent work when encountering owner-dependent blockers.

## 1. Preserve the existing application

Retain:

- .NET 10 and Avalonia architecture.
- Existing native inference integration.
- Qwen2.5-1.5B-Instruct Q4_K_M.
- Existing original visual identity.
- Streaming chat, cancellation, copying and new conversation functionality.
- Offline inference.
- Existing Android asset-pack delivery approach, subject to current Play limits.

Do not add optional features or undertake additional Windows development beyond maintaining compatibility with shared changes.

## 2. Minimum personality improvement

Make one bounded attempt to improve the wizard personality using the existing model.

Prioritise entertaining, concise and coherent fantasy analogies.

Reuse the existing evaluation dataset and compare representative results against the baseline.

Do not download additional models, conduct extensive prompt optimisation or undertake fine-tuning.

Perfect lore accuracy and exceptional humour are no longer release requirements. However, responses must be sufficiently coherent, entertaining and reliable to justify the advertised functionality.

Do not misrepresent model capabilities.

## 3. Google Play policy compliance

Verify current official Google Play requirements relevant to this application.

Implement the minimum necessary changes for:

- Generative AI content safety.
- In-app reporting of offensive or inappropriate generated content.
- Privacy policy and disclosures.
- Android target API requirements.
- Native library alignment and 16 KB page-size compatibility.
- Application bundle and asset-pack delivery requirements.
- Applicable content rating and target audience declarations.

Do not claim compliance without supporting evidence.

## 4. In-app reporting

Implement a simple Report action on generated assistant responses.

Provide a small reporting dialog with a reason, optional comments and explicit submission confirmation.

Reports must reach a developer-controlled destination without requiring the user to leave the application.

Permit internet access solely for explicit reporting. Preserve fully offline inference and normal application operation.

Do not introduce analytics, accounts, tracking, advertising or automatic conversation transmission.

Minimise transmitted data. Provide clear disclosure of the selected response and other information being submitted.

Use HTTPS and appropriate minimal abuse prevention.

Prepare the smallest practical reporting endpoint integration. Do not deploy external infrastructure, incur costs or invent production endpoint credentials.

Handle unavailable connectivity and failed submissions honestly. Never display a successful submission unless confirmed.

Identify any owner configuration or deployment required.

## 5. Content safeguards

Review the existing input and output safeguards against Google Play's generative AI policies.

Address material gaps with proportionate safeguards suitable for a small offline model.

Include targeted regression tests for prohibited content, unsafe requests and reporting.

Do not claim comprehensive safety guarantees.

If the model cannot satisfy minimum safety requirements, explicitly identify this as a release blocker rather than concealing the limitation.

## 6. Intellectual property

Review existing branding, prompts, generated examples and proposed store assets.

Avoid official Tolkien artwork, logos, copyrighted dialogue, misleading affiliation claims and unapproved franchise branding.

Preserve the original fantasy-wizard identity.

Flag remaining intellectual property decisions requiring owner approval. Do not claim legal clearance.

## 7. Privacy

Finalise the privacy policy draft to reflect actual application behaviour, including voluntary reporting.

Include appropriate in-app privacy information.

Prepare a standalone HTML privacy policy suitable for hosting on the owner's website.

Prepare accurate Google Play Data safety declaration guidance.

Identify developer contact, retention and deletion decisions requiring owner confirmation.

## 8. Android release packaging

Prepare the Android application for production distribution.

Verify:

- Application identifier and versioning.
- ARM64 compatibility.
- Current target SDK requirements.
- Native library packaging and alignment.
- Model asset delivery.
- Current Google Play compressed download and asset-pack limits.
- First-launch model extraction.
- Graceful handling of insufficient memory or storage.
- Offline operation.
- Release bundle integrity.

Reuse existing packaging scripts.

Prepare an unsigned production-candidate AAB and documented signing instructions.

Do not create or commit production signing credentials without owner authorisation.

## 9. Store listing

Prepare the minimum required Google Play listing assets:

- Application title.
- Short description.
- Full description.
- Application icon.
- Feature graphic.
- Representative screenshots.
- Release notes.
- Content rating questionnaire guidance.
- Data safety declaration guidance.
- Privacy policy and support contact placeholders.
- Applicable AI-generated asset declarations.

Use existing branding and actual application screenshots wherever possible.

Clearly distinguish headless captures from real-device screenshots.

Position the application as an entertainment-oriented offline AI wizard.

Do not market it towards children or make unsupported claims about intelligence, safety, accuracy or performance.

## 10. Verification

Run existing relevant tests and targeted tests for new functionality.

Verify the Android release build and AAB structure.

If an Android device is connected and authorised, perform targeted runtime acceptance.

Otherwise, provide a concise manual acceptance checklist covering:

- Installation.
- First launch.
- Offline inference.
- Streaming and cancellation.
- Backgrounding and resuming.
- Content reporting.
- Memory and storage handling.
- Uninstallation.

Do not fabricate device testing results.

## 11. Completion

Commit completed implementation locally.

Produce a concise release-readiness handover containing:

- Completed changes.
- Actual verification results.
- Android artifact paths.
- Remaining mandatory release blockers.
- Exact owner actions required.
- Google Play Console submission instructions.

Distinguish mandatory release blockers from optional future improvements.

Do not push, deploy external services, publish artifacts or submit the application to Google Play without explicit owner authorisation.

The intended outcome is the shortest responsible path from the existing engineering preview to a Google Play release candidate.