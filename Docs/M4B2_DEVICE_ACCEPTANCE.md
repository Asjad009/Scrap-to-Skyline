# Current integrated build pointers

Use `Builds/M4_Integrated_Development_20261111/` for diagnostics and `Builds/M4_Integrated_ReleaseLike_20261111/` for release-like device records. Both include save safeguards and the completed Gemini hookup. See `Docs/M4_SAVE_AUDIO_INTEGRATION_2026-11-11.md` for exact hashes. Existing manual prototype approval stays accepted; the fields below remain unmeasured until actually recorded. Earlier pre-audio pointers below are historical.

# M4b.2 named-device evidence sheet

The owner already reported manual testing passed and approved continuation. That acceptance remains recorded. This sheet captures missing named-device/build/profile details for the new save-integrated M4 candidate; it does not request approval again.

Release-like pre-audio candidate is now separately available under `Builds/M4b2_ReleaseLike_PreAudio_20261111/`; receipt `Docs/Verification/m4b2-release-like-20261111.json`. It has not been launched on a phone; final audio integration still requires a rebuild.

Build identity and earlier Development limitations: `Docs/Verification/m4b2-candidate-build-20261111.json`. Music/haptics hookup is now integrated; use the final integrated build receipts above. The current Development/profiler candidate is for diagnostics; release-like acceptance needs a separately bound release-like build after final integration. No phone was connected during this host run.

## Record per device and build

| Field | Lower-end phone | Mid-range phone |
|---|---|---|
| Model, RAM, SoC/GPU | Not supplied | Not supplied |
| Android/OEM version, refresh rate | Not supplied | Not supplied |
| APK SHA-256/configuration | Record actual installed APK | Record actual installed APK |
| Install/update and retained-data origin | Not recorded | Not recorded |
| Date, tester, starting battery, ambient conditions | Not recorded | Not recorded |
| Actual graphics/settings and offline state | Not recorded | Not recorded |

## Functional and lifecycle records

Record Pass/Fail/Not run with steps, actual result, timestamp and trace/video where available. Do not infer a physical result from an Editor test.

| Case | Required observation | New candidate result |
|---|---|---|
| Launch and portrait UI | Bootstrap to yard; touch movement/camera; safe area; pause/settings; input release on interruption | NOT RUN |
| Three-job loop | Bench 6 wood; separate Continue; Awning 8 wood + 4 metal; shortcut; Pavilion 8 wood + 12 metal over multiple loads | NOT RUN |
| Cargo and recovery | Capacity 12; metal/excess wood retained; unusable-load return; repeated taps; failed-delivery retry retains later cargo | NOT RUN |
| Durable delivery | Interrupt before/after displayed committed delivery; relaunch and compare cargo/progress; no duplicated deposit/reward | NOT RUN |
| Save recovery | Controlled disposable-data cases: corrupt slot/both invalid/newer schema, recovery lock, retry, archive-preserving reset and backup recovery | NOT RUN |
| Completion and replay | First-clear once; accent/settings survive reload and replay; fresh run; correct gate reset | NOT RUN |
| Offline/lifecycle | Airplane mode; Home/resume; lock/unlock; cold restart; held input interrupted; repeated yard replays; no crash/ANR | NOT RUN |
| Music and haptics | Toggle/reload/playback lifecycle and actual vibration on supported phone | EDITOR LOGIC PASSED; PHYSICAL NOT RUN |

Use disposable test saves for destructive fault injection; retain original saves and recovery files. Record the specific interruption boundary and actual storage-fault method. Desktop fault injection is not a phone process-kill measurement.

## Measurements from the existing testing guide

| Check | Existing target/protocol | Current measurement |
|---|---|---|
| Warmed active play | 10-minute replay, 30 fps target, p95 frame interval <=33.3 ms; record p50/p95/sample count/source, stutters and refresh rate | NOT MEASURED |
| Memory | Android app PSS aim <300 MB; report raw kB and conversion, sampled checkpoints/peak, all relevant app processes | NOT MEASURED |
| Thermal and repeatability | 20-minute thermal run and 20 confirmed replays; compare equivalent-state memory/frame/pool trends | NOT MEASURED |
| Cold startup | Three retained-data cold-process launches, each plus median/max; first interactive yard aim <5 seconds | NOT MEASURED |
| Render workload | Aim <=100 draw calls and <=100k visible triangles at representative/worst states | NOT MEASURED |
| Save responsiveness | Record preparation time, disk-commit and displayed-publication timing separately, including slow/failing storage | NOT MEASURED |
| Reliability | Record actual run duration, crash/ANR/progression faults and any lost displayed committed delivery | NOT MEASURED |

Definitions, precision and capture method follow `TESTING_GUIDE.md` sections 7-9. Development measurements are diagnostic and include profiling overhead. No FPS, PSS, thermal, startup or save-latency pass is claimed until recorded on the named phone with a known APK.

M4b.3 remains pending final audio integration, actual source/APK identity and applicable device records. This task does not recruit testers, publish a build or start M5.
