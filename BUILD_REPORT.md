# Build and test report

3 November 2026. M1a in progress; not a complete Android or gameplay acceptance pass.

| Run | Actual result | Evidence |
|---|---|---|
| Initial import | Completed and verified: Unity 6000.6.7f1 batch import exits 0. | `Logs/initial-import.log`, ending “Exiting batchmode successfully” and return code 0. |
| First authored setup compile | Failed: CS0104 ambiguous ShadowQuality. Fix implemented; original failure retained. | `Logs/project-setup.log`; SETUP-001. |
| Corrected setup | Completed and verified: return code 0; STS_SETUP_COMPLETE marker; no project C# errors/warnings. | `Logs/project-setup-fixed.log`. |
| Bootstrap PlayMode | Passed: 1 total, 1 passed, 0 failed/skipped; test duration 0.453448 seconds. Checks actual yard load, repeated startup, root identity and nominal frame-rate setting. Not a measured FPS result. | `Logs/playmode-tests.log`, `Logs/playmode-results.xml`; compact summary `Docs/Verification/setup-results.json`. |
| Android development APK | Build in progress; no artifact/pass claimed yet. | `Logs/android-development-build.log`. |
| Android native profiles, first attempt | Failed: exact display-name comparison did not match Android™. Android target compilation itself succeeded. Discovery confirmed its installed platform GUID; selector fixed. | `Logs/android-profiles.log`, `Logs/android-profile-discovery.log`; SETUP-002. |
| Android native profiles, corrected/final | Completed and verified: exit 0, no project C# errors/warnings. Development has development/profiler on; ReleaseLike has both off; script debugging off; both ETC2 and APK (not AAB). | `Logs/android-profiles-fixed.log`, `Logs/android-profiles-final.log`; native assets under `Assets/Settings/Build Profiles/`. |
| Android release-like APK | Not built. | Same IL2CPP/ARM64 settings, separate no-development build command. |
| Emulator / physical device | Not run; no confirmed access. | ENV-002; testing plan. |

Exact direct package requests and resolved transitive versions are in `Packages/manifest.json` / `Packages/packages-lock.json`. Temporary test ID: `com.asjad.scraptoskyline.dev`; no production signing or publishing configured. APK outputs/logs are ignored local artifacts. Record hash/bytes and real SDK/NDK/JDK versions only after verification/build.

The PlayMode log includes a nonfatal licensing access-token refresh error; entitlement resolution succeeded and the test runner reports exit code 0. No game exception or assertion failure occurred. Physical/device/rendering/performance acceptance is not inferred from this pass.
