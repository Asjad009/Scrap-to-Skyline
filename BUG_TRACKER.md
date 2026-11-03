# Bug tracker

Updated 3 November 2026. Severity/workflow authority: TESTING_GUIDE §11. Environment blockers are separate from game defects; no gameplay has been tested yet.

| ID | Trigger / expected / actual | Severity / state | Evidence / verification |
|---|---|---|---|
| SETUP-001 | Compile ProjectSetup: intended engine ShadowQuality enum; compiler found two imported enums. | Major setup defect; verified/closed. | `Logs/project-setup.log`: CS0104; fixed with `UnityEngine.ShadowQuality.Disable`; corrected setup return code 0 and PlayMode 1/1 pass. |
| ENV-001 | Android modules absent at inspection; expected matched build support/toolchain. | Environment blocker; verified/closed for installation. | Editor-matched AndroidPlayer present; NDK r27c, Java 17.0.18, ADB 37.0.1 and SDK build-tools 36.0.0 verified. Android build result remains separate. |
| ENV-002 | M1a requires cold start on a named physical ARM64 phone; no device models/access confirmed. | Acceptance blocker; open. | Owner explicitly says no confirmed devices. `Docs/ANDROID_TEST_PLAN.md` preserves the device gate. |
| SETUP-002 | Native Android profile creation compared human-readable name to Android; installed Editor returns Android™. | Major setup defect; verified/closed. | `Logs/android-profiles.log` and `Logs/android-profile-discovery.log`; fixed selector uses verified platform GUID; `Logs/android-profiles-final.log` exits 0 and both native profile assets have intended diagnostic/ETC2 flags. |
| SETUP-003 | First successful APK build used BuildPlayerOptions with target but no subtarget; Unity persisted Generic (0) over the active ETC2 (5) profile. | Major build-configuration defect; verified/closed. | Switched to BuildPlayerWithProfileOptions. `Logs/android-development-build-profile.log` reports successful APK build/exit 0; both native profile assets still have ETC2 (5) after the build. |

Targets/risks from FINAL_AUDIT_REPORT are not automatically runtime bugs. Record actual build/test failures here and close only with relevant evidence.
