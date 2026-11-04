# Performance report

4 November: Editor-only movement/camera blockout added and functionally tested. No frame-time, PSS, GC or device profile performed for this workload. The measured APK size below belongs to the earlier M1a artifact and excludes these new scene/runtime changes.

3 November 2026. **Runtime profiling not started.** The runtime frame-rate setting is a 30 fps target, not measured performance. TESTING_GUIDE §§8–9 controls budgets and profiling methods.

| Environment | Result |
|---|---|
| Unity Editor | Import/compile activity only; no gameplay frame/memory profile. |
| Android development build | No profile. |
| Android release-like build | No profile. |
| Emulator | No run; would be preliminary compatibility only. |
| Physical Android | No confirmed devices or measurements. |
| Artifact size only | Compressed development smoke APK: 35,715,573 bytes (34.06 MiB), verified from the actual file. This empty-yard build is not the final gameplay/art workload. Hash/evidence in BUILD_REPORT.md. |

No FPS, CPU/GPU timing, PSS, draw-call/triangle, GC, startup, build-size improvement or thermal claim is made. Capture separate evidence for each build/device when the workload exists.
