# Permanent visual asset index

Reviewed and organised on 17 December 2026. Use the canonical tracked resources below for public documentation, listing preparation and future portfolio work. Established application/artwork paths remain unchanged; multiple uses reference one image rather than committing duplicate copies.

## Project branding

| Permanent location | Dimensions / purpose | Provenance |
| --- | --- | --- |
| [assets/readme-banner.svg](../assets/readme-banner.svg) | 1200×320 viewBox; README hero | Original green/gold title, emblem and tagline. |
| [assets/wizard-mark.svg](../assets/wizard-mark.svg) | 512×512 viewBox; scalable identity | Original path-and-staff artwork. |
| [assets/store/icon-512.png](../assets/store/icon-512.png) | 512×512 RGBA PNG; app/listing icon | Canonical copy; identical Android drawable, 512px app icon and ignored upload copy are already accounted for. |
| [assets/store/feature-1024x500-play.png](../assets/store/feature-1024x500-play.png) | 1024×500 opaque RGB PNG; Play/portfolio promotion | Existing tracked export of [feature artwork](../assets/store/feature-1024x500.png), also 1024×500. |
| [App resource directory](../src/WanderingWizard.App/Assets) | `wizard-44.png`, `wizard-50.png`, `wizard-128.png`, `wizard-150.png`, `wizard-256.png`, `wizard-310.png`, `wizard-512.png`; square sizes match names | Original generated platform variants, preserved in place. `wizard.ico` contains 44×44, 128×128 and 256×256 frames. |
| [Android drawable](../src/WanderingWizard.Android/Resources/drawable/wizard.png) | 512×512 PNG; existing app dependency | Established duplicate required by application resource organisation; not relocated. |

Original artwork tooling: `scripts/New-BrandAssets.ps1`. Existing Play-format export/upload preparation: `scripts/Prepare-PlayAssets.ps1`. Preservation required no generator, packaging or application reference changes.

## README presentation

The README keeps its original banner, [compiled desktop welcome](screenshots/play/desktop-welcome.png), [Android browser-tabs conversation](screenshots/android-owner/browser-tabs.jpg) and current Mermaid system diagram. No extra gallery was added.

The desktop image is a 960×820 render of compiled controls on headless Windows, not a native Windows session screenshot. The Android image is a 1080×2340 existing device capture from the owner-local collection. Its exact package hash/device model/install track remain unrecorded. See [desktop provenance](screenshots/play/README.md) and [Android provenance](screenshots/android-owner/README.md).

## Application screenshots

| Permanent location | Images / dimensions | Presentation status |
| --- | --- | --- |
| [Current shared controls](screenshots/play/README.md) | [desktop-welcome.png](screenshots/play/desktop-welcome.png), [desktop-chat.png](screenshots/play/desktop-chat.png): 960×820; [compact-welcome.png](screenshots/play/compact-welcome.png), [compact-report.png](screenshots/play/compact-report.png): 390×844 | Compiled headless Windows renders; desktop chat contains actual model output. Compact images are not physical Android captures; report preview uses fake transport. |
| [Later Android conversation](screenshots/android-owner/README.md) | [browser-tabs.jpg](screenshots/android-owner/browser-tabs.jpg): 1080×2340 | Existing owner-local Android capture showing final placeholder styling; README selection. |
| [Preserved Android collection](store/assets/google-play/README.md) | Welcome, preparation, meetings, keyboard, programming and About: each 1080×2340 JPEG | Six distinct unchanged captures promoted from ignored storage. Source mapping, version evidence, metadata review and unconfirmed listing usage are documented with the collection. |

No native Windows session capture was found in the prior complete discovery. Existing images meet the present README requirements; no new screenshot request is needed.

## Google Play listing collection

Start with [docs/store/assets/google-play/README.md](store/assets/google-play/README.md). It links the existing canonical icon and feature graphic, the established README phone image and six newly preserved candidates under `docs/store/assets/google-play/phone-screenshots/`:

| Capture | Purpose | Source filename suffix after `Screenshot_20261216_` |
| --- | --- | --- |
| [welcome.jpg](store/assets/google-play/phone-screenshots/welcome.jpg) | Welcome, empty suggestion area and privacy notice | `215512.jpg` |
| [preparing.jpg](store/assets/google-play/phone-screenshots/preparing.jpg) | Preparation/in-progress state; engineering use | `215549.jpg` |
| [browser-tabs.jpg](screenshots/android-owner/browser-tabs.jpg) | Completed fantasy analogy; existing canonical copy | `215618.jpg` |
| [meetings.jpg](store/assets/google-play/phone-screenshots/meetings.jpg) | Completed second analogy | `215702.jpg` |
| [keyboard.jpg](store/assets/google-play/phone-screenshots/keyboard.jpg) | Composer above Android keyboard | `215715.jpg` |
| [programming.jpg](store/assets/google-play/phone-screenshots/programming.jpg) | Developer-oriented fantasy analogy | `215813.jpg` |
| [about.jpg](store/assets/google-play/phone-screenshots/about.jpg) | Visible app 0.2.0 / fantasy-1 and model/native versions | `215826.jpg` |

Original sources remain in ignored `artifacts/store/google-play/phone-screenshots/`. Filename dates and matching UI do not establish Google Play installation or the exact submitted asset set. **Listing usage is unconfirmed for all candidates.** No new capture, runtime acceptance or publication is implied. These are original JPEGs with intact aspect ratios and screenshot contents, not altered or re-encoded Play exports. Use the [preparation guide](store/GOOGLE_PLAY_ASSETS.md) before a separately authorised listing update.

## Portfolio website recommendations

For future `rhyshorner.com` integration, reuse the canonical feature graphic or SVG banner as a header, the scalable emblem for identity, desktop chat for shared UI/local inference, and Android browser-tabs or programming for a real conversation. Companion welcome/About/keyboard images support the UX and platform story. Link rather than duplicate the preserved files within this repository.

Use the [README architecture](../README.md#system-architecture) for the complete current offline/reporting system. The [architecture notes](architecture/ARCHITECTURE.md) retain baseline component and lifecycle Mermaid diagrams; the [original case study](portfolio/AUTONOMOUS_ENGINEERING_CASE_STUDY.md) contains a historical experiment workflow diagram. These sources render as scalable diagrams and need no redundant raster exports. The historical case study is not a current hosted-reporting architecture description.

The ignored `.cache/portfolio-privacy-preview/mobile.png` and `mobile-emulated.png` are 390×844 local policy-page previews. They are not promoted: maintained policy HTML and source already preserve the useful content, and a local preview does not prove website deployment. No portfolio website files were modified.

## Historical engineering evidence

| Permanent location | Dimensions / contents | Context |
| --- | --- | --- |
| [Original headless captures](screenshots/README.md) | [desktop-welcome.png](screenshots/desktop-welcome.png), [desktop-chat.png](screenshots/desktop-chat.png): 960×820; [compact-welcome.png](screenshots/compact-welcome.png): 390×844 | Original experimental personality/UI. Retain as history, not current marketing. |
| [Android startup acceptance](screenshots/android-s22/README.md) | [welcome.png](screenshots/android-s22/welcome.png), [local-inference.png](screenshots/android-s22/local-inference.png), [relaunch.png](screenshots/android-s22/relaunch.png): 1080×2340 | Recorded physical S22 evidence from 15 December, earlier APK. |
| [Android keyboard/usability acceptance](screenshots/android-usability/README.md) | [welcome.png](screenshots/android-usability/welcome.png), [response.png](screenshots/android-usability/response.png), [multiline-keyboard.png](screenshots/android-usability/multiline-keyboard.png), [response-scrolled.png](screenshots/android-usability/response-scrolled.png): 1080×2115 | Physical S22, older UI; system-bar crops documented at capture time. |

These tracked captures already preserve meaningful evolution: original lore direction, native startup/inference recovery, keyboard handling and final UI refinement. Additional `.cache/android/` diagnostic snapshots, headless backups and `.cache/privacy/` consent iterations remain ignored because they add redundant/intermediate states or test-only reporting context. Existing source, [native investigation](ANDROID_STARTUP_FIX.md) and historical screenshots preserve that engineering story. The inflation/volume-overlay JPEG (`Screenshot_20261216_213335.jpg`) also remains ignored and untouched.

## Preservation and repository hygiene

- Six newly tracked JPEGs total **2,509,995 bytes** (about 2.39 MiB). The largest, `about.jpg`, is **522,959 bytes** (about 511 KiB); none exceeds 1 MiB. This is uncompressed file-size growth, not an estimate of Git pack growth.
- All six are byte-identical to their retained ignored originals, and none duplicates an existing tracked image hash. Do not copy the canonical icon, feature graphic or browser-tabs image into another tracked directory merely to group their uses. Existing platform resource variants remain in place.
- Pixel and metadata review found no private text, receipts, credentials, GPS or owner/artist/serial/comment tags in the promoted captures. Generic system icons/time/battery and per-image identifiers remain unchanged; no identifier values are recorded here. Screenshots show ordinary test text, not production report contents.
- `artifacts/`, `.cache/`, model weights and build output remain ignored. No packages, binaries, private configuration, credentials, generated audit sheets or third-party resources are promoted. No Git LFS or external asset hosting was introduced.

The prior complete discovery at `400c811` measured 479 visual-format files: 403 excluded dependency/template/build-cache resources and 76 project-related files representing 59 distinct hashes before the showcase copy. Its detailed diagnostic inventory is retained in Git history; ignored contact sheets and machine-readable metadata remain local under `.cache/visual-discovery/`. This index now prioritises permanent public resources and reuse rather than linking public documentation to disposable files.
