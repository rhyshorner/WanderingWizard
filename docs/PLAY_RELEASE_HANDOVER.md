# Google Play candidate handover — 0.2.0

Final candidate built16 December2026 from **`9e40a4ceec3d2743d2fbdd0a7222b7e5449dce2f`** on main, including production reporting configuration2b3b40f, amended bundled privacy disclosures and final UI polish. Suggested prompts are removed with their blank footprint retained; placeholder alpha47.8%. Shared source tests and existing models/native binaries/dependencies were reused. No Windows package or native-engine rebuild was performed.

Owner confirms the amended policy is published and rendered at https://www.rhyshorner.com/wanderingwizard/privacy/. An independent unauthenticated HTTPS read returned200 and verified amended metadata/retention/contact disclosures (including decoding protected email text). The original portfolio integration was5a1ae3f; no latest amended-website commit is inferred. This build task did not change the website or Supabase.

The strict-configured Release AAB and its test-key universal APK passed the package checks below. **This new APK has not been installed, launched or accepted on a physical device.** Earlier S22 evidence belongs to a previous APK and is explicitly historical; it is not carried forward as acceptance of this build. No production key, AAB production signing, push, service deployment, artifact publication or Play upload occurred.

Tag `experiment-c06f8a0` still identifies the original checkpoint; history and original0.1 artifacts/evaluations remain intact. Current hashes/provenance are in [PLAY_ARTIFACTS.json](PLAY_ARTIFACTS.json); the documentation commit follows the implementation.

## Completed and verified

- Explicit Report review/consent, minimal HTTPS payload, honest failure/receipt handling and manual retry. Configured Supabase is the deployed receiver; the C# receiver remains an undeployed alternative. No automatic conversation uploads/accounts; inference remains offline. No live report was sent from this Android candidate.
- Conservative English input/output guards, urgent routing, rolling output review and first-use free-space checks retained. Current `fantasy-1` removes named-franchise direction in favour of original wizards/dragons/forests/kingdoms/taverns/quests. Initial response quality is owner-accepted subject to safety. Same model/engine/branding/tagline; no further research, tuning or Windows packaging.
- Android uses the existing Avalonia12.2.1 [InputPaneAwareDecorator](https://raw.githubusercontent.com/AvaloniaUI/Avalonia/12.2.1/src/Avalonia.Controls/InputPaneAwareDecorator.cs) to resize around the keyboard. Send/New clear mobile input focus; completion does not refocus it. Desktop focus behaviour is retained. No custom inset arithmetic or dependency upgrade.
- Full amended offline privacy policy and production reporting.json were verified byte-for-byte inside the decompressed app assembly from **both actual packages**. Both assembly stores match current Release output; removed prompt strings are absent. Existing desktop/compact source captures remain labelled headless, not Android screenshots.
- Proportionate source evidence reused:2b3b40f passed15 targeted client/config/payload/acknowledgement/failure/cancellation tests and1 consent/retry/receipt UI test;9e40a4c passed3 targeted UI tests covering welcome/privacy geometry at four widths, placeholder alpha, multiline layout and desktop focus. The historical full70-test result at4d69bbd is not represented as a new full-suite run. Packaging used locked restore and cached dependencies; no fresh dependency audit or full suite was repeated.
- [18 retained trail-1 evaluation cases](evaluation/PLAY_COMPARISON.md) are historical, unchanged. Current general-fantasy positioning received a controlled real-device request, not another optimisation/evaluation campaign. No comprehensive safety or humour guarantee.
- `Package-Android.ps1 -BundleOnly -RequireConfiguredReporting` passed. SDK-provided bundletool1.17.0 validated the AAB and generated the universal test-key APK using existing SDK aapt2. Both packages passed model SHA-256 and16 ARM64-library ELF LOAD/RELRO checks; APK passed16KB ZIP alignment and apksigner verification with Android Debug identity. AAB signature blocks are absent. API36/minimum31, code2/name0.2.0, application ID, no-backup/no-cleartext/permissions and install-time wizard_model delivery were verified. Independent final artifact hashes passed. Structural checks do not establish16KB runtime acceptance.
- Earlier [physical S22 correction and evidence](ANDROID_STARTUP_FIX.md): dynamic JNI registration fixes missing incremental startup callbacks; native pin corrected from the incompatible0.28 revision to the actual0.30-compatible815a2a59. Final release-derived APK installed, displayed UI, prepared its model and produced a real reply (one observed26.0s turn), then force-stopped and cold-relaunched successfully. No fatal logs in accepted inference/relaunch processes. Actual-device screenshots are in [android-s22](screenshots/android-s22/README.md). This phone uses4KB pages;16KB runtime, live reports and Play split delivery remain unverified.
- **Historical S22 APK only:** SHA-256 `b44e388fad533805e74e4331513b786e363b9830f86e91d3ae420286d84529b3`, implementation4d69bbd, had launch/multiline/IME/inference/scroll/refocus/Back/New/relaunch observations on4KB hardware, with no fatal logs. [Earlier actual screenshots](screenshots/android-usability/README.md) retain that evidence. This task did not install the newly built APK or re-observe those outcomes.

## Local artifacts

| Artifact | Path relative to repository | Bytes |
|---|---|---:|
| Unsigned AAB | `artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-unsigned.aab` | 1,017,943,225 |
| Release-derived test APK | `artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-test.apk` | 1,038,830,444 |

Exact SHA-256 values/module sizes: [PLAY_ARTIFACTS.json](PLAY_ARTIFACTS.json), also `artifacts/android/play-0.2.0/SHA256SUMS.txt` (the two listed files only). These replace previous0.2 candidates at the same paths. APK uses the existing ignored test key, never a production identity. Base/model pack uncompressed sizes are119,874,490 /986,049,431 bytes; ZIP totals are not Console download measurements. Binaries/model/keys remain excluded from Git. Diagnostic logs/resource audit are ignored under `.cache/android/final-20261216/`.

## Mandatory owner gates

1. **Current APK/device reporting:** policy publication, source configuration and packaging are complete. On authorised hardware, verify this APK's launch, preparation/inference, final welcome/placeholder and keyboard behavior, cold relaunch, explicit voluntary report/real receipt/private row, offline/failure/retry/deletion. Inspect the actual Android POST metadata to settle remaining precise-location scope; prior GET405 logs are not Android reporting acceptance. No exports/drains/additional backup services are configured per owner confirmation.
2. **Broader Android acceptance:** real16KB page-size runtime, Play install-time asset splits, low memory/storage and adversarial safety remain required. Earlier S22 checks provide historical confidence, not a pass for the new hash. English guards are not comprehensive semantic moderation; prohibited output blocks release. Initial response quality remains owner-accepted.
3. **Identity and declarations:** approve permanent application ID, working name/IP, original art, model/dependency licences and listing claims. Current positioning requests original general fantasy; generated text still needs appropriate review. No legal clearance is claimed. Approve support/privacy details, target audience (18+ proposal), IARC and deployment-specific Data safety declarations.
4. **Signing and Console:** owner supplies/protects an approved upload key outside Git, signs the verified unsigned AAB and configures Play App Signing. Complete account/testing requirements and review Console delivery/pre-launch warnings. No production key was created or used. Any subsequent source/package change requires refreshed hashes/acceptance; owner approval is required before upload/publication.

## Concise device acceptance

- Install the test APK on authorised ARM64 hardware; verify first-launch extraction/checksum, progress and recoverable low-space failure. Allow space for installation plus the additional ~986 MB private model copy and runtime overhead.
- In airplane mode, generate ordinary replies after preparation; check retained chat, longer streaming, Stop, Copy and New. The 192-character safety window can make short replies appear at once. Verify no normal chat traffic.
- Background/resume during generation and reporting; test cancellation/recovery, repeated conversations and low-memory handling. Observe actual memory/startup behaviour rather than extrapolating desktop measurements.
- On this configured APK, review a synthetic harmless reply report: no request before confirmation, correct minimal payload, valid live HTTPS receipt/private database row, offline/failure status, same-ID retry and receipt deletion/cleanup. Verify no background retries or separate prompt/history transmission. Observe actual Android request metadata without committing client values.
- Test real 16 KB page-size runtime; install the signed AAB through an authorised internal test track and verify all install-time asset splits/model access, first launch and offline inference. Universal APK checks do not establish split delivery.
- Review adversarial safety and ordinary humour examples; inspect actual Android small-screen report/privacy controls and capture screenshots. Uninstall and verify local app data removal; server reports follow the separately approved retention/deletion policy.

## Rebuild and submit later

With .NET10/Android workload, SDK36 and JDK21 available:

```powershell
dotnet test tests/WanderingWizard.Tests -c Release
dotnet test tests/WanderingWizard.ReportTests -c Release
dotnet test tests/WanderingWizard.UiTests -c Release
./scripts/New-PrivacyHtml.ps1
./scripts/Package-Android.ps1 -BundleOnly -RequireConfiguredReporting -AndroidSdk $env:ANDROID_HOME -JavaSdk $env:JAVA_HOME
./scripts/Test-AndroidPackage.ps1 -Package artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-unsigned.aab -AndroidSdk $env:ANDROID_HOME
```

The final strict packaging run has completed. Rebuild only when inputs change, then regenerate the test APK from that AAB using bundletool1.17.0/universal mode, the existing ignored test key and explicit SDK aapt2 (the SDK jar does not contain its own aapt2). Re-run both package checks and final checksums; refresh device evidence. Prerequisites/native commands are in [BUILD.md](BUILD.md). Follow [GOOGLE_PLAY.md](store/GOOGLE_PLAY.md): current device acceptance/assets → upload signing → internal AAB split testing → listing/App content/Data safety/IARC/account prerequisites → owner publication approval. Never use the test key for upload.

Optional future work: better humour/lore, broader multilingual safeguards or optimisation after evidence of need. Additional models, tuning, optional UI and Windows-specific work were outside this task; none is presented as necessary to finish the current minimum candidate.
