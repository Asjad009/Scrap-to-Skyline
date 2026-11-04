# Build and test report

3 November 2026. Root project, bootstrap test and Android development APK verified. **M1a remains blocked at the physical-phone cold-start gate.** Gameplay implementation has not started.

Resume verification, 4 November 2026: existing APK hash/size still match the receipt; no implementation change or rebuild. Bundled ADB lists no devices. Emulator binary absent in both checked SDK locations. Prior Editor/build results remain valid within their stated scope; device acceptance remains pending.

| Run | Actual result | Evidence |
|---|---|---|
| Initial import | Completed and verified: Unity 6000.6.7f1 batch import exits 0. | `Logs/initial-import.log`, ending “Exiting batchmode successfully” and return code 0. |
| First authored setup compile | Failed: CS0104 ambiguous ShadowQuality. Fix implemented; original failure retained. | `Logs/project-setup.log`; SETUP-001. |
| Corrected setup | Completed and verified: return code 0; STS_SETUP_COMPLETE marker; no project C# errors/warnings. | `Logs/project-setup-fixed.log`. |
| Bootstrap PlayMode | Passed: 1 total, 1 passed, 0 failed/skipped; test duration 0.453448 seconds. Checks actual yard load, repeated startup, root identity and nominal frame-rate setting. Not a measured FPS result. | `Logs/playmode-tests.log`, `Logs/playmode-results.xml`; compact summary `Docs/Verification/setup-results.json`. |
| Android development APK, first attempt | Build succeeded; APK 34,910,056 bytes, signature/archive/identity/ABI checks passed. Post-build inspection found ETC2 profile reset to Generic, so this is superseded by the corrected build below. | `Logs/android-development-build.log`; SETUP-003. |
| Android native profiles, first attempt | Failed: exact display-name comparison did not match Android™. Android target compilation itself succeeded. Discovery confirmed its installed platform GUID; selector fixed. | `Logs/android-profiles.log`, `Logs/android-profile-discovery.log`; SETUP-002. |
| Android native profiles, corrected/final | Completed and verified: exit 0, no project C# errors/warnings. Development has development/profiler on; ReleaseLike has both off; script debugging off; both ETC2 and APK (not AAB). | `Logs/android-profiles-fixed.log`, `Logs/android-profiles-final.log`; native assets under `Assets/Settings/Build Profiles/`. |
| Android development APK, profile-preserving build | Completed and verified: build/exit 0; APK 35,715,573 bytes (34.06 MiB). Profile-native API preserves ETC2 (5) in both profiles after building. | `Logs/android-development-build-profile.log`; `Docs/Verification/android-apk.json`; source commit `31d8e087eb237bc1d132561f079848cef7d99bfd`. |
| Android release-like APK | Not built. | Same IL2CPP/ARM64 settings, separate no-development build command. |
| Emulator / physical device | Not run; no confirmed access. | ENV-002; testing plan. |

Exact direct package requests and resolved transitive versions are in `Packages/manifest.json` / `Packages/packages-lock.json`. Temporary test ID: `com.asjad.scraptoskyline.dev`; no production signing or publishing configured. APK outputs/logs are ignored local artifacts.

## Current development artifact

- Path: `Builds/Android_Development/ScrapToSkyline.apk`.
- SHA-256: `67179d17bd4db3471d8ebf9384f627b13ea4879ea5c35444ffa5924eecfc1db7`.
- Inspected with the installed AAPT2/apksigner: app label Scrap to Skyline, ID `com.asjad.scraptoskyline.dev`, version 0.0.1/code 1, minimum API 26, target/compile API 36, portrait feature, OpenGL ES 3.1 requirement.
- ZIP integrity passes; only `arm64-v8a` native libraries, including `libil2cpp.so`; v2 APK signature verifies with one signer. Normal player compilation excludes project Editor/test assemblies and Unity test runners.
- This **development** APK declares INTERNET and has profiler connection enabled. No external-storage or ad-ID permission is declared. Release-like permissions/offline behaviour have not been tested on a device.
- Matched tools: JDK 17.0.18+8, NDK r27c/27.2.12479018, SDK Build Tools 36.0.0; see environment report.
- Filesystem APK size is the compressed artifact measure. Unity's report total is separately 677,260,271 bytes; ZIP entries expand to the independently recorded amount in the JSON receipt. Neither is a measured installed size or runtime memory result.

The APK contains the bootstrap and a primitive yard only. It is not the complete three-job game, production asset set or release candidate. No emulator install, phone install, touch/lifecycle/profile or Play Store test occurred. Physical-device availability (ENV-002) is the remaining M1a acceptance blocker; later gameplay stages retain their roadmap dependencies.

The PlayMode log includes a nonfatal licensing access-token refresh error; entitlement resolution succeeded and the test runner reports exit code 0. No game exception or assertion failure occurred. Physical/device/rendering/performance acceptance is not inferred from this pass.
