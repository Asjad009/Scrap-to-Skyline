# M4b.2 release-like candidate — 11 November 2026

Built the existing Android_ReleaseLike profile from the save-integrated isolated M4 source, preserving original checkouts and the earlier Development APK. No gameplay, asset, package, Unity version or dedicated Gemini component/test was changed.

## Artifact and fresh verification

- APK: `Builds/M4b2_ReleaseLike_PreAudio_20261111/ScrapToSkyline.apk`
- **26,328,218 bytes**, 25.11 MiB; SHA-256 `77956735cc622c17a3695310e941858d131f167a70d081fa038bc283e74cd778`.
- Unity 6000.6.7f1; existing Android_ReleaseLike profile; IL2CPP/ARM64/ETC2; Development, profiler attachment and script debugging disabled. The APK manifest has no debuggable-application flag. Existing local app identity/signing remain unchanged; no production release or publication occurred.
- Unity BuildReport succeeded and process exit is 0. ZIP CRC/unique entries, v2 signature, manifest identity and ARM64 ABI checks pass. Packaged IL2CPP library and metadata exactly match this build's inputs.
- All **16 M4 save field names** survive in the packaged metadata: revision; bench/cargo/Continue; all Awning/Pavilion fields; run ID; first-clear; unlocks/accent; completion phase. Generated code includes preparation, serialized writer, preserving reset, retry and replay paths. These are static stripping/code-generation checks; runtime serialization on a phone is **NOT RUN**.
- All **235** authored source/assets/settings/package files still match the 62/62 EditMode and 48/48 PlayMode tested source after preservation. Build-restored files: none. Existing source-bound suites are reused unchanged; no fresh full-suite result is claimed for packaging-only work.

Receipt: `Docs/Verification/m4b2-release-like-20261111.json`. Logs/signature/manifest/source snapshots: `Logs/m4b2-release-like-20261111/`. The generated-code evidence is copied into that evidence folder so later builds need not preserve mutable build intermediates.

## Gemini progress and remaining work

Unlike the earlier empty-directory inspection, this turn found actual music/haptics controllers, platform driver, coordinator and tests starting to appear in `game-m4a-audio`. The inspected state had no completed handoff or passing dedicated-test evidence. It remains Gemini-owned work in progress, not an imported finished patch. No files in that checkout were changed and no audio implementation was duplicated. Final hookup remains pending its completed patch.

A fresh ADB check again found **zero connected phones**. Neither this candidate's launch nor runtime serialization/process-kill/lifecycle/audio/vibration was physically tested here. FPS/frame-time, Android PSS, thermals, cold startup and save latency are **NOT MEASURED**. Development and release-like APK size measurements do not establish a speed improvement.

The owner's manual prototype acceptance and continuation approval stay recorded without another approval request. Final M4b.3 completion still needs actual audio integration/test evidence and separately recorded applicable device evidence; the pre-audio package alone does not close it. See `Docs/M4B2_DEVICE_ACCEPTANCE.md`. No M5 recruitment, dependency update, push, merge or publication occurred.
