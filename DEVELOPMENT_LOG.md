# Development log

## 4 November 2026 — M2a implementation

- Created task branch `m2a-inventory-collection` from the unchanged `main` tip; `main` was not modified.
- Added the plain `Studio.Core` inventory model with stable Wood/Metal material IDs, nonnegative counts, capacity 12, rejected invalid operations and explicit return results.
- Added Unity runtime collection components: pickup token reservation, nonallocating scanner, bounded supply respawn, non-authoritative held-stack visuals and rate-limited full-cart feedback.
- Added game-side return-pad behavior that clears held inventory on entry without charge, plus an Editor-only scene setup method for the existing M1b yard.
- Added EditMode inventory tests and PlayMode collection/capacity/return tests. No Android test or claim was made.
- Unity batch setup/test execution is currently blocked by the installed Editor's licensing client: exit 198 reports no valid Unity Editor license. The M2a scene setup method therefore has not been executed in this environment, and M2a remains pending Editor verification.
- Review fixes: imported `UnityEngine.SceneManagement`, made supply respawn reuse a bounded pool, invoked M2a setup from `ProjectSetup.Configure`, added scene-integration and replenishment/scanner/full-cart tests, and cleaned up test-created objects.
- Follow-up review fixes: assigned the `PickupQuery` layer in the scanner test, replaced deferred stack-child destruction with a bounded loop, made `M2aSetup.Configure()` reconcile existing supplies/components/references, and removed trailing whitespace from generated M2a `.meta` files without changing metadata values.
- Re-ran the approved `ProjectSetup.Configure()` workflow for scene integration. Unity again exited before compilation with license error 198 (`No valid Unity Editor license found`), so `Yard_001.unity` was not changed and serialized M2a scene integration remains unverified.

## 4 November 2026 — M2a final audit continuation

- Hardened the Core inventory against unsupported enum values and made collection initialization safe when lifecycle ordering is unusual.
- Applied PickupQuery layer assignment to spawned and reused supply pickups, retained bounded stack-child destruction, and exposed a narrow stack presenter configuration seam for tests/setup.
- Added regression assertions for pool identity reuse, scanner layer filtering, full-cart rate limiting with separate pickups, stack shrink after return, setup idempotence, serialized references and close/reopen persistence.
- Core compilation passed with 0 warnings and 0 errors. Repeated setup, EditMode and PlayMode attempts remained blocked before compilation by Unity license error 198: no access token, zero matching entitlements and missing `com.unity.editor.headless`.
- No scene serialization or Unity test pass is claimed; `Yard_001.unity` remains unchanged. No Android device testing was performed.

## 4 November 2026 — Resume after usage reset

- Resumed the same project from clean commit `85b98a4`; verified the existing APK still matches its recorded SHA-256 and byte length. Retained the successful prior build/test results without repeating unchanged checks.
- Queried bundled ADB: no listed devices. Checked both the Unity SDK and standard per-user SDK emulator paths: neither contains emulator.exe. No new installation or device assumption made.
- Owner explicitly approved Editor-only M1b while retaining pending M1a physical smoke acceptance. Added theme-independent Studio pointer/movement/camera components and an additive yard blockout with worker/cart proxies, boundary walls and prototype pause/resume controls.
- First setup attempt stopped before compilation with license exit 198; opening the existing Hub session restored entitlement and the setup then compiled/generated the scene successfully. No new dependency or authentication automation.
- Initial movement suite failed 3 input cases: diagnostics showed queued synthetic presses were filtered by unfocused batch Editor input routing. The test fixture now temporarily routes virtual input to the Game view and restores settings afterwards. Production focus cancellation remains enabled.
- The next run passed movement/collision/touch ownership; the focus test was corrected to exercise the actual Resume button after focus loss opens Pause. A tall-portrait corner regression then exposed right-edge clipping; expanded camera center-follow bounds without changing zoom/rotation. Final regression passes **4/4**, exit 0, in `Logs/m1b-verified.log`. Optional screenshot helper failed compilation and was removed; no package added. The existing Android APK remains the M1a build.

## 3 November 2026 — Resume existing project / M0 and M1a

- Inspected the exact existing root and design archive before editing. Found documentation only, no initialized Unity project or Git history. Checked FINAL_AUDIT_REPORT and resolved stale approval metadata through the current instruction; preserved all approved subject documents and the ZIP.
- Read the supplied lead-engineer brief, current planning sources, archived GDD and companion source documents; verified the archive's aggregate includes all eleven sources verbatim. Older storage semantics remain superseded by root architecture v0.2.
- Recorded the requested Unity 6.6 override, explicit setup-dependency approval, temporary development app-ID decision and unconfirmed devices. Did not create another Codex project, Unity wrapper or remote.
- Initialized local Git/main and preserved the supplied baseline in `fe3e967`; added Unity cache/build/secret exclusions. Added hashes for later preservation checks.
- Seeded Unity at this root from the installed 6000.6.7f1 URP template; kept only approved direct dependencies. First import succeeded. Added bootstrap runtime, non-destructive scene/setup automation, separate APK build configurations and a meaningful scene-lifecycle test.
- First authored setup compilation failed due to ambiguous ShadowQuality enum; qualified the engine enum. Updated tests for the actual 6.6 object-search API. Corrected run and test results belong in BUILD_REPORT.md, not an assumed pass here.
- Started approved editor-matched Android module installation through Hub. Downloads finished; Windows elevation requires direct user action. No attempt to automate the security prompt.
- Prepared the requested Editor/emulator/physical testing plan. No emulator/phone run or performance result is claimed. Stop at the unmet M1a physical smoke gate before adding unrelated gameplay.
- Verified corrected setup, PlayMode bootstrap/repeated-root test (1/1), matched Android tool executables and both native profiles. Fixed Android display-name discovery using the actual platform GUID (SETUP-002).
- First Android APK succeeded, but inspection caught the explicit-target build overload resetting ETC2. Fixed the command to use the profile-native API; rebuilt successfully and verified ETC2 survives (SETUP-003). Current APK is 35,715,573 bytes; package/ABI/IL2CPP/manifest/signature/ZIP checks pass. BUILD_REPORT.md and `Docs/Verification/android-apk.json` record exact hash, source commit and coverage limits.
- Saved foundation in `d9ab4ad` and profile-build fix in `31d8e08`, after the original baseline commit. No remote/push or publication. Source documents/archive remain unchanged except the intentional current status update; no physical-device or complete-game acceptance is claimed.
