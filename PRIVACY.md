# Privacy policy — The Wandering Wizard

Last updated: 16 December 2026. Developer and reporting operator: Rhys Horner. Privacy and report-deletion contact: rhyshorner@gmail.com

Policy address: https://www.rhyshorner.com/wanderingwizard/privacy/

## On-device conversations

AI inference takes place entirely on your device using the model included with the installation. Ordinary chat needs no internet connection or account. The app has no advertising, usage-analytics or tracking SDK, remote AI calls, or automatic conversation uploads. Operational diagnostics associated with optional reporting are described below. You can use chat without ever submitting a report; some builds leave reporting unavailable.

Questions and replies are held in application memory rather than saved as chat-history files. New conversation clears them. Closing the app clears its conversation state; Android backgrounding cancels generation and releases model context, although visible text may remain until the app is closed or a new conversation begins. Your operating system may retain memory pages, crash records or app-switcher images under its own policies. Android app backup is disabled. First use prepares the installed model in private storage, without downloading it; uninstall removes that app-private copy.

Copy reply writes text to your operating system clipboard. Clipboard history, synchronisation and access by other apps are controlled by your operating system. Copy does not submit a report. The app has no automatic update or telemetry service. Developer acquisition/evaluation tools are separate from the installed app.

## Optional content reports

Report opens a review screen. Nothing is transmitted by the reporting feature unless you select a reason, review the information, check the consent box and press Submit report. Declining has no effect on offline chat. If reporting is unavailable, the app says so and does not attempt a submission. Reading the bundled privacy policy works offline.

The report request contains the selected assistant reply (up to 2,400 UTF-16 text units), selected reason, optional comments (up to 500), app version, model version and a random per-report ID that becomes your deletion receipt. A technical validation flag, isValid, is also transmitted by the client serializer and discarded by the receiver. Manual retries of the same report reuse its ID; it is not an account, installation or persistent device identifier. The server adds the time it first receives the report.

Your question and other chat messages are not attached separately. No name, email address, account, advertising ID, persistent device ID, files, contacts or GPS location is added to the report payload. However, the selected reply may repeat information from your question, and you control the comments. Review both and avoid personal or sensitive information. Network connection information is processed separately as explained below.

Reports are sent over HTTPS to https://ioaeedofjucocjetdkmb.supabase.co/functions/v1/submit-report for private review by Rhys Horner, using Supabase as the hosting/processing provider. Reports help review inappropriate content and improve safeguards. The developer does not publish or sell reports, use them for advertising or behavioural analytics, train the model on them, or send them to a remote AI service. Reports are not publicly readable; database permissions and row-level security restrict access. HTTPS protects transmission but is not end-to-end encryption against the developer or hosting provider, who process the report.

A failed or timed-out submission may already have reached storage without its receipt reaching you. The app reports an unknown receipt rather than claiming success. It creates no background upload queue or automatic retry. Closing the report screen discards its draft from app state.

## Supabase infrastructure and diagnostic records

The reporting database uses Supabase Free in Sydney, Australia. This is the database region, not a promise that all processing stays in Australia: Edge Functions, network delivery, operations and authorised provider support/subprocessors may process information elsewhere.

Supabase infrastructure request logs have been confirmed to record public IP addresses; IP-derived country, state, city, postcode and time zone; network organisation; user agent; technical TLS client fingerprints called JA3/JA4; client trust scores; request identifiers; and execution diagnostics. Diagnostics can also include request time, path, HTTP status and latency. TLS fingerprints describe characteristics of the client connection/software, not biometric fingerprints; together with other network signals they can help distinguish clients and assess traffic. Infrastructure logs are used only for troubleshooting, security and service reliability, not advertising. They can exist for rejected or unsuccessful requests even when no report is stored.

The application adds no analytics or device-tracking SDK and no GPS location to the report payload. The reporting function does not deliberately log report bodies, raw IPs or credentials, and does not store these infrastructure identifiers in the report table. Its abuse limiter stores shared minute counters rather than IP fingerprints. These application controls do not prevent the provider's separate connection metadata and diagnostic records described above.

Supabase currently documents one day of Free-plan API/database log retention. That published project-log window is not a guarantee that every infrastructure, security, support or legally required record is erased within one day. Those records follow applicable provider practices and terms, separately from the report-expiry rule. Provider details: https://supabase.com/privacy

The operator confirms there are no external Log Drains, additional backup services or report exports configured. The Free plan does not include Supabase's customer automatic-backup feature. This does not establish that no provider-internal recovery copies exist. Deleting a live report does not necessarily erase all provider logs or recovery copies immediately; they are governed by their applicable retention and deletion practices, not the live report's 30-day timer.

## Report retention, deletion and availability

The live report store targets automatic expiry 30 days after first receipt. Cleanup runs hourly and when a valid submission is processed while the service is available. Identical retries do not restart retention. Deletion may therefore occur at a later cleanup rather than at the exact 30-day instant.

Supabase Free projects can pause after low activity. Pauses, outages or service limits can make reporting unavailable. Cleanup and requested deletion cannot run while the database is unavailable, so reports may remain beyond 30 days until the service resumes and cleanup or deletion completes. The backend health monitor may help detect problems and mitigate inactivity but cannot guarantee availability or a deletion deadline. Offline inference remains independent of reporting availability.

Email rhyshorner@gmail.com with the report receipt ID to request deletion from the live report store or ask about privacy. No account is required. Keep the receipt: without it, we may not be able to identify a particular report. We use it to locate and delete the report when the service is available; an already expired or absent receipt has nothing further to delete from that store. This process does not promise immediate removal from provider operational records or recovery copies. A later explicit submission can create a report again.

If you email the developer, your email address and message are also received through the developer's Gmail service to handle your request. Correspondence is retained only as needed to handle the request and applicable record-keeping duties, separately from automatic report expiry. The app does not automatically include your email address or send email. Opening a hosted policy in an external browser is likewise a separate website visit subject to that website's and browser's processing.

## Changes and contact

This policy will be updated if the app's data practices change. Contact Rhys Horner at rhyshorner@gmail.com with questions or deletion requests. The Wandering Wizard is fantasy entertainment for adults, not professional advice or crisis care.
