# M2a Android device acceptance checklist

Source update, 4 November 2026: M2A-007–009 are fixed and Editor verified (14 EditMode/13 PlayMode passes; `Docs/Verification/m2a-p2-fixes.json`). **The existing APK still comes from c12b7ad and excludes the fixes. Rebuild the APK and record its new source/hash before using this checklist to accept the corrected behavior.** No physical row has been run or passed.

Prepared 4 November 2026 for source commit `c12b7ad5b108562e24e6a051e8843d0942b73972` on `m2a-inventory-collection`. **No physical-device test has been run or passed.** Every device case below starts as NOT RUN. A successful APK build is packaging evidence only.

## Select the artifact and record the phone

Use `Builds/Android_Development/ScrapToSkyline.apk`; verify its SHA-256 against `Docs/Verification/m2a-android-apk.json` before installation. The receipt identifies the exact source, signature, permissions and build result. The old M1a APK is separately archived at `Builds/M1a_31d8e08/ScrapToSkyline.apk` and must not be used for M2a acceptance.

Required compatibility for this build: ARM64 Android device, Android API 26 or later and OpenGL ES 3.1 support. Record model, Android/API, RAM, GPU, display resolution/refresh rate, navigation mode, battery/charging/network state, tester, local time and artifact hash. Keep private device serials out of committed reports. Prefer the planned lower-end 3–4 GB phone and a mid-range phone when available; do not infer either exists.

The owner enables USB debugging and accepts the phone's trust prompt if needed. Use the bundled ADB. Installation with `-r` retains existing app data when signing identities match. If signature/version incompatibility occurs, record it; do not automatically uninstall or clear data. [Android ADB instructions](https://developer.android.com/tools/adb).

Run these PowerShell commands only when an authorized phone is attached; replace the device ID with the chosen entry from `adb devices -l`:

```powershell
$adb = 'C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe'
$apk = 'C:\Users\adf11\Downloads\game\Builds\Android_Development\ScrapToSkyline.apk'
$deviceId = 'REPLACE_WITH_AUTHORIZED_DEVICE_ID'
$package = 'com.asjad.scraptoskyline.dev'
& $adb devices -l
Get-FileHash -LiteralPath $apk -Algorithm SHA256
& $adb -s $deviceId install -r $apk
```

Open Scrap to Skyline from the launcher. Record the installation result and take a photograph/screen recording of the actual yard. Do not substitute the launcher/activity start time for time until movement becomes interactive.

## Route and functional checks

Screen directions below assume the fixed portrait camera. Wood is at yard x=-5,z=6 (left/back); metal at x=5,z=6 (right/back); the round return pad is at x=0,z=-7.5 (front/center). Start a new process for a controlled empty-cart test; no inventory persistence is implemented in M2a. Home/resume is a separate retained-process test.

For every row record PASS / FAIL / BLOCKED, actual behavior, duration/repeats, screenshot/video/log location and bug ID. Leave unexecuted rows NOT RUN.

| ID | Area / steps | Expected behavior and evidence | Initial status |
|---|---|---|---|
| DEV-01 | App launch: install, open once; then cold-process launch three times with app data retained. Separately try a launch without network connectivity. | Yard appears in portrait without black/pink screen, crash or ANR; a new touch moves the worker. Log includes `STS_SMOKE_YARD_READY`. Record each interactive startup time; <5 s is the existing target, not an observed result. | NOT RUN |
| DEV-02 | Worker movement: drag in four directions and diagonals, release, reverse; traverse all four walls/corners empty and with a full cart. | Screen-relative motion; release stops promptly; worker/cart cannot leave the yard or stay stuck at a wall. Reach both supplies and return pad by walking, without test teleportation. | NOT RUN |
| DEV-03 | Joystick touch: start in the lower 65% of the screen inside the safe area; perform at least ten start/drag/release gestures. Add a second finger during a drag; release the owning finger. Tap Pause separately. | New touches respond consistently; no stuck movement or second-touch ownership theft. UI taps do not move the worker. A previously held finger must lift and begin again after cancellation/resume. Record perceived lag and actual failures; no fabricated latency number. | NOT RUN |
| DEV-04 | Camera framing: walk to every corner, both supplies and pad with 0 and 12 stack visuals; inspect notch/system-gesture edges and temporary device rotation. | Fixed angle/zoom follows smoothly; full worker/cart/stack stays readable and inside frame; app remains portrait and Pause/Resume remain usable within the safe area. Record actual aspect/refresh rate. | NOT RUN |
| DEV-05 | Wood collection: from empty, walk across the left/back supply and approach all six token slots from different sides. | All six wood tokens are visibly readable above the supply base, disappear once when collected, increase the stack, and leave the supply reachable without blocking movement. Photograph visibility of all slots. | NOT RUN |
| DEV-06 | Metal collection: return/empty first; repeat on right/back supply, then test a mixed route. | Metal pickups collect once and add to the bounded stack. Record left/right supply identity explicitly: current primitives/HUD do not expose numeric per-material counts, so do not claim direct phone verification of authoritative wood/metal totals from stack size alone. | NOT RUN |
| DEV-07 | Capacity 12: fill through repeated supply sweeps; count stack visuals or inspect a recorded image; remain by replenished tokens and attempt additional collection. | Stack stops at 12; extra tokens remain; log reports full-cart rejection. After return, collection works again. Existing Editor tests establish logical capacity; phone evidence here is stack/rejection behavior. | NOT RUN |
| DEV-08 | Full-cart feedback: while full, hold near an available token for several seconds; move away and return. | Diagnostic `STS_CART_FULL` logs are throttled to at most one per 0.75 s, not every 0.05 s scan. A reusable visible banner must show “Cart full (12/12) / Unload at the return pad.” for about two seconds, expire while paused, and dismiss after returning cargo. Record diagnostic and player-facing results separately. | NOT RUN |
| DEV-09 | Return pad: walk a full mixed cart into the front/center pad, stand there, leave, collect again and re-enter. Repeat three times. | First entry clears the full stack free of charge, `STS_RETURN_COMPLETE` is logged, repeated standing does not repeatedly grant anything, and leaving/re-entering clears a new load. There is no currency system to award credit. | NOT RUN |
| DEV-10 | Supply replenishment: collect a supply while below capacity, move away, wait about 2 s of unpaused gameplay and return. Repeat at least ten collect/return cycles across both supplies. | Tokens become available again; no permanently empty source or increasing visible duplicates. The Editor-verified pool bound is six per supply; do not claim direct on-phone pool-identity measurement from visual inspection alone. | NOT RUN |
| DEV-11 | Pause/resume: pause while moving, while full, and with refill pending; wait 5 s; resume with a fresh gesture. Background via Home for 30 s and return; separately lock/unlock if appropriate. | Movement and scaled-time replenishment stop while paused; Resume works; no old held gesture is reused, duplicated cargo or exception. Returning from focus loss shows the pause overlay. Fresh input restarts control. Process-kill persistence is out of scope. | NOT RUN |
| DEV-12 | Scene stability: use the complete wood → metal → full → return route for ten minutes and at least twenty return cycles; include pause/background transitions. | No crash, ANR, missing components, disappearing yard, stuck input, duplicate stacks or unrecoverable empty supplies. Save errors/exceptions and the exact last action. This is M2a cycling, not twenty completed-yard replays (jobs/replay do not exist yet). | NOT RUN |
| DEV-13 | FPS/frame pacing: warm up for roughly 2 min; capture 10 min on a fixed route; do a separate 20 min thermal repeat. Keep pause/loading/background spans labeled. | Target 30 fps, active-play p95 frame interval ≤33.3 ms. Report sample count, p50/p95/max, duration, device refresh rate and measurement source; keep startup/transition spikes separately. No measurement means NOT MEASURED. Development-build diagnostics are preliminary, not release-like acceptance. | NOT RUN / NOT MEASURED |
| DEV-14 | Memory/performance: sample idle, dense collection/full stack, post-return, background/resume and the thermal repeat. Observe stalls and allocation/GC spikes while cycling. | Existing aim: Android app PSS <300 MB. Preserve raw kB plus conversion and sample times; report observed peak only. Compare equivalent checkpoints to investigate growth. Unity managed heap is not Android PSS. | NOT RUN / NOT MEASURED |

## Capture evidence without inventing instrumentation

This build has Development and Autoconnect Profiler enabled; deep profiling and script debugging are disabled. In the Unity Profiler, select the actual Android player, verify the target device rather than Editor, capture CPU/render/GC diagnostic segments and save captures. Follow [Unity's Android profiling procedure](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/testing-and-debugging/profile-on-an-android-device). Profiler overhead and full-cart Debug.Log traffic can affect timing. Use separately labeled diagnostic and low-overhead measurement runs; a CPU-work duration or the configured 30 fps is not proof of presented frame pacing. If no reliable frame-interval capture is available, leave that gate unmeasured instead of inferring FPS from impressions or an unrelated Android window statistic.

For logs and memory, after launch obtain the current app PID and restrict log capture to that process. Restart capture after any process restart. Ctrl+C ends the live log command; it does not clear existing device logs.

```powershell
$appPid = (& $adb -s $deviceId shell pidof -s $package).Trim()
& $adb -s $deviceId logcat --pid=$appPid -v threadtime > .\Logs\m2a-device-logcat.txt
& $adb -s $deviceId shell dumpsys meminfo $package > .\Logs\m2a-device-meminfo.txt
```

Use unique local filenames for each phone/run/checkpoint. Inspect `STS_SMOKE_YARD_READY`, `STS_CART_FULL`, `STS_RETURN_COMPLETE`, exceptions and fatal errors. Preserve log timestamps to judge feedback throttling. `dumpsys meminfo` reports Android process memory/PSS; interpretation varies by Android version. [Android memory diagnostics](https://developer.android.com/tools/dumpsys).

## Acceptance record and stop conditions

Copy the case table for each named phone and attach actual observations. Record artifact hash/source, installation result, each case outcome, startup samples, frame/memory capture method and values, test duration, known/new defects and retest references. Keep serials and raw personal-device logs local/redacted.

Stop and record a blocker on crash/ANR, stuck input, unreachable supplies/pad, capacity/duplication failure, permanent supply depletion or severe repeated stutter. Do not expand to bench jobs, saves, recipes, rewards or M2b. Known review findings are in `Docs/M2A_REVIEW.md`; a successful build or diagnostic-log check does not close them.

Current acceptance disposition: **PENDING**. No phone installation, launch, touch, route, FPS, PSS, pause/resume or thermal result has been produced. The release-like configuration has not been rebuilt or device-tested by this task.
