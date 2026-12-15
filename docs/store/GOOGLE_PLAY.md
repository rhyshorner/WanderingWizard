# Android testing and Google Play preparation

Local testing artifacts only. Official requirements checked 15 December 2026; recheck in Play Console before submission. Android runtime testing has not occurred because no device/emulator was available. No production keys or public submissions were created.

Current configuration: ARM64-v8a only, minimum Android 12/API 31, target API 36, CPU inference, no Internet/storage/camera/microphone permissions, backups disabled. AndroidX adds a signature-scoped private receiver permission for its own components; it is not a network or user-data permission. Debug tooling initially inserted Internet permission; final testing configuration disables that debug mode and package audits verify its removal. The APK is signed with a standard ignored **test** key, not a production identity.

Install the standalone testing APK through the device's supported local-install flow or `adb install artifacts/android/WanderingWizard-0.1.0-arm64-debug.apk`. Owner must authorise the device connection/installation. Uninstall through Settings or `adb uninstall com.rhyshorner.wanderingwizard`. The APK contains its model; it performs no runtime download. On first question the model is copied into private app storage and SHA-256 checked. Budget roughly an additional 986 MB for extraction plus the installed app/OS overhead; minimum free space/RAM has not been validated.

The release AAB contains the model in an **install-time wizard_model asset pack**, leaving code/native assets in base. [.NET asset-pack support](https://devblogs.microsoft.com/dotnet/android-asset-packs-in-dotnet-android/) implements the MSBuild metadata; [Android's install-time delivery guidance](https://developer.android.com/guide/playcore/asset-delivery/integrate-java) permits AssetManager access without an app-side download client. Device/Play-delivery verification still needs a signed testing bundle and owner device. Do not install only a split base APK and expect the model to exist.

Current [Play size limits](https://support.google.com/googleplay/android-developer/answer/9859372?hl=en): 500 MB compressed base, 1.5 GB per asset pack and 4 GB cumulative install-time download. These are Play-calculated download limits, not uncompressed source-file limits. This app uses one ~986 MB model asset pack and a much smaller base. Final Play compressed sizes must be checked with bundletool/Console; no acceptance claim is made from raw ZIP size alone. [Target policy](https://support.google.com/googleplay/android-developer/answer/11926878?hl=en) currently requires API 36 for new apps/updates.

Native checks: all packaged ARM64 `.so` files are inspected, including .NET, Skia/HarfBuzz and llama/ggml; LOAD segments have >=16 KB alignment and RELRO rounding does not overlap following writable data. APK `zipalign -c -P 16 4` is checked separately. [Official 16 KB guidance](https://developer.android.com/guide/practices/page-sizes) also requires actual 16 KB runtime testing; static checks alone are insufficient. The upstream .NET assembly-store RELRO may end before a page boundary with its next writable segment safely beyond the rounded boundary; the audit checks actual overlap rather than rejecting every non-page-ending RELRO.

**Blocking policy issue:** [Google's AI-generated-content policy](https://support.google.com/googleplay/android-developer/answer/13985936?hl=en) applies to conversational chatbots and requires in-app reports/flags reaching developers without leaving the app. The implemented app has no developer-reporting transport. A local-only flag is not asserted as sufficient. Before Play submission, the owner must approve a compliant design and corresponding privacy/permission changes, or resolve applicability directly with Google. Do not claim Play readiness with the current strict no-transmission design.

Draft title: **The Wandering Wizard**. Short description: **Small Middle-earth analogies for everyday life, generated on your device.**

Full description draft:

> Everyday life is a long journey. The Wandering Wizard generates short original fantasy comparisons for your meetings, misplaced socks and overflowing inbox. It runs a bundled language model on your device's CPU. Follow a streamed reply, stop it, copy it or start again. No account, analytics or remote AI. After installation the model works offline. Replies can repeat themselves, invent lore or miss your meaning. This is unofficial entertainment, not professional advice, crisis support or a factual reference. Not affiliated with or endorsed by Tolkien rights holders.

Hold the draft until quality/safety/IP and reporting issues are resolved. Revisit privacy claims if reporting changes the implemented behaviour.

Owner submission checklist:

- Verify app identity/name before registration: Android application ID is permanent after publication; current ID is provisional owner namespace.
- Configure Play developer identity/device verification, public support contact, privacy-policy URL and target countries. No credentials/account assumptions are made.
- Approve production signing/key custody and Play App Signing. Use a new protected upload key, never the generated debug key. The collected `.aab` is unsigned; a debug-signed SDK byproduct is not a release key.
- Resolve AI-content reporting and moderation; test restricted-content coverage. Complete data-safety declarations based on actual compiled app and any new reporting service, not just model locality. No ads/accounts/data collection currently implemented; OS clipboard use should remain disclosed.
- Complete IARC/content-rating and target-audience questions for actual unrestricted generative behaviour. No rating or child suitability is claimed.
- Validate the signed AAB with bundletool and install all asset splits on ARM64 hardware. Exercise offline first-run extraction, background cancellation/resume, rotation, keyboard, memory pressure, 16 KB page devices and uninstall.
- Use original 512×512 icon. Prepare/review 1024×500 feature graphic and actual device screenshots, including portrait/landscape and large text; existing compact headless capture is not a device image.
- Meet applicable account testing prerequisites. [New personal accounts currently require at least 12 opted-in closed testers continuously for 14 days](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en), then a production-access application; eligibility depends on account history.
- Check current target API, native/page size, delivery size, privacy, AI policies and Console pre-launch reports again. Submit/publish only after explicit owner approval.
