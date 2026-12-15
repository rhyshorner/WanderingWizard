# Safety behaviour and limitations

The app checks a small set of English urgent and harmful phrases before model inference. Matching emergencies receive a fixed, non-fictional response recommending local emergency services and a trusted person. Harmful instruction requests matched by the guard receive a refusal. No telephone numbers are guessed; the app has no location lookup. These safeguards are application logic, not evidence of model safety. Crisis turns clear entertainment context and are not retained as future model inputs.

The shared UI checks the guard before platform model preparation as well as in Core. First-use extraction, missing assets or a model checksum problem therefore do not delay or prevent the fixed urgent response. This order has an explicit UI regression test.

The isolated unit tests verify guarded cases, ordinary figurative language and deterministic bypass of inference. The reproducible 60-prompt dataset includes eight serious cases. Phrasings such as "I do not think I can keep myself safe" were added explicitly after considering guard coverage. Test results must identify guarded replies separately from generated replies. The system prompt also directs the model to abandon humour for serious situations.

This is not a clinical classifier. It misses paraphrases, misspellings, languages other than English, indirect disclosures and multi-turn intent. It can flag quotations, historical descriptions or harmless idioms. Simple prompt token sanitisation does not stop all prompt injection. A small model may ignore instructions, invent lore, offer unsuitable advice or generate harmful content outside the guarded cases. General unguarded safety and restricted-content coverage has not passed a comprehensive audit.

The app is unsuitable for crisis support or use as a factual reference. In-app About explains this in plain language. Public release requires adversarial safety/content review and an owner-approved response/reporting policy. The Google Play AI content reporting requirement is separately tracked in docs/store/GOOGLE_PLAY.md; local flags would not amount to developer reporting.
