# Visual asset inventory

Reviewed 17 December 2026 across the complete on-disk repository, including ignored directories. Enumeration used `rg --files --hidden --no-ignore` (excluding Git object internals), image metadata and SHA-256 grouping. Before adding the selected documentation copy and audit contact sheets, 479 visual-format files included 403 dependency resources, template artwork or build-cache images. The remaining 76 project-related files represent 59 distinct byte hashes. Seventeen duplicate copies are collapsed below; original assets remain untouched. Packaged APK/AAB/ZIP copies were not unpacked as additional artwork.

All distinct screenshot/preview candidates were reviewed on five ignored contact sheets; selected phone images and branding were additionally inspected at full resolution. Contact sheets and machine-readable dimensions/hashes remain local under `.cache/visual-discovery/`. This is an inventory of existing pixels and provenance, not fresh runtime acceptance. Matching UI or a filename date does not establish an installation track or exact package hash. No native Windows session capture was found.

## Selected README combination

Keep the existing 1200?320 SVG banner, the 960?820 compiled desktop welcome render, one 1080?2340 Android conversation and the existing Mermaid system diagram. This covers branding, shared presentation, genuine device interaction and engineering without adding a gallery. Stacked images with descriptive alt text avoid narrow multi-column screenshot tables. GitHub responsive rendering was not executed locally.

The Android selection is `Screenshot_20261216_215618.jpg`, copied unchanged to [android-owner/browser-tabs.jpg](screenshots/android-owner/browser-tabs.jpg). It shows the final dimmed placeholder and a completed browser-tabs analogy. [Copy provenance and privacy review](screenshots/android-owner/README.md). Exact source/copy SHA-256: `1618b742b8b98136e66524e228d2238f5563448f25eb7bdec111fe93fd67dd97`. Earlier claims that this directory contained no usable final-UI phone captures are superseded by this discovery; the old directory instructions describe its preparation checkpoint. No new screenshot request is needed for the present README.

## Intended uses

1. **README hero and branding:** retain `assets/readme-banner.svg`; use `assets/wizard-mark.svg` and the original icon for small identity placements. The feature graphic is an alternative portfolio header, not another README banner.
2. **Desktop showcase:** `docs/screenshots/play/desktop-welcome.png` is the strongest current layout. `desktop-chat.png` in that directory adds an actual generated reply for a longer case study. Both are compiled headless Windows renders.
3. **Android showcase:** the eight ignored owner-local JPEGs show later UI than the tracked S22 evidence. Select the completed browser-tabs reply; retain welcome, programming, keyboard and About for future pages. Installation track/device model/hash are not established by these files.
4. **Engineering/architecture:** retain the current README Mermaid system diagram and architecture lifecycle sequence. Keyboard/preparation captures can illustrate specific engineering issues. Reporting previews demonstrate controls only; fake transport cannot establish hosted success.
5. **Portfolio website case study:** shortlist the feature graphic, scalable emblem, desktop chat, selected Android conversation, companion welcome/About/keyboard captures and policy-page preview. Link the native compatibility investigation and original experiment diagram. No website changes were made.
6. **Historical evidence:** retain original experimental headless captures, earlier physical S22 screenshots and diagnostic states with dates/build context. Do not market them as the final release.

## Assets by category

Paths below are repository-relative. Category numbers refer to the six uses above. Ignored paths are recorded as text because their files are not available in a public checkout. Pixel dimensions describe raster images; SVG dimensions describe the viewBox.

| Category | Location | Dimensions | Purpose | Provenance | Public suitability |
| --- | --- | --- | --- | --- | --- |
| 1 | `assets/readme-banner.svg` | 1200?320 | Selected README hero; original green/gold title and tagline | Original project artwork/tool-generated size variants | Public branding |
| 1 | `assets/store/feature-1024x500-play.png` | 1024?500 | Original promotional illustration/title; future portfolio header | Original project artwork/tool-generated size variants | Public branding |
| 1 | `assets/store/feature-1024x500.png` | 1024?500 | Original promotional illustration/title; future portfolio header | Original project artwork/tool-generated size variants | Public branding |
| 1 | `assets/store/icon-512.png` | 512?512 | Original application icon / platform size variant | Original project artwork/tool-generated size variants | Public branding |
| 1 | `assets/wizard-mark.svg` | 512?512 | Original scalable path-and-staff emblem | Original project artwork/tool-generated size variants | Public branding |
| 1 | `src/WanderingWizard.App/Assets/wizard-128.png` | 128?128 | Original application icon / platform size variant | Original project artwork/tool-generated size variants | Public branding |
| 1 | `src/WanderingWizard.App/Assets/wizard-150.png` | 150?150 | Original application icon / platform size variant | Original project artwork/tool-generated size variants | Public branding |
| 1 | `src/WanderingWizard.App/Assets/wizard-256.png` | 256?256 | Original application icon / platform size variant | Original project artwork/tool-generated size variants | Public branding |
| 1 | `src/WanderingWizard.App/Assets/wizard-310.png` | 310?310 | Original application icon / platform size variant | Original project artwork/tool-generated size variants | Public branding |
| 1 | `src/WanderingWizard.App/Assets/wizard-44.png` | 44?44 | Original application icon / platform size variant | Original project artwork/tool-generated size variants | Public branding |
| 1 | `src/WanderingWizard.App/Assets/wizard-50.png` | 50?50 | Original application icon / platform size variant | Original project artwork/tool-generated size variants | Public branding |
| 1 | `src/WanderingWizard.App/Assets/wizard.ico` | 44?44, 128?128, 256?256 | Original application icon / platform size variant | Original project artwork/tool-generated size variants | Public branding |
| 2 | `docs/screenshots/play/compact-welcome.png` | 390?844 | Compiled shared controls at compact width | Headless Windows; compiled Avalonia controls | Public with headless/provenance caption |
| 2 | `docs/screenshots/play/desktop-chat.png` | 960?820 | Compiled desktop controls with real model output | Headless Windows; compiled Avalonia controls | Public with headless/provenance caption |
| 2 | `docs/screenshots/play/desktop-welcome.png` | 960?820 | Compiled desktop welcome controls | Headless Windows; compiled Avalonia controls | Selected current desktop layout |
| 3 | `artifacts/store/google-play/phone-screenshots/Screenshot_20261216_213335.jpg` | 1080?2340 | Inflation analogy; volume overlay; avoid hero use | Existing owner-local Android JPEG; filename date 16 Dec; track/hash unrecorded | Reviewed on contact sheet; retain provenance |
| 3 | `artifacts/store/google-play/phone-screenshots/Screenshot_20261216_215512.jpg` | 1080?2340 | Welcome with final empty suggestion area; portfolio candidate | Existing owner-local Android JPEG; filename date 16 Dec; track/hash unrecorded | Reviewed on contact sheet; retain provenance |
| 3 | `artifacts/store/google-play/phone-screenshots/Screenshot_20261216_215549.jpg` | 1080?2340 | Preparation/in-progress reply; engineering illustration | Existing owner-local Android JPEG; filename date 16 Dec; track/hash unrecorded | Reviewed on contact sheet; retain provenance |
| 3 | `artifacts/store/google-play/phone-screenshots/Screenshot_20261216_215618.jpg` | 1080?2340 | Completed browser-tabs analogy; README selection | Existing owner-local Android JPEG; filename date 16 Dec; track/hash unrecorded | Selected; full-resolution/privacy reviewed |
| 3 | `artifacts/store/google-play/phone-screenshots/Screenshot_20261216_215702.jpg` | 1080?2340 | Meeting analogy and prior turn; secondary case study | Existing owner-local Android JPEG; filename date 16 Dec; track/hash unrecorded | Reviewed on contact sheet; retain provenance |
| 3 | `artifacts/store/google-play/phone-screenshots/Screenshot_20261216_215715.jpg` | 1080?2340 | Keyboard open; platform usability illustration | Existing owner-local Android JPEG; filename date 16 Dec; track/hash unrecorded | Reviewed on contact sheet; retain provenance |
| 3 | `artifacts/store/google-play/phone-screenshots/Screenshot_20261216_215813.jpg` | 1080?2340 | Programming analogy; secondary developer case study | Existing owner-local Android JPEG; filename date 16 Dec; track/hash unrecorded | Reviewed on contact sheet; retain provenance |
| 3 | `artifacts/store/google-play/phone-screenshots/Screenshot_20261216_215826.jpg` | 1080?2340 | About, model and native versions; technical case study | Existing owner-local Android JPEG; filename date 16 Dec; track/hash unrecorded | Reviewed on contact sheet; retain provenance |
| 4 | `.cache/android/startup-fix/headless-backup/compact-report.png` | 390?844 | Report review/consent layout preview | Earlier headless controls retained during Android debugging | Engineering context; no live-report claim |
| 4 | `.cache/final-privacy/compact-report.current.png` | 390?844 | Report review/consent layout preview | Local headless consent/privacy revision preview | Engineering context; no live-report claim |
| 4 | `.cache/privacy/compact-report.current.png` | 390?844 | Report review/consent layout preview | Local headless consent/privacy revision preview | Engineering context; no live-report claim |
| 4 | `docs/screenshots/play/compact-report.png` | 390?844 | Report review/consent layout preview | Headless Windows; fake reporting transport | Engineering context; no live-report claim |
| 5 | `.cache/portfolio-privacy-preview/mobile-emulated.png` | 390?844 | Portfolio privacy-page mobile browser preview | Local browser preview of policy website | Future case study; local preview, not deployment proof |
| 5 | `.cache/portfolio-privacy-preview/mobile.png` | 390?844 | Portfolio privacy-page mobile browser preview | Local browser preview of policy website | Future case study; local preview, not deployment proof |
| 6 | `.cache/android/startup-fix/abi-fixed-response.png` | 1080?2340 | Earlier Android generated conversation | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/diagnostic-visible.png` | 1080?2340 | Earlier Android launch / welcome / recovery state | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/final-current.png` | 1080?2340 | Earlier Android launch / welcome / recovery state | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/final-s22-preparing.png` | 1080?2340 | Model preparation / generation in progress | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/headless-backup/compact-welcome.png` | 390?844 | Compiled shared controls at compact width | Earlier headless controls retained during Android debugging | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/headless-backup/desktop-chat.png` | 960?820 | Compiled desktop controls with real model output | Earlier headless controls retained during Android debugging | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/headless-backup/desktop-welcome.png` | 960?820 | Compiled desktop welcome controls | Earlier headless controls retained during Android debugging | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/s22-preparing.png` | 1080?2340 | Model preparation / generation in progress | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/s22-response.png` | 1080?2340 | Earlier Android generated conversation | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/startup-fix/s22-welcome.png` | 1080?2340 | Earlier Android launch / welcome / recovery state | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/diagnostic-complete.png` | 1080?2115 | Earlier Android generated conversation | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/diagnostic-launch.png` | 1080?2115 | Earlier Android launch / welcome / recovery state | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/diagnostic-new.png` | 1080?2115 | Earlier Android launch / welcome / recovery state | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/diagnostic-refocus.png` | 1080?2115 | Keyboard, input or scrolling investigation | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/diagnostic-scrolled.png` | 1080?2115 | Keyboard, input or scrolling investigation | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/diagnostic-submitted.png` | 1080?2115 | Model preparation / generation in progress | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/diagnostic-typing.png` | 1080?2115 | Keyboard, input or scrolling investigation | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/final-new.png` | 1080?2115 | Earlier Android launch / welcome / recovery state | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/final-refocus.png` | 1080?2115 | Keyboard, input or scrolling investigation | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `.cache/android/usability/captures/final-submitted.png` | 1080?2115 | Model preparation / generation in progress | Earlier Android diagnostic capture; not final release acceptance | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/android-s22/local-inference.png` | 1080?2340 | Earlier Android generated conversation | Recorded physical S22 evidence, 15 Dec; earlier APK | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/android-s22/relaunch.png` | 1080?2340 | Earlier Android launch / welcome / recovery state | Recorded physical S22 evidence, 15 Dec; earlier APK | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/android-s22/welcome.png` | 1080?2340 | Earlier Android launch / welcome / recovery state | Recorded physical S22 evidence, 15 Dec; earlier APK | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/android-usability/multiline-keyboard.png` | 1080?2115 | Keyboard, input or scrolling investigation | Recorded physical S22 evidence, 15 Dec; earlier APK | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/android-usability/response-scrolled.png` | 1080?2115 | Keyboard, input or scrolling investigation | Recorded physical S22 evidence, 15 Dec; earlier APK | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/android-usability/response.png` | 1080?2115 | Earlier Android generated conversation | Recorded physical S22 evidence, 15 Dec; earlier APK | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/android-usability/welcome.png` | 1080?2115 | Earlier Android launch / welcome / recovery state | Recorded physical S22 evidence, 15 Dec; earlier APK | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/compact-welcome.png` | 390?844 | Compiled shared controls at compact width | Headless Windows; original experimental UI | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/desktop-chat.png` | 960?820 | Compiled desktop controls with real model output | Headless Windows; original experimental UI | Historical evidence; caption superseded build |
| 6 | `docs/screenshots/desktop-welcome.png` | 960?820 | Compiled desktop welcome controls | Headless Windows; original experimental UI | Historical evidence; caption superseded build |

## Architecture sources

| Location | Purpose and provenance | Size / suitability |
| --- | --- | --- |
| [README.md](../README.md#system-architecture) | Current local inference and voluntary HTTPS reporting system, maintained as Mermaid source. | Responsive vector rendering; README selection. |
| [ARCHITECTURE.md](architecture/ARCHITECTURE.md) | Baseline component flow and cancellation/lifecycle sequence; later reporting/personality changes require the current release context. | Mermaid; engineering case study. |
| [AUTONOMOUS_ENGINEERING_CASE_STUDY.md](portfolio/AUTONOMOUS_ENGINEERING_CASE_STUDY.md) | Original experiment workflow diagram, before later hosted reporting. | Mermaid; historical case study, not current system diagram. |

No independent project architecture image exports, additional original illustration sets or relevant JPEG/WebP/GIF/PDF diagrams were discovered outside the assets listed here. SVG artwork source was inspected for content; the PNG feature/icon counterparts were inspected visually.

## Duplicate/generated copies excluded from selection

- Canonical `assets/store/feature-1024x500-play.png`; identical copies: `artifacts/store/google-play/feature-graphic.png`.
- Canonical `assets/store/icon-512.png`; identical copies: `src/WanderingWizard.Android/Resources/drawable/wizard.png`, `src/WanderingWizard.App/Assets/wizard-512.png`, `artifacts/store/google-play/app-icon.png`.
- Canonical `docs/screenshots/android-s22/local-inference.png`; identical copies: `.cache/android/startup-fix/final-s22-response.png`.
- Canonical `docs/screenshots/android-s22/relaunch.png`; identical copies: `.cache/android/startup-fix/final-s22-relaunch.png`.
- Canonical `docs/screenshots/android-s22/welcome.png`; identical copies: `.cache/android/startup-fix/final-s22-welcome.png`.
- Canonical `docs/screenshots/android-usability/multiline-keyboard.png`; identical copies: `.cache/android/usability/captures/final-typing.png`.
- Canonical `docs/screenshots/android-usability/response-scrolled.png`; identical copies: `.cache/android/usability/captures/final-scrolled.png`.
- Canonical `docs/screenshots/android-usability/response.png`; identical copies: `.cache/android/usability/captures/final-response.png`.
- Canonical `docs/screenshots/android-usability/welcome.png`; identical copies: `.cache/android/usability/captures/final-launch.png`, `.cache/android/usability/captures/final-relaunch.png`.
- Canonical `docs/screenshots/play/compact-report.png`; identical copies: `.cache/final-privacy/compact-report.before.png`, `.cache/privacy/compact-report.before.png`.
- Canonical `src/WanderingWizard.App/Assets/wizard-150.png`; identical copies: `artifacts/windows/portable/Assets/Square150x150Logo.png`.
- Canonical `src/WanderingWizard.App/Assets/wizard-44.png`; identical copies: `artifacts/windows/portable/Assets/Square44x44Logo.png`.
- Canonical `src/WanderingWizard.App/Assets/wizard-50.png`; identical copies: `artifacts/windows/portable/Assets/StoreLogo.png`.

The 512px app icon, Android drawable and ignored upload icon are identical. Windows package logos duplicate tracked size variants. Some diagnostic captures duplicate the documented S22 files. Remaining size variants and PNG encodings can differ in bytes despite depicting the same emblem; they are not separate creative assets.

## Privacy and reuse boundaries

The selected Android JPEG was reviewed at full resolution and in metadata: no visible personal text, receipt, credential or GPS/owner/serial/comment tags were found. Generic status-bar icons/time/battery and distinct per-image metadata identifiers remain in the unchanged source copy. No coordinates or identifier values are recorded here. Other candidates were assessed on contact sheets; inspect metadata and full resolution again before independently publishing an unselected asset. The old external-policy previews display the approved public developer contact only; they do not establish website deployment.

Do not imply that local screenshot storage establishes a Google Play install, that every generated reply has good quality, or that reporting previews prove a real receipt. The existing image set is adequate for this README. Any future desire for native Windows session imagery is optional presentation enhancement, not a blocker or a request for fresh captures.
