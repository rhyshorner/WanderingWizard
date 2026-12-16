## Branding and provenance

The upload icon is an unchanged copy of `assets/store/icon-512.png`; the feature graphic is an unchanged copy of `assets/store/feature-1024x500-play.png`. Both retain the original wizard path-and-staff emblem, forest green, muted gold and cream. The feature includes **The Wandering Wizard** and **A little perspective. A rather long journey.**, using the existing Georgia title and Segoe UI caption. Artwork was originally drawn by `scripts/New-BrandAssets.ps1`, with the opaque feature export prepared by `scripts/Prepare-PlayAssets.ps1`. No new image generation, stock artwork, franchise characters, badges or performance claims were added.

The icon has a full square background with no baked-in corner mask or drop shadow. Its RGBA alpha channel is present even though its pixels are opaque. The feature is RGB without an alpha channel. Visual review found the emblem, title and complete tagline readable, with margins and no clipped text. Play can crop promotional placements; review its upload previews before publishing.

## Phone screenshots — preserved candidates

The original preparation produced instructions only. Later discovery found eight existing Android JPEGs in ignored upload storage. Seven useful captures are now preserved through the [tracked candidate collection](assets/google-play/README.md), including the existing README conversation image. The collection records source filenames, dimensions, version evidence and privacy review. Exact installed package/track and actual listing usage remain unconfirmed; no uploaded set is inferred.

Existing physical captures in `docs/screenshots/android-usability/` are genuine but show the earlier APK (`b44e388f…`), suggested prompts and/or the older placeholder appearance. They remain historical evidence, not current upload files. `docs/screenshots/android-s22/` is older still. `docs/screenshots/play/` contains headless Windows renders, including a report preview with fake transport; these were excluded. Owner-confirmed acceptance of the final APK does not supply screenshot files or prove installation from Google Play.

The existing collection meets the current README presentation needs. For a future separately authorised listing update that requires fresh Google Play-delivered evidence, the original five-screen capture plan remains a reference:

| Filename | Capture | Suggested alt text (review against actual image) |
| --- | --- | --- |
| `01-welcome.png` | New conversation, keyboard closed, final empty suggestion area and privacy notice visible. | The Wandering Wizard welcome screen with its journey tagline and voluntary reporting notice. |
| `02-everyday-question.png` | Enter a harmless everyday question, such as too many browser tabs; wait for a real reply. | An everyday question and a fantasy comparison generated locally by the wizard. |
| `03-wizard-humour.png` | Ask a different harmless question, such as an endless meeting; use its actual generated response. | A second everyday predicament with an original wizard-generated fantasy reply. |
| `04-about.png` | Open About and show the actual local AI/offline information. | About The Wandering Wizard and its on-device AI functionality. |
| `05-report-review.png` | Optional: open Report on a harmless reply and show the review/consent screen before sending. | Optional report review with a reason, comments and explicit submission consent. |

Use public, invented questions only; do not use real conversations, contact details or other personal information. Never invent or retouch a generated reply. Check the actual output for inappropriate material, personal information and franchise references; use another genuine run if unsuitable. Dismiss the keyboard for chat captures and frame the question and response legibly. Capture About/report review in separate images rather than mosaics. Do not submit a report merely to make a screenshot, and do not include receipts, infrastructure/debug details or private notification content.

Use the S22 hardware screenshot shortcut while only the application is visible, with notification previews suppressed and unrelated overlays closed. Review each image locally before copying it into `artifacts/store/google-play/phone-screenshots/`. Crop only system bars/irrelevant edges if needed; preserve the application pixels and never stretch or rebuild the interface. Export as opaque 24-bit RGB PNG or JPEG. Record the capture date, installed app version/code, Google Play track/install provenance, dimensions and any crop in a short `CAPTURES.md` beside the files. Do not put device serials, accounts or network identifiers in that record.

Native S22 portrait captures can satisfy the basic size/aspect limits without being exactly 9:16. For Google's enhanced screenshot recommendation formats, aim for at least four genuine 1080×1920 (9:16) portraits only if an honest crop retains the relevant interface; do not distort or hide essential UI to force that ratio. Basic listing eligibility and enhanced promotion are different checks.

## Requirements and validation

Official requirements checked 16 December 2026: [Google Play preview assets](https://support.google.com/googleplay/android-developer/answer/9866151?hl=en) and [icon design specifications](https://developer.android.com/distribute/google-play/resources/icon-design-specifications).

- Icon: 512×512, 32-bit PNG with alpha, sRGB artwork, maximum 1024 KB; this set also enforces the owner's stricter 1,000,000-byte ceiling.
- Feature: 1024×500, 24-bit PNG without alpha (or JPEG). This set uses PNG.
- Phones: 2–8 screenshots, PNG/JPEG, at most 8 MB each, each dimension 320–3840 pixels; longest side no more than 2.3 times shortest. Use opaque RGB images. Aim for 4–6 distinct portraits. Google's enhanced recommendation formats call for at least four 1080×1920 portraits or 1920×1080 landscapes for apps.
- Assets must depict the actual app. Avoid store badges, rankings, price promotions, unsupported claims and unauthorised third-party imagery. Add concise, accurate alt text where offered by Console (up to 140 characters).

Run from the repository root on Windows:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Prepare-PlayAssets.ps1
```

The execution-policy override applies only to this child process, avoiding a permanent policy change. The script copies the existing artwork into the ignored upload directory, checks decoded dimensions and PNG IHDR bit depth/channels and byte sizes, writes the measured inventory, and checks any supplied phone images against basic portrait/format/size limits. It does not rebuild app packages or access the device. Missing screenshots are reported as outstanding, never a passed screenshot set. Technical validation cannot establish genuine capture provenance or content safety; owner review remains required.

## Upload instructions

Once the owner approves the screenshot set and authorises submission, open Play Console → Grow users → Store presence → Main store listing, choose the listing language, and upload `app-icon.png`, `feature-graphic.png` and the reviewed numbered images under **Phone screenshots** in that order. Review the cropped previews and add alt text. Suggested feature alt text: “The Wandering Wizard emblem on forest green, with the tagline A little perspective. A rather long journey.” Icon alt text: “Gold wandering path and star-tipped wizard staff on forest green.”

Upload only images, not this inventory or capture records. Do not reuse phone captures for unsupported tablet/foldable form factors. Save/review the listing and resolve current Console requirements before any separately approved publication. This task did not upload, install from Play or publish anything.
