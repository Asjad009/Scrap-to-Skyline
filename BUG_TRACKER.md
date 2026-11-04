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

## 4 November — M1b Editor verification

| ID | Trigger / actual | State / evidence |
|---|---|---|
| ENV-003 | Batch Editor exits 198 before compilation because no valid license is resolved. | Resolved for this run by opening the existing Hub session; `Logs/m1b-setup.log` failure and `Logs/m1b-setup-hub-session.log` setup exit 0 retained. |
| TEST-001 | Synthetic mouse/touch presses filtered out by unfocused Editor routing; initial 3 input tests failed. | Fixture corrected to temporarily use Game-view routing/IgnoreFocus and restore settings; movement and touch cases pass in subsequent runs. Diagnostic: `Logs/m1b-input-diagnostic.log`. Production cancellation is unchanged. |
| M1B-001 | Tall portrait at the northeast corner clips the footprint; viewport edge x=1.05555. | Verified/closed in Editor: horizontal follow bound x=5, zoom/rotation unchanged; corner framing/escape regression passes in `Logs/m1b-verified.xml`. Physical coverage remains pending. |
| TEST-002 | Optional screenshot helper references an absent ScreenCapture module and fails compilation. | Verified/closed: helper removed without adding packages; final suite compiles and passes 4/4. Initial failure retained in `Logs/m1b-final.log`. |

## 4 November — M2a implementation

| ID | Trigger / actual | State / evidence |
|---|---|---|
| ENV-004 | Unity batch setup/test launch cannot acquire the existing Editor entitlement; licensing client reports no valid license and exits 198 before project compilation. | Open environment blocker. `Logs/m2a-setup.log` records the failure. M2a source/tests are present, but Editor scene wiring and test results cannot be claimed until the existing Unity license session is restored. |

| M2A-001 | M2a review found a missing SceneManagement import, unbounded supply respawn allocation, setup not integrated into the setup workflow, missing integration/regression coverage, and leaked test objects. | Source fixes committed on `m2a-inventory-collection`; Unity compilation and tests remain unverified because ENV-004 blocks the Editor before compilation. |

| M2A-002 | Follow-up review found a scanner fixture missing the PickupQuery layer, deferred stack destruction that could repeat before end-of-frame removal, weak idempotent setup repair, unverified committed Yard_001 integration, and generated metadata whitespace. | Source and metadata fixes applied on `m2a-inventory-collection`; scene integration remains open because the approved setup workflow still exits 198 before compilation. | Working-tree diff, Core compilation, Unity setup/test logs; no serialized Yard_001 change is claimed. |

| M2A-003 | Final audit hardened unsupported material handling and lifecycle initialization, applied PickupQuery filtering to pooled pickups, and expanded behavioral/idempotence/serialization test coverage. | Source changes complete; Editor verification remains blocked. | Core compilation: 0 warnings/0 errors. Unity setup, EditMode and PlayMode exit before compilation with license error 198; no Yard_001 serialization or Unity test pass claimed. |
