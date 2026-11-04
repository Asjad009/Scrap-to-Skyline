# Bug tracker

Updated 4 November 2026. Severity/workflow authority: TESTING_GUIDE §11. M1/M2a Editor coverage is recorded below; physical acceptance remains pending.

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
| ENV-004 | Standalone batch Editor exits 198 with no cached token/license files and zero entitlements; `com.unity.editor.headless` lookup fails. | Resolved for this session by opening existing signed-in Store Hub 3.22.5 with activated Personal license. Fresh setup/EditMode/PlayMode exit 0. Failure: `Logs/m2a-license-probe.log`; successful evidence: `Docs/Verification/m2a-editor.json`. No missing installation component established. |

| M2A-001 | M2a review found a missing SceneManagement import, unbounded supply respawn allocation, setup not integrated into the setup workflow, missing integration/regression coverage, and leaked test objects. | Verified/closed in the final M2a setup/EditMode/PlayMode runs; see receipt. |

| M2A-002 | Follow-up review found a scanner fixture missing the PickupQuery layer, deferred stack destruction that could repeat before end-of-frame removal, weak idempotent setup repair, unverified committed Yard_001 integration, and generated metadata whitespace. | Verified/closed: actual Yard_001 serialization, repair/idempotence/reopen and scanner/stack tests now pass. |

| M2A-003 | Final audit hardened unsupported material handling and lifecycle initialization, applied PickupQuery filtering to pooled pickups, and expanded behavioral/idempotence/serialization test coverage. | Verified/closed: Core build 0 warnings/errors; EditMode 6/6 and PlayMode 12/12, exit 0. |

| M2A-004 | Two EditMode asmdefs share a folder, blocking compilation; Editor asmdef lacks a direct Core reference used by setup. | Verified/closed: isolated Core test assembly without changing GUIDs and added the reference; corrected setup and both test platforms pass. |
| M2A-005 | M2aSetup assigns ReturnPad `_player` via SerializedObject, but that field was not serialized. | Verified/closed: SerializeField added; saved reference survives deliberate repair/reopen and automatic repeated pad-entry checks. |
| M2A-006 | Stack-anchor helper creates an unintended cube/collider; scanner mask/supply parent rely on runtime defaults. | Verified/closed: empty transform anchor, explicit saved bindings, static and Editor tests pass. |
| TEST-003 | Authored yard scanner consumes isolated fixtures at the origin; stack assertion precedes deferred destruction; recollection assumes one overlap. | Verified/closed: distant fixtures, synchronized collider transforms, frame-end wait and item-accounting assertion. Final PlayMode 12/12; failed-run XML retained. |

M2a Android development packaging is now verified from source `c12b7ad`; physical lifecycle/performance and manual visual/touch/traversal acceptance remain unverified. Full-cart feedback retains its console-log prototype. M2b is not started.

## 4 November — Independent device-preparation review

| ID | Trigger / actual | Severity / state / evidence |
|---|---|---|
| M2A-007 | SupplyZone parents/scales pickups under a y=0.35 base and puts their local center at y=0.25: world pickup top 0.13125 is below opaque base top 0.175. Each front-row center pickup is fully inside the base. | P2 / open visual/readability defect. Static transform/dimension/material proof in `Docs/M2A_REVIEW.md`; no screenshot/device observation claimed. Use unscaled anchor/separate base and test visible routes. |
| M2A-008 | Full-cart ReportFull only Debug.Logs; no visible/audio/haptic cue informs the player. | P2 / open user-facing feedback gap. Existing Editor pass covers log throttling only; device checklist separates diagnostics from the absent player cue. |
| M2A-009 | Add 1 wood, then int.MaxValue wood through InventoryModel.TryAdd: capacity comparison overflows and accepts; Total/Wood become -2147483648. | P2 / open domain-bound defect, directly reproduced from actual Core source. Not reachable through current one-item CollectService caller. Use remaining-capacity comparison and reject-large-amount regression before claiming integer-bound coverage. |

No newly confirmed P0/P1 current-pickup-path failure was established; this is not proof of physical reliability or final acceptance. The APK intentionally retains the reviewed source, including these open issues. Receipt: `Docs/Verification/m2a-android-apk.json`; device count 0; no install/physical pass.
