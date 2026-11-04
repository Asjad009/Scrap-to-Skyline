# Development log

## 4 November 2026 — Resume after usage reset

- Resumed the same project from clean commit `85b98a4`; verified the existing APK still matches its recorded SHA-256 and byte length. Retained the successful prior build/test results without repeating unchanged checks.
- Queried bundled ADB: no listed devices. Checked both the Unity SDK and standard per-user SDK emulator paths: neither contains emulator.exe. No new installation or device assumption made.
- M1a physical smoke acceptance remains open. Requested an explicit sequencing exception for Editor-only M1b joystick/cart/camera work while retaining pending Android device acceptance; no gameplay implementation begins before the answer.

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
