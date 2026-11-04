# Android preliminary and physical-device testing

4 November M2a update: use [M2A_DEVICE_ACCEPTANCE.md](M2A_DEVICE_ACCEPTANCE.md) and the current `Docs/Verification/m2a-android-apk.json` receipt for the built development APK from `c12b7ad`. Build/packaging checks passed; device count is zero and all physical cases remain NOT RUN. [M2A_REVIEW.md](M2A_REVIEW.md) records open findings. The earlier general plan below remains historical context; Android modules are installed and no new installation is needed for this build.

3 November 2026. Supplements the existing [TESTING_GUIDE.md](../TESTING_GUIDE.md); its case IDs and acceptance gates remain authoritative. No physical phones or emulator instance have been confirmed. No device results are claimed.

## Preliminary checks now

1. Import/compile with Unity 6000.6.7f1. Run the PlayMode bootstrap smoke test and inspect the Console/log. Use a portrait Game view for preliminary framing; this is an Editor check.
2. Build a development IL2CPP/ARM64 APK after the editor-matched Android modules finish installing. Record exact editor/package/SDK/NDK/JDK versions, configuration, artifact hash/size and build log. A successful build proves packaging, not installation or gameplay.
3. If an Android emulator is later available, record host/virtualization, emulator version, Android/API, image ABI, GPU mode and resolution. Attempt installation only if the guest can execute the APK's **arm64-v8a** native libraries. Do not assume an ordinary x86_64 image can run ARM64. Do not add a shipping x86 build to bypass that limitation.
4. Best-effort emulator observations: package install/launch, bootstrap log marker `STS_SMOKE_YARD_READY`, portrait layout, preliminary Back/Home/resume and offline launch. Later repeat appropriate GAME/SAVE/UX cases as features exist. Record unsupported ABI/GPU/launch failures as inconclusive emulator limitations and investigate separately from game defects.

Unity's 6.6 documentation explicitly says Android emulators are unsupported. Emulator results are supplementary and cannot establish touch feel, physical compatibility, memory budgets, thermal behaviour or the M1a phone gate. Its current graphics floor is OpenGL ES 3.1, despite the older architecture's generic OpenGLES3 wording. Keep the approved OpenGLES3 API selection and report the engine's 3.1 device requirement. [Unity Android compatibility](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/introducing/requirements-and-compatibility)

Emulator/Android Studio installation, system-image acquisition and virtualization/OS changes have not been requested by this plan. Inspect any existing installation first; obtain approval for additional dependencies if needed. Do not change Windows security or virtualization settings automatically.

## Physical-device gate when phones become available

- Owner identifies an available lower-end ARM64 3–4 GB phone and a mid-range phone. Record model, Android/API, RAM/GPU, OpenGL ES support, display/refresh rate and navigation mode. These roles are planned, not assigned devices.
- Owner enables developer options/USB debugging directly if needed and accepts the device's trust prompt. Discover authorized devices with the bundled ADB; keep private serials out of Git/public reports.
- M1a: install the development APK on one named compatible phone; cold-start it, confirm the rendered yard, portrait orientation and bootstrap marker. Record expected/actual result and logs. Only then can the physical smoke gate pass.
- M1b onward: actual touch/pointer/focus/cart checks. M2b: both slot parities, fault injection and process-kill transaction boundaries. M3: full ordered yard/replay/accent/settings. M4b: both phones and the guide's required warmed, thermal, replay, memory and startup checks. No feature's case passes before that feature exists.
- Use retained-data updates with the same development app ID/signing identity for save tests. Uninstall/reset/corruption runs require disposable fixtures and explicit scope; never use a participant's only save.

Run records follow TESTING_GUIDE §3. Keep Editor, emulator, Android development, Android release-like and physical-device evidence distinct. Physical-device availability remains an explicit blocker; preliminary tests do not waive it. Production app identity, OS backup/transfer policy and later public-testing/privacy gates remain separate decisions.
