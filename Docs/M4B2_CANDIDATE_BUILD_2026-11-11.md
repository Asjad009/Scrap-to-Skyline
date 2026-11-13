# M4b.2 save-integrated Android candidate — 11 November 2026

Built and verified the M4 save-integrated Development APK from `.utmp/m4b1-isolated`, preserving both original gameplay checkouts. This advances packaging/source binding while Gemini's music/haptics implementation remains pending. It is a pre-audio candidate, not final M4b sign-off.

## Artifact and verification

- APK: `Builds/M4b2_SaveIntegrated_PreAudio_20261111/ScrapToSkyline.apk`
- Size: **35,442,056 bytes** (33.80 MiB). This measures compressed artifact size only.
- SHA-256: `d0019ff3dcd9fa5c3744435be3d4e5ddb4d010bcd5db68b29f713e31e0646b4a`
- Unity **6000.6.7f1**, existing packages and authored Android_Development profile; IL2CPP, ARM64, ETC2, Development/profiler enabled. Existing app identity `com.asjad.scraptoskyline.dev`, version 0.0.1/code 1 is preserved.
- Build succeeded, exit **0**. APK ZIP CRC/unique-entry checks pass. Android v2 signature verification passes. Manifest/package/ABI verified. Packaged IL2CPP library and metadata match this build's generated inputs; generated C++ contains the save preparation/writer/recovery/retry and M3/M4 fields/flows.
- All **235** authored Assets/Packages/ProjectSettings files match the pre-build snapshot and tested source after build preservation. Restored files: none. No new authored source files. No gameplay/dependency revision was made for packaging.

Existing source-bound test evidence is reused unchanged: **62/62 EditMode**, **48/48 PlayMode**, zero failures/skips. No additional full-suite pass is claimed for this packaging-only step. Tests ran sequentially before this build; the build compiles Android-specific/native code.

The original root M2b APK is unchanged. The new candidate is stored separately and identified by its own hash. The save integration patch remains `Docs/Patches/m4b1-save-safeguards-integration.patch` and still targets current `game-m3b` plus closeout changes; it includes the prior five-file QA patch.

## Audio and device status

Located dedicated `C:/Users/adf11/Downloads/game-m4a-audio` at `b126d7313fb42bfa025cb4bd8695e3f84312562f`. At inspection it contained empty Audio/Haptics directories with their meta files, without implementation or a handoff patch. No file there was edited or imported, and no audio/haptics implementation was duplicated. Final hookup remains pending Gemini's patch.

A fresh ADB check lists **zero connected devices**. This APK was not installed or launched on a phone in this run. Phone frame-time/FPS, Android PSS, startup, thermals, save latency and actual process-kill/lifecycle behavior remain **NOT MEASURED / NOT RUN**. A successful Development build is not a phone/profile pass or release-like acceptance.

The owner reconfirmed all prototype manual tests acceptable and approved continuation; that acceptance is retained. No device models, Android versions or earlier tested APK identity were supplied. These gaps do not trigger another approval request, and no measurements are invented.

## Remaining closeout

1. Integrate Gemini's actual music/haptics patch and final hookup when ready, run its affected tests, and rebuild the final source-bound APK.
2. Record applicable named lower-end and mid-range phone compatibility, 10-minute warmed replay and 20-minute thermal/profile results using `Docs/M4B2_DEVICE_ACCEPTANCE.md` and existing `TESTING_GUIDE.md` targets. Use a separately bound release-like build for acceptance, keeping Development traces diagnostic.
3. Close actual blockers and assemble the final M4b.3 evidence before claiming full M4b completion. No M5 recruitment, publication, push, merge, dependency upgrade or original-checkout patch was performed.

Receipt: `Docs/Verification/m4b2-candidate-build-20261111.json`. Build, signature, manifest and ADB logs: `Logs/m4b2-candidate-build-20261111/`. Prior save evidence remains unchanged at `Docs/Verification/m4b1-save-integration-20261111.json`.
