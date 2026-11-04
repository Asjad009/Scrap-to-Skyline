# Build and test report

## 4 November — P2 source-fix verification, no APK rebuild

The three M2a P2 findings are now corrected in source and the serialized yard. Core build: 0 warnings/errors; fresh EditMode 14/14 and PlayMode 13/13, both exit 0, including all four M1 regressions. Save/reopen/idempotence, pickup clearance/refill and reusable portrait full-cart UI checks pass. Receipt: `Docs/Verification/m2a-p2-fixes.json`. No physical Android test was performed. **The APK described below is still the c12b7ad artifact and does not contain these fixes; rebuild it before their device acceptance.** Its original build receipt remains historical evidence and was not overwritten.

## 4 November — M2a development APK and independent review

Built the unchanged gameplay source at `c12b7ad5b108562e24e6a051e8843d0942b73972` on `m2a-inventory-collection`. All 37 hashes in the Editor receipt match before/after the build; retained EditMode 6/6, PlayMode 12/12 and four M1 passes remain valid for that exact source. Those suites were not rerun during this packaging task.

| Check | Actual result |
|---|---|
| Unity Android build | **Succeeded, exit 0**, Unity 6000.6.7f1; `ProjectSetup.BuildDevelopment`, native Android_Development profile. Log: `Logs/m2a-android-development-build.log`. |
| APK | `Builds/Android_Development/ScrapToSkyline.apk`, **49,719,100 bytes (47.42 MiB)**; SHA-256 `43f2df215542b76e918b91d9ef04679cefc330f5d8914aafb168a27113e0649a`. |
| Archive / signature | ZIP CRC integrity passes; apksigner exits 0, v2 signature verifies with one Android Debug signer. Certificate SHA-256 matches the preserved M1a APK. |
| Identity / manifest | AAPT2 exits 0: `com.asjad.scraptoskyline.dev`, version 0.0.1/code 1, min API 26, target/compile API 36, portrait, OpenGL ES 3.1, debuggable. INTERNET is the only declared permission. |
| Native/runtime content | ARM64 only; libil2cpp.so present. APK metadata contains all eight M2a Core/collection/return types and the three diagnostic log markers. Player assembly manifest excludes project Editor/test assemblies, NUnit and Unity test runners. Unity Collections' shipped internal helper assemblies with Tests in their names are listed separately in the receipt. |
| Scene inclusion | Build log imports/opens the saved Yard_001 and reports it as Level 1. Saved scene source hash matches the reviewed integration. The compressed shipped scene binary was not parsed independently. |
| Build configuration | Development/profiler on, deep profiling/script debugging off. Both native profiles retain ETC2 (5), APK output and their original diagnostic settings; no tracked Unity source/settings changed. |
| Size interpretation | ZIP entries expand to 103,879,450 bytes; Unity report total is 691,923,610 bytes. Neither is installed size, PSS or measured runtime memory. Compressed APK is below the existing 100 MB prototype target. |
| Device / performance | Fresh ADB query lists **0 devices**. No installation, launch, touch, manual route, lifecycle, FPS/frame-time, PSS or thermal result. Release-like APK not rebuilt. |

Receipt: `Docs/Verification/m2a-android-apk.json`. Review: `Docs/M2A_REVIEW.md`. Practical checklist: `Docs/M2A_DEVICE_ACCEPTANCE.md` (all device rows NOT RUN). Runtime source was intentionally kept at the requested commit; no M2b work, push or merge.

Review findings remain open: M2A-007 (some pickup visuals embedded in supply bases), M2A-008 (full-cart feedback is log-only), M2A-009 (reproduced oversized bulk-add integer overflow; not reachable through the current one-item scanner). No newly confirmed P0/P1 failure through ordinary collection was established; this is not complete gameplay acceptance. The build log retains nonfatal licensing-token refresh and shutdown Curl diagnostics; entitlement resolution, build and process exit succeeded. No claim of a completely warning-free Android log is made.

## 4 November — Historical Editor-only M1b snapshot

Owner approved Editor-only joystick/cart/camera work while physical acceptance remains pending. Added an original primitive blockout, one combined CharacterController, Studio pointer/movement/camera components, safe-area prototype pause/resume and one EventSystem. Fixed a portrait corner clipping defect by expanding horizontal follow bounds while retaining fixed rotation/zoom.

- Scene setup: `Logs/m1b-setup-hub-session.log`, exit 0; no C# warnings/errors. The earlier attempt exited 198 before compilation; opening existing Hub restored licensing.
- Final PlayMode regression: **4 total, 4 passed, 0 failed**, duration 11.3238567 seconds; runner exit 0 in `Logs/m1b-verified.log`, detailed results `Logs/m1b-verified.xml`, compact receipt `Docs/Verification/m1b-editor.json`.
- Coverage: actual scene loading/repeated persistent root; injected mouse drag/release; CharacterController wall/corner movement and escape; camera screen-relative direction/fixed zoom/rotation and 0.45-aspect footprint framing; UI raycasts win; focus loss pauses/cancels; real Resume button and fresh press; Escape pause/resume; second touch cannot steal ownership or become an old held gesture.
- Earlier failures retained: `m1b-playmode.xml` (1/4), input diagnostic (queued events filtered by unfocused Editor), `m1b-playmode-focused.xml` (3/4; focus test needed Resume), `m1b-portrait.xml` (3/4; actual camera clipping). Test fixture temporarily routes synthetic input to the Game view and restores settings. Production focus cancellation remains enabled.
- Optional screenshot helper failed compilation because ScreenCapture is not an enabled module (`Logs/m1b-final.log`). Removed that helper; no new package installed. Final suite compiles/passes. No screenshot/manual visual QA or device result is claimed.

At that point no Android build had been produced for M1b; the recorded artifact was the M1a snapshot, before inventory/collection implementation. The newer M2a APK and its current limitations are recorded above. Physical acceptance remains open.

## 3 November — M1a build snapshot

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

## Historical M1a development artifact

- Archived path: `Builds/M1a_31d8e08/ScrapToSkyline.apk`; original output was `Builds/Android_Development/ScrapToSkyline.apk`, now occupied by the M2a build above. Old artifact hash verified before archival.
- SHA-256: `67179d17bd4db3471d8ebf9384f627b13ea4879ea5c35444ffa5924eecfc1db7`.
- Inspected with the installed AAPT2/apksigner: app label Scrap to Skyline, ID `com.asjad.scraptoskyline.dev`, version 0.0.1/code 1, minimum API 26, target/compile API 36, portrait feature, OpenGL ES 3.1 requirement.
- ZIP integrity passes; only `arm64-v8a` native libraries, including `libil2cpp.so`; v2 APK signature verifies with one signer. Normal player compilation excludes project Editor/test assemblies and Unity test runners.
- This **development** APK declares INTERNET and has profiler connection enabled. No external-storage or ad-ID permission is declared. Release-like permissions/offline behaviour have not been tested on a device.
- Matched tools: JDK 17.0.18+8, NDK r27c/27.2.12479018, SDK Build Tools 36.0.0; see environment report.
- Filesystem APK size is the compressed artifact measure. Unity's report total is separately 677,260,271 bytes; ZIP entries expand to the independently recorded amount in the JSON receipt. Neither is a measured installed size or runtime memory result.

The APK contains the bootstrap and a primitive yard only. It is not the complete three-job game, production asset set or release candidate. No emulator install, phone install, touch/lifecycle/profile or Play Store test occurred. Physical-device availability (ENV-002) is the remaining M1a acceptance blocker; later gameplay stages retain their roadmap dependencies.

The PlayMode log includes a nonfatal licensing access-token refresh error; entitlement resolution succeeded and the test runner reports exit code 0. No game exception or assertion failure occurred. Physical/device/rendering/performance acceptance is not inferred from this pass.
