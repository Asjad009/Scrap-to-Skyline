# M2a device-preparation review

Reviewed 4 November 2026 on `m2a-inventory-collection`, source commit `c12b7ad5b108562e24e6a051e8843d0942b73972`. This is a fresh source/evidence review after the integration work. No gameplay code was changed for this review or the APK build.

## Evidence audit

- All 37 entries in `Docs/Verification/m2a-editor.json` match the current source hashes, including the saved Yard_001 scene, runtime, tests, assembly definitions, packages and layer configuration.
- Both original NUnit XML hashes match the receipt. Parsed results: EditMode 6 passed/0 failed; PlayMode 12 passed/0 failed, including all four M1 cases. Core build/setup log hashes also match. These are retained Editor results, not newly executed device tests.
- The saved-yard test teleports the controller between supplies and the return pad. It proves the serialized collection loop, not visibility, touch feel, manual routes or Android performance.
- Reviewed inventory/collector/reservation/scanner/pool/stack/feedback/return lifecycle, input/focus/pause, camera, serialized supply transforms and the existing Android build method/profile. The authored supply pools contain at most twelve pickup colliders in total, below the scanner's 32-hit buffer.

## Findings remaining in the source APK

These issues do not prevent producing a diagnostic APK. They prevent treating its build success or existing Editor tests as complete gameplay/device acceptance.

| ID | Priority / location | Finding and proof | Scope / proposed correction |
|---|---|---|---|
| M2A-007 | P2, `Assets/Studio/UnityRuntime/Collection/SupplyZone.cs:82`; `Assets/Games/ScrapToSkyline/Editor/M2aSetup.cs:70` | Pickups inherit the flattened supply cube's scale. Supply top is world y=0.175; pickup center is y=0.0875 and top is y=0.13125. The front-row center-column pickup is wholly inside each opaque supply cube. This is confirmed by serialized transforms, creation dimensions and opaque Lit material settings; no rendered screenshot or device observation is claimed. | Current-yard visual/readability defect: players cannot see every available token. Use an unscaled pickup anchor or separate the base visual from the supply root, and place pickups above the base. Verify all six tokens visually and by walking the route. |
| M2A-008 | P2, `Assets/Studio/UnityRuntime/Collection/FullCartFeedback.cs:17` | Full-cart feedback only calls Debug.Log. There is no on-screen, audio or haptic full-cart cue. Existing tests verify throttled log/report behavior, not a player-facing notification. | Known current usability gap. Logcat can diagnose rejection, but a visible-feedback acceptance item must remain open until an agreed player cue exists. |
| M2A-009 | P2, `Assets/Studio/Core/Inventory/InventoryModel.cs:35` | `Total + amount` can overflow before checking capacity. Direct execution of the actual Core source: add 1 wood, then add `int.MaxValue` wood; both return Accepted=true and Wood/Total become -2147483648 despite capacity 12. Existing tests do not cover this bound. | Confirmed domain-invariant defect. Current production caller `CollectService.TryCollect` adds exactly one, so this is not reachable from ordinary M2a pickup input. Compare `amount > Capacity - Total` after validating the state/amount, and add a rejected-int.MaxValue regression before calling integer-bound coverage complete. |

No new P0/P1 crash, resource deadlock or capacity bypass through the current one-item pickup path was established by this review. This is not proof that none can occur on a phone. The P2 findings above remain open; the APK intentionally packages the exact reviewed implementation rather than an unrequested gameplay revision.

## Coverage limits for device acceptance

- Query-buffer saturation/ordering above 32 colliders is not reported or tested; it is outside the current twelve-token authored density. Do not extend the existing test pass to a maximum-density stress claim.
- Stack presentation creates/destroys bounded primitive visuals, and replenishment uses coroutines. Their allocation/GC costs require device profiling; the review does not certify steady-state allocation budgets.
- Wood/metal visuals are primitive placeholders without a numeric material-count HUD. The checklist identifies supplies by location and uses stack count plus rejection/return logs; that is distinct from verifying authoritative per-material counts directly on a phone.
- Fresh process launches start a new M2a session; persistence belongs to M2b and is not part of this APK's acceptance.

Device outcomes and performance remain **NOT RUN**. See `Docs/M2A_DEVICE_ACCEPTANCE.md` for practical execution steps and `Docs/Verification/m2a-android-apk.json` for the completed packaging evidence.
