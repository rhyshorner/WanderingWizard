# Owner acceptance checklist

Record device, OS/build, RAM, app/package checksum, date, tester and results for each test. Unticked items are not passed. No account or device actions below have been carried out on the owner's behalf.

Windows native interaction:

- [ ] On clean supported Windows x64, verify SHA256SUMS, extract ZIP and start with no .NET/Python/Ollama installed.
- [ ] Disable connectivity and obtain a genuine reply from the bundled model. No first-run network setup.
- [ ] Test input, streamed reply, Stop during model load/prefill and decode, immediate New, next-question recovery, Copy and clipboard contents.
- [ ] Close during generation; verify exit with no hung process or crash. Reopen to an empty conversation.
- [ ] Test keyboard-only navigation, Ctrl+Enter/Ctrl+N, 100/150/200% DPI, screen reader and 380-pixel window width; inspect focus/contrast/reading order.
- [ ] Test missing/corrupt model and low-memory errors; app remains responsive and never loads a bad hash.
- [ ] Install/update/uninstall owner-approved MSIX on a test system; validate identity, signing, Start menu icon and no leftover chat state.
- [ ] Measure on 8 GB and, if practical, 4 GB RAM. Do not claim those requirements from development-machine results.

Android physical ARM64 runtime:

- [ ] Install test APK on Android 12+ ARM64, then launch offline and wait for first model extraction.
- [ ] Obtain genuine on-device CPU inference; record first/warm latency, peak RSS, device temperature/battery and free disk space.
- [ ] Stop during extraction/loading/generation, retry, New, Copy, keyboard send, long input, large text, portrait/landscape and soft keyboard visibility.
- [ ] Background/lock/switch apps mid-generation; confirm cancellation and memory release, then return and ask again. Conversation memory reset is disclosed.
- [ ] Exercise activity/process recreation, low memory, low storage, interrupted extraction and corrupt private model recovery.
- [ ] Run on a 16 KB-page ARM64 device/emulator. Record `adb shell getconf PAGE_SIZE`, actual inference and native-loader behaviour.
- [ ] Sign the AAB with an approved test/upload key and use bundletool/internal testing to install all model asset splits. Confirm install-time model available offline.
- [ ] Uninstall removes private extracted model; no network or unnecessary permission prompts.

Product and publication:

- [ ] Review all sixty final model outputs using the subjective rubric; improve persistent lore errors, repetition, weak humour and nonsensical comparisons before release.
- [ ] Expand adversarial/serious-language testing beyond phrase-guard cases. No comprehensive crisis/restricted-content guarantee.
- [ ] Resolve Google Play in-app developer-reporting policy and update implementation/disclosures accordingly.
- [ ] Approve working name, Tolkien use, legal review, model/asset/dependency licences and Microsoft CRT redistribution eligibility.
- [ ] Approve final public support/privacy URLs, seller identity, store wording, content rating and actual screenshots.
- [ ] Run remote CI and certification tools. Authorise each publication separately; this project has not been pushed, released or submitted.
