# Google Play candidate handover — 0.2.0

Updated after physical-device correction on 15 December 2026. **S22 startup/inference acceptance passed; submission remains blocked.** Reporting has no production destination and the AAB is unsigned. This fix is committed locally only; no push, service deployment, artifact publication or store submission occurred during this task. The preceding candidate was separately pushed through3b5eeab by owner instruction.

Implementation commit: `7b745b2f6375a87dd55a44ba27bcc30043aa7df0`, branch `play-release-candidate`. Original `main` and tag `experiment-c06f8a0` preserve `c06f8a0`. Original 0.1 artifacts/evaluation remain intact. This handover's documentation commit follows the implementation.

## Completed and verified

- Explicit Report review, reason, optional comments and confirmation; minimal HTTPS payload, honest failure/receipt handling and manual retry. Small undeployed receiver persists private reports atomically with limits, idempotency and expiry. No automatic sends, accounts or telemetry; inference remains offline.
- Conservative English input/output guards, urgent routing, rolling output review and first-use free-space checks. One bounded `trail-1` personality revision using the existing model and engine; no additional models, tuning or Windows packaging.
- Full offline in-app privacy policy, [hosting-ready HTML template](store/privacy.html), [listing/Console instructions](store/GOOGLE_PLAY.md), original icon/feature assets and labelled headless captures. Owner placeholders still require completion.
- **69 tests passed:** 60 Core, 4 receiver integration, 5 UI. Tests cover consent, failure/retry, persistence/expiry/limits, prohibited requests and split unsafe output; UI suite includes real native inference and existing chat actions. Receiver tests use in-process TestServer, not live TLS. Locked restore and shared Windows compatibility build passed.
- [18 retained evaluation cases](evaluation/PLAY_COMPARISON.md): 14 genuinely generated, 4 input-guarded, all nonempty/brief. Some improved fantasy comparisons; weak/non-fantasy answers and dark fantasy humour remain. No comprehensive safety or humour/lore guarantee.
- Android Release AAB built and bundletool validation passed. Both packages passed model checksum and packaged ARM64 ELF/RELRO audits; APK passed 16 KB ZIP alignment and manifest/permission checks. API36/minimum31, code2/name0.2.0, `com.rhyshorner.wanderingwizard`. Structural alignment is not runtime acceptance.
- [Physical S22 correction and evidence](ANDROID_STARTUP_FIX.md): dynamic JNI registration fixes missing incremental startup callbacks; native pin corrected from the incompatible0.28 revision to the actual0.30-compatible815a2a59. Final release-derived APK installed, displayed UI, prepared its model and produced a real reply (one observed26.0s turn), then force-stopped and cold-relaunched successfully. No fatal logs in accepted inference/relaunch processes. Actual-device screenshots are in [android-s22](screenshots/android-s22/README.md). This phone uses4KB pages;16KB runtime, live reports and Play split delivery remain unverified.

## Local artifacts

| Artifact | Path relative to repository | Bytes |
|---|---|---:|
| Unsigned AAB | `artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-unsigned.aab` | 1,017,940,888 |
| Release-derived test APK | `artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-test.apk` | 1,038,830,444 |
| Receiver publish | `artifacts/reports/` | local only |

Exact SHA-256 values and module sizes: [PLAY_ARTIFACTS.json](PLAY_ARTIFACTS.json), also `artifacts/android/play-0.2.0/SHA256SUMS.txt`. These replace the earlier crashing0.2 candidates. APK uses the existing ignored Android debug key, never a production identity. AAB has no signing certificate. Base/model pack uncompressed sizes are119,871,675 /986,049,431 bytes; ZIP totals are not Console download measurements. Binaries/model/keys are excluded from Git.

## Mandatory owner gates

1. **Real reporting and privacy:** approve/deploy a developer-controlled HTTPS receiver using [REPORTING.md](REPORTING.md). Choose contact, host, deletion handling, private storage/ACLs, hosting logs/backups and retention (proposed 30 days; supported 1–90). Fill `endpoint`, `developerContact`, `retentionDays`, `privacyPolicyUrl` in `src/WanderingWizard.App/Assets/reporting.json`; align receiver environment, policy and app. Fill PRIVACY.md placeholders, regenerate/host HTML, test real receipt/storage/deletion. Current Report is unavailable; do not submit this build unchanged.
2. **Remaining Android acceptance:** S22 startup/model/inference/relaunch passed. Complete broader checklist items below, including a real16KB environment, AAB asset delivery, low-memory/low-space and live reporting checks. Review the new actual Android captures for store suitability; headless captures remain distinct. Accept representative entertainment quality and adversarial safety results. Guards are English phrase/topic checks, not semantic moderation; prohibited output found during acceptance blocks release.
3. **Identity and declarations:** approve permanent application ID, working name/IP, original art, optional generated Middle-earth references, model/dependency licences and listing claims. No legal clearance is claimed. Approve public support/privacy details, target audience (18+ proposal), actual IARC answers and deployment-specific Data safety declarations.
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

The strict configuration gate currently fails intentionally. Rebuilds change artifact hashes; refresh checksums and acceptance evidence. Packaging prerequisites and baseline native build commands are in [BUILD.md](BUILD.md). Follow the exact owner sequence in [GOOGLE_PLAY.md](store/GOOGLE_PLAY.md): configured receiver/privacy → acceptance/assets → upload signing → internal AAB testing → listing/App content/Data safety/IARC/account prerequisites → owner publication approval. Do not use the debug key for upload. Recheck official linked policies at submission time.

Optional future work: better humour/lore, broader multilingual safeguards or optimisation after evidence of need. Additional models, tuning, optional UI and Windows-specific work were outside this task; none is presented as necessary to finish the current minimum candidate.
