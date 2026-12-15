# Current physical Android usability evidence

Galaxy S22 SM-S901E, Android16/API36,4KB pages,15 December2026. Final0.2.0 release-derived test APK SHA-256 `b44e388fad533805e74e4331513b786e363b9830f86e91d3ae420286d84529b3`.

- [welcome](welcome.png): launch with no keyboard.
- [multiline keyboard](multiline-keyboard.png): two controlled lines and Send remain above the open IME.
- [response](response.png): real general-fantasy inference completed; keyboard stayed closed.
- [scrolled response](response-scrolled.png): manual refocus opens IME; swiping reveals the reply while the composer remains accessible.

ADB screenshots cropped from1080×2340 to1080×2115 to exclude status/notification and navigation bars, saved as opaque24-bit RGB. App pixels were not retouched or generated. Only public test text was entered. Additional checks observed Back dismissal, New without IME and cold relaunch; app-PID logs contain no fatal events. These replace the earlier captures for current store review; earlier folders remain historical evidence. See [handover](../../PLAY_RELEASE_HANDOVER.md) for release gates. Raw diagnostics are ignored under `.cache/android/usability/`.
