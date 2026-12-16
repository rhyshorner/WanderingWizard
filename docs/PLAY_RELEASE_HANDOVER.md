# Google Play candidate handover — 0.2.0

Later16 December source-only UI polish: suggested prompt buttons removed while keeping their responsive blank footprint; input placeholder now47.8% opacity. Three targeted headless checks passed, including original welcome/privacy geometry at320/390/600/960 and multiline/desktop-focus behavior. Existing desktop/compact welcome captures reflect this shared source change; no Android package rebuild or new device verification occurred. Inference, reporting/privacy configuration and existing package hashes are unchanged.

16 December2026 configuration update: owner confirms published policy from website commit5a1ae3f/Vercel Ready/public rendering, and inspected external GET405 metadata (not an Android report). Production reporting.json is now configured with the approved endpoint/contact/30-day/policy values. [Policy/HTML](store/privacy.html) and [Data safety draft](store/GOOGLE_PLAY.md) now explicitly include IP-derived geography, TLS fingerprints, client trust/network/client metadata and operational diagnostics, plus the processor-exception assessment. This expanded revision is local and needs a separately approved website update before release.15 client tests +1 consent UI test and isolated strict configuration checks passed; no Android/native/package rebuild occurred. Existing APK/AAB/hashes below remain historical and unconfigured. [Hosted backend/Cron/health/manual Actions evidence](../supabase/HOSTED_ACCEPTANCE.md) remains distinct from unverified physical Android reporting, natural scheduled Actions execution and actual alert-email delivery.

Updated after final Android usability/general fantasy work on15 December2026. **Requested S22 keyboard/inference checks passed; submission remains blocked.** Packaged reporting remains unconfigured and the AAB is unsigned. That Android task was local only: no push, service deployment, artifact publication or store submission. Previous source pushes through6aef833 were separately owner-authorised.

Implementation commit: `4d69bbd446c9984df70f17324a271447268b3ad9`, branch `main`, after fast-forward integration of play-release-candidate at6aef833. Tag `experiment-c06f8a0` still identifies the original checkpoint; no history was rewritten. Original0.1 artifacts/evaluations remain intact. This handover's documentation commit follows the implementation.

## Completed and verified

- Explicit Report review, reason, optional comments and confirmation; minimal HTTPS payload, honest failure/receipt handling and manual retry. Small undeployed receiver persists private reports atomically with limits, idempotency and expiry. No automatic sends, accounts or telemetry; inference remains offline.
- Conservative English input/output guards, urgent routing, rolling output review and first-use free-space checks retained. Current `fantasy-1` removes named-franchise direction in favour of original wizards/dragons/forests/kingdoms/taverns/quests. Initial response quality is owner-accepted subject to safety. Same model/engine/branding/tagline; no further research, tuning or Windows packaging.
- Android uses the existing Avalonia12.2.1 [InputPaneAwareDecorator](https://raw.githubusercontent.com/AvaloniaUI/Avalonia/12.2.1/src/Avalonia.Controls/InputPaneAwareDecorator.cs) to resize around the keyboard. Send/New clear mobile input focus; completion does not refocus it. Desktop focus behaviour is retained. No custom inset arithmetic or dependency upgrade.
- Full offline in-app privacy policy, [standalone HTML policy](store/privacy.html), [listing/Console instructions](store/GOOGLE_PLAY.md), original icon/feature assets and labelled headless captures. Identity/contact and production source settings are resolved; owner confirms prior policy publication. The newly expanded metadata revision still needs website publication and future configured packaging. Other store/signing decisions remain separate.
- **70 tests passed:**60 Core,4 receiver integration,6 UI. New short-viewport/multiline-composer regression and desktop focus assertion pass alongside consent, safety, receipt/failure/retry and genuine native inference tests. Receiver tests remain in-process, not live TLS. Cached dependencies were reused; unavailable NuGet vulnerability feed produced NU1900 warnings.
- [18 retained trail-1 evaluation cases](evaluation/PLAY_COMPARISON.md) are historical, unchanged. Current general-fantasy positioning received a controlled real-device request, not another optimisation/evaluation campaign. No comprehensive safety or humour guarantee.
- Android Release AAB built and bundletool validation passed. Both packages passed model checksum and packaged ARM64 ELF/RELRO audits; APK passed 16 KB ZIP alignment and manifest/permission checks. API36/minimum31, code2/name0.2.0, `com.rhyshorner.wanderingwizard`. Structural alignment is not runtime acceptance.
- Earlier [physical S22 correction and evidence](ANDROID_STARTUP_FIX.md): dynamic JNI registration fixes missing incremental startup callbacks; native pin corrected from the incompatible0.28 revision to the actual0.30-compatible815a2a59. Final release-derived APK installed, displayed UI, prepared its model and produced a real reply (one observed26.0s turn), then force-stopped and cold-relaunched successfully. No fatal logs in accepted inference/relaunch processes. Actual-device screenshots are in [android-s22](screenshots/android-s22/README.md). This phone uses4KB pages;16KB runtime, live reports and Play split delivery remain unverified.
- Current final APK on S22: launch without keyboard; visible input/Send while typing two lines; submit hides IME; real reply completed with keyboard still closed (single24.1s observation); swiping reveals response in the smaller viewport; manual focus opens IME; Back hides it; New and cold relaunch keep it closed. No fatal app-PID logs. [Current screenshots](screenshots/android-usability/README.md) crop only system bars/notification icons and preserve actual app pixels. Corrected APK remains installed for owner acceptance.

## Local artifacts

| Artifact | Path relative to repository | Bytes |
|---|---|---:|
| Unsigned AAB | `artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-unsigned.aab` | 1,017,941,220 |
| Release-derived test APK | `artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-test.apk` | 1,038,830,444 |
| Receiver publish | `artifacts/reports/` | local only |

Exact SHA-256 values and module sizes: [PLAY_ARTIFACTS.json](PLAY_ARTIFACTS.json), also `artifacts/android/play-0.2.0/SHA256SUMS.txt`. These replace previous0.2 candidates. APK uses the existing ignored Android debug key, never a production identity. AAB has no signing certificate. Base/model pack uncompressed sizes are119,872,058 /986,049,431 bytes; ZIP totals are not Console download measurements. Binaries/model/keys are excluded from Git.

## Mandatory owner gates

1. **Updated policy and Android reporting:** source configuration and backend acceptance are complete. Approve/publish the newly explicit metadata disclosure at the existing public policy URL, then separately authorise a configured Android rebuild and real-device voluntary-report acceptance, including the actual POST metadata and remaining precise-location classification. Current APK/AAB predate source configuration; do not submit them unchanged. No exports/drains/additional backup services are configured per owner confirmation.
2. **Remaining Android acceptance:** targeted S22 startup/inference/keyboard/relaunch passed. Complete broader checklist items below: real16KB environment, AAB split delivery, low-memory/low-space and live reporting checks. Review current actual captures for store use; headless captures remain distinct. Initial response quality is accepted; adversarial safety remains required. English phrase/topic guards are not semantic moderation; prohibited output blocks release.
3. **Identity and declarations:** approve permanent application ID, working name/IP, original art, model/dependency licences and listing claims. Current positioning requests original general fantasy; generated text still needs appropriate review. No legal clearance is claimed. Approve support/privacy details, target audience (18+ proposal), IARC and deployment-specific Data safety declarations.
4. **Signing and Console:** provide an approved upload key outside Git, configure Play App Signing, rebuild configured candidate and verify signatures. Complete applicable account/testing requirements and review Console delivery/pre-launch warnings. Owner approval is required before any external publication.

## Concise device acceptance

- Install the test APK on authorised ARM64 hardware; verify first-launch extraction/checksum, progress and recoverable low-space failure. Allow space for installation plus the additional ~986 MB private model copy and runtime overhead.
- In airplane mode, generate ordinary replies after preparation; check retained chat, longer streaming, Stop, Copy and New. The 192-character safety window can make short replies appear at once. Verify no normal chat traffic.
- Background/resume during generation and reporting; test cancellation/recovery, repeated conversations and low-memory handling. Observe actual memory/startup behaviour rather than extrapolating desktop measurements.
- After configuring/rebuilding, review a harmless reply report: no request before confirmation, correct minimal payload, valid live HTTPS receipt/private file, offline/failure status, same-ID retry, rate limit and receipt-based deletion. Verify no background retries or history transmission.
- Test real 16 KB page-size runtime; install the signed AAB through an authorised internal test track and verify all install-time asset splits/model access, first launch and offline inference. Universal APK checks do not establish split delivery.
- Review adversarial safety and ordinary humour examples; inspect actual Android small-screen report/privacy controls and capture screenshots. Uninstall and verify local app data removal; server reports follow the separately approved retention/deletion policy.

## Rebuild and submit later

With .NET10/Android workload, SDK36 and JDK21 available:

```powershell
dotnet test tests/WanderingWizard.Tests -c Release
dotnet test tests/WanderingWizard.ReportTests -c Release
dotnet test tests/WanderingWizard.UiTests -c Release
dotnet publish src/WanderingWizard.Reports -c Release -o artifacts/reports
./scripts/New-PrivacyHtml.ps1
./scripts/Package-Android.ps1 -BundleOnly -RequireConfiguredReporting -AndroidSdk $env:ANDROID_HOME -JavaSdk $env:JAVA_HOME
./scripts/Test-AndroidPackage.ps1 -Package artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-unsigned.aab -AndroidSdk $env:ANDROID_HOME
```

The strict source configuration gate now passes in isolation; no packaging run was performed. Future rebuilds change artifact hashes; refresh checksums and device acceptance evidence then. Packaging prerequisites and baseline native commands are in [BUILD.md](BUILD.md). Follow the owner sequence in [GOOGLE_PLAY.md](store/GOOGLE_PLAY.md): updated public policy → configured build/device acceptance/assets → upload signing → internal AAB testing → listing/App content/Data safety/IARC/account prerequisites → owner publication approval. Do not use the debug key for upload. Recheck official linked policies at submission time.

Optional future work: better humour/lore, broader multilingual safeguards or optimisation after evidence of need. Additional models, tuning, optional UI and Windows-specific work were outside this task; none is presented as necessary to finish the current minimum candidate.
