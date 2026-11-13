# Performance report

4 November M2a packaging update: development APK from source `c12b7ad` is **49,719,100 bytes (47.42 MiB)**, below the existing compressed 100 MB prototype target. Receipt: `Docs/Verification/m2a-android-apk.json`. This is the only new measured performance-related value: no FPS, frame pacing, PSS, GC or thermal measurement was taken. Device checklist/methods: `Docs/M2A_DEVICE_ACCEPTANCE.md`. No attached phone was listed by ADB. Development/profiler overhead is enabled; release-like performance acceptance remains pending.

Historical movement checkpoint, 4 November: Editor-only movement/camera blockout was functionally tested without frame-time, PSS, GC or device profiling. Its then-current APK was the earlier M1a artifact. The newer M2a package measurement is recorded above and in the table below.

3 November 2026. **Runtime profiling not started.** The runtime frame-rate setting is a 30 fps target, not measured performance. TESTING_GUIDE §§8–9 controls budgets and profiling methods.

| Environment | Result |
|---|---|
| Unity Editor | Import/compile activity only; no gameplay frame/memory profile. |
| Android development build | No profile. |
| Android release-like build | No profile. |
| Emulator | No run; would be preliminary compatibility only. |
| Physical Android | No confirmed devices or measurements. |
| Artifact size only | Current M2a compressed development APK: 49,719,100 bytes (47.42 MiB), actual file measured. Earlier empty-yard M1a snapshot: 35,715,573 bytes (34.06 MiB), separately archived. This difference is a workload/build comparison, not an optimization claim. |

No FPS, CPU/GPU timing, PSS, draw-call/triangle, GC, startup, build-size improvement or thermal claim is made. Capture separate evidence for each build/device when the workload exists.
