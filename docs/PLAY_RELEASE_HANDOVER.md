# Google Play candidate handover — 0.2.0

Final candidate built16 December2026 from **`9e40a4ceec3d2743d2fbdd0a7222b7e5449dce2f`** on main, including production reporting configuration2b3b40f, amended bundled privacy disclosures and final UI polish. Suggested prompts are removed with their blank footprint retained; placeholder alpha47.8%. Shared source tests and existing models/native binaries/dependencies were reused. No Windows package or native-engine rebuild was performed.

Owner confirms the amended policy is published and rendered at https://www.rhyshorner.com/wanderingwizard/privacy/. An independent unauthenticated HTTPS read returned200 and verified amended metadata/retention/contact disclosures (including decoding protected email text). The original portfolio integration was5a1ae3f; no latest amended-website commit is inferred. This build task did not change the website or Supabase.

The strict-configured Release AAB and its test-key universal APK passed the package checks below. **Owner now confirms current Galaxy S22 upgrade/startup/model/UI/keyboard/offline-inference/relaunch and production reporting acceptance**, subject to the explicit unexecuted exceptions below. Owner subsequently generated an upload key and signed the existing AAB. This task records supplied evidence only: no device execution, artifact re-verification, credential/keystore access, rebuild, signing, upload, push or deployment was performed.

Tag `experiment-c06f8a0` still identifies the original checkpoint; history and original0.1 artifacts/evaluations remain intact. Current hashes/provenance are in [PLAY_ARTIFACTS.json](PLAY_ARTIFACTS.json); the documentation commit follows the implementation.

## Completed and verified

- Explicit Report review/consent, minimal HTTPS payload, honest failure/receipt handling and manual retry. Owner confirms a successful production receipt and Supabase persistence from this Android candidate. Stored payload contained exactly `id`, `reason`, `comments`, `response`, `appVersion`, `modelVersion`; the serializer's computed `isValid` is not stored. No actual payload values or network identifiers are recorded here. C# receiver remains an undeployed alternative; inference stays local.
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
| Owner-signed upload AAB | `artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-signed.aab` | 1,018,030,447 |

Exact sizes/SHA-256/provenance: [PLAY_ARTIFACTS.json](PLAY_ARTIFACTS.json). Existing output `SHA256SUMS.txt` covers the independently checked unsigned AAB/test APK; signed-AAB metadata below is owner-confirmed and was not rehashed in this documentation task. Module sizes measured from the unsigned AAB remain119,874,490 /986,049,431 uncompressed bytes, not Play download measurements. Binaries/model/keys remain excluded from Git. Earlier build diagnostics remain ignored under `.cache/android/final-20261216/`.

## Owner-confirmed acceptance

Recorded16 December2026 for the current Galaxy S22 candidate: upgrade installation, startup/model preparation, final UI appearance/keyboard behavior, offline inference and application relaunch passed. Production reporting returned a successful receipt; the private Supabase row and exact six payload keys above were verified. Successful Android POST invocation metadata was inspected and broadly consistent with published disclosures. This does not establish every possible metadata field/precision or a new privacy guarantee.

**Accepted without further execution:** physical network failure/retry, receipt-deletion and fresh-install checks. These are owner-accepted exceptions, not executed tests or verified outcomes. Fresh-install behavior must not be inferred from the successful upgrade. Production acceptance report removal remains an outstanding cleanup action, separate from the waived deletion test.

## Owner upload signing record

Owner manually generated an RSA2048 upload key in PKCS12 with10,000-day certificate validity using Microsoft OpenJDK21.0.8, then signed the existing unsigned AAB using SHA256withRSA and SHA-256 digest. Owner verification returned **`jar verified.`** with expected self-signed certificate, trust-chain and missing-timestamp warnings. Trusted-CA certification/timestamping and Play validation are not claimed. Secure keystore backup confirmation remains outstanding.

Signed file SHA-256 (owner supplied):

```text
253306b3d80b538061c7c7c18ca767a0e16f2d1e9814afa0b38d39c766ae5ec2
```

Reference signing procedure using the owner's existing key; replace the generic path/alias locally. These commands were **not executed** by this documentation task. Passwords are entered interactively, with no `-storepass`/`-keypass` arguments or credentials stored in the repository:

```powershell
$env:JAVA_HOME = 'C:\Program Files\Android\openjdk\jdk-21.0.8'
$keystorePath = 'C:\Secure\WanderingWizard\upload-key.p12'
$uploadAlias = 'YOUR_UPLOAD_KEY_ALIAS'
$unsignedAab = 'artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-unsigned.aab'
$signedAab = 'artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-signed.aab'
& "$env:JAVA_HOME\bin\jarsigner.exe" -keystore $keystorePath -storetype PKCS12 -sigalg SHA256withRSA -digestalg SHA-256 -signedjar $signedAab $unsignedAab $uploadAlias
& "$env:JAVA_HOME\bin\jarsigner.exe" -verify -verbose -certs $signedAab
```

## Mandatory owner gates

1. Confirm secure backup of the owner's upload keystore; no key/credentials are requested or inspected here.
2. Google Play bundle validation and actual install-time split delivery remain outstanding. Local unsigned bundletool checks and universal-APK acceptance are separate evidence.
3. Actual16KB runtime compatibility remains unverified despite structural checks; a Galaxy S22 pass does not establish it.
4. Complete final Play Console declarations, applicable testing requirements and submission approval, including any remaining metadata precision/classification decisions. No full-release/legal/safety guarantee is claimed.
5. Remove the production acceptance test report using the owner's recorded receipt/private administration; do not publish its contents or identifiers. Cleanup has not been performed here.
6. Write the development journal **after Google Play submission**. No submission has occurred or is authorised by this task.

## Prior device checklist — status clarified above

The list below is the original verification reference, not a record that every step was executed. Owner-confirmed results and accepted unexecuted exceptions above control the current status; no additional airplane-mode, low-memory, cancellation, fresh-install or other detailed observation is invented.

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

Packaging, owner-scoped S22 acceptance and owner upload signing are complete. Rebuild only when inputs change, then refresh hashes/signing/acceptance as appropriate; no rebuild or re-sign is needed merely to update these records. Prerequisites are in [BUILD.md](BUILD.md). Next steps are the outstanding owner gates above and [Play preparation](store/GOOGLE_PLAY.md). Never upload the test-key APK/AAB as the production identity.

Optional future work: better humour/lore, broader multilingual safeguards or optimisation after evidence of need. Additional models, tuning, optional UI and Windows-specific work were outside this task; none is presented as necessary to finish the current minimum candidate.
