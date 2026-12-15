# Privacy policy — The Wandering Wizard 0.2.0

Prepared 15 December 2026. Describes the supplied implementation, pending operator approval. **Do not publish this template until the contact, reporting host, retention and hosting practices below are confirmed.**

Developer/operator: Rhys Horner. Privacy/deletion contact: **OWNER_APPROVED_PRIVACY_CONTACT**. Policy URL: **OWNER_APPROVED_HTTPS_PRIVACY_URL**. Reporting host: **OWNER_APPROVED_HTTPS_REPORTING_HOST**. These are placeholders, not functioning addresses.

## Offline conversations

Questions and replies are processed locally. Ordinary chat and inference work without internet. There are no accounts, advertising, analytics, tracking SDKs or remote AI calls. The app does not automatically send conversations, prompts, generated replies or device identifiers to the developer.

Chat is held in memory, not intentionally saved as conversation files. New clears it. Closing clears it; Android backgrounding cancels generation and releases model/context. Visible chat can remain after backgrounding while the next question starts fresh. Your OS may retain memory pages, crash dumps or app-switcher images under its own policies. Android app backup is disabled.

The model is bundled with installation. Android copies it into private storage for local inference; no runtime model download occurs. Uninstall removes that copy. This entertainment app is intended for adults, not professional advice or crisis care.

## Voluntary reports

Report opens an in-app review screen. Nothing is submitted until you choose a reason, review the selected reply/disclosure, check confirmation and press Submit report. This is the app's only online feature. If reporting is unconfigured, the app says it is unavailable and sends nothing.

A report contains the selected assistant reply, reason, optional comments, app/model versions and a random report receipt ID. Identical manual retries reuse that ID; it is not a device/installation identifier. The server adds receipt time. Your question, other messages, device identifier, clipboard, files, account or location are not added. A reply/comments may themselves contain information you supplied: review them before sending and avoid sensitive information.

Reports travel over HTTPS to the approved developer-controlled destination. The receiving host sees your connection IP. The supplied receiver uses IP temporarily in memory for abuse limits, does not store it in report files and does not log bodies/raw IPs. The operator must confirm any additional hosting/proxy/access-log/backup practices before release.

Reports are used to review inappropriate content and improve safeguards. They are not published, sold, used for advertising or sent to remote AI providers. Hosting processors must be assessed for the operator's disclosure obligations. A failed/timed-out submission may have reached the server without its acknowledgement reaching you; the app says receipt is unknown and never invents success. Reports are not queued on disk or automatically retried. Closing reporting discards its draft from app state.

## Retention and deletion

The supplied receiver defaults to 30 days, with hourly expiry cleanup and a bounded private storage quota. The operator must approve retention, set the same period in receiver/app disclosures and align backups/access logs. This proposed default is not approval of a production deployment.

Request report deletion through **OWNER_APPROVED_PRIVACY_CONTACT** using its receipt ID. No account is required. The app creates no local chat-history file requiring a developer deletion request. No reporting service is deployed/configured in the supplied candidate.

## Clipboard and developer tools

Copy reply writes to the OS clipboard. Clipboard history/synchronisation and access by other apps are controlled by your OS. Copy does not submit a report.

Developer acquisition scripts contact dependency/model hosts. Evaluation tools explicitly save original test prompts/outputs. They are development tools, not runtime conversation transmission. The installed app has no automatic update or telemetry service.

## Before public release

Replace contact/host/policy placeholders, verify live HTTPS delivery/deletion, approve retention/provider practices and complete Google Play Data safety declarations for voluntary reporting. Do not declare that reporting collects no data. Update this policy before future behaviour changes.
