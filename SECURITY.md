# Security

0.2.0 permits only explicitly confirmed HTTPS reports in addition to offline inference. See docs/REPORTING.md for the minimal receiver, limits, storage/expiry and deployment duties; PRIVACY.md for data disclosures. Current reporting is unconfigured. No app secret, credentials or production keys are embedded. The existing safeguards remain limited English phrase/topic checks; live host and adversarial/device acceptance are release gates.

This is an offline entertainment application, not a security, crisis or professional advice service. See docs/SAFETY.md for limitations. No remote inference or tools execute model output. Replies are displayed as plain text, not HTML or executable Markdown. Input is capped at 600 characters, model context at 2048 tokens, output at 160 tokens, and visible history at twenty turns.

Models are executable-adjacent untrusted binary inputs: use only the checksum-pinned manifests. Acquisition uses HTTPS at immutable revisions; both acquisition and every model load verify size and SHA-256. Keep native dependencies updated and re-run evaluations after upgrades. A checksum proves agreement with a pinned artifact, not the absence of vulnerabilities or offensive model behaviour. On Windows a verified read handle remains open through the model lifetime. Android uses app-private storage and disabled backup; a rooted/compromised device is outside the trust model.

No secrets belong in this repository. Production keys and signing certificates require owner approval and secure external storage. Ignored Android debug keys are testing credentials only. Windows builds are unsigned development artifacts. Publishing is never automatic.

For a suspected vulnerability, contact the repository owner privately using the security advisory facility after a repository is published. Do not include personal conversations or signing secrets in public issues. No private reporting address or public advisory URL has been invented; owner must configure a contact before public release.
