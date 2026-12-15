# Physical S22 evidence

Unmodified ADB captures on15 December2026 from the final0.2.0 release-derived test APK, SHA-256 `90fa057777eade2af80f9aa8753d1abccb11b9efc3d7a2228cbab9c54e08aae0`. Galaxy S22 SM-S901E, Android16/API36, ARM64,1080×2340,4KB pages.

- [welcome.png](welcome.png): visible interface following app-only test-data reset and launch.
- [local-inference.png](local-inference.png): actual generated reply to the built-in public example; completed turn26.0s. This is one observation, not a performance benchmark.
- [relaunch.png](relaunch.png): visible welcome after force-stop and a new cold process.

These are physical Android screenshots, distinct from headless captures in `../play/`. No fake inference or reporting receipt is shown. See [investigation](../../ANDROID_STARTUP_FIX.md) for logs, limitations and remaining acceptance. Owner must review suitability before store use.
