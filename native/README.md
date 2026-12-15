# Native inference

Managed binding: LLamaSharp 0.30.0 (MIT). Engine: llama.cpp c0c7e147e7efa6c5858754b47259ba4880f8a906 (MIT), matching the binding's NuGet release notes. Windows binaries come from LLamaSharp.Backend.Cpu 0.30.0. Its NuGet archive contains desktop platforms only.

Android builds the same engine with NDK r28c, baseline ARMv8-A, CPU only, static C++ runtime, OpenMP disabled, shared llama/ggml libraries, and 16 KB maximum/common ELF page sizes. No custom unmanaged ABI declarations. No network/server/tools components. Source archive SHA-256 is pinned in the build script. Do not edit downloaded source without updating provenance.

Run `scripts/Build-NativeAndroid.ps1` with CMake/Ninja on PATH and ANDROID_HOME set. Optional explicit `-AndroidSdk`, `-Cmake`, `-Ninja`. Outputs are ignored in `native/build/android-arm64/bin`. The Android host includes only the four required `.so` files. Inspect final ELF, RELRO and APK ZIP alignment; compiler flags alone are not acceptance evidence.
