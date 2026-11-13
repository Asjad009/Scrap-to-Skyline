# M2b physical Android acceptance — pending

No device was attached in the 11 November 2026 host ADB query. No installation, touch/visual check, process-kill result, FPS, memory, temperature or save-latency measurement is claimed. Use the current source-bound APK receipt in `Docs/Verification/m2b-review-20261111.json`; historical APKs are preserved separately.

## Preparation and identity

Use the existing Editor-matched SDK at `C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK`. Do not install tools. Query `platform-tools/adb.exe devices -l`; require status `device`, not `unauthorized` or `offline`. Record serial, model (`adb -s SERIAL shell getprop ro.product.model`), manufacturer, Android release/API, ABI, display resolution/density and test time. Verify ARM64 and API 26 or newer. Record the exact installed APK SHA-256 and source receipt.

Preserve existing development-app save files before testing. For this debuggable package, inspect with `adb -s SERIAL shell run-as com.asjad.scraptoskyline.dev ls files/Yard001` and capture each existing slot/staging/quarantine file with `adb -s SERIAL exec-out run-as com.asjad.scraptoskyline.dev cat files/Yard001/bench-0.json` (repeat for each filename). Save binary output without shell text re-encoding. Do not clear app data. If installation would downgrade/replace a different app or existing data cannot be preserved, resolve that explicitly first.

Install the verified development APK with `adb -s SERIAL install -r PATH_TO_APK`. Launch using `adb -s SERIAL shell monkey -p com.asjad.scraptoskyline.dev -c android.intent.category.LAUNCHER 1`. Record install/launch outcome and logcat; do not infer acceptance from build or install success.

## Required route and recorded observations

Each row is **NOT RUN**. Record actual starting slots/revisions/cargo, action, resulting slots/revisions/cargo, screenshots/video/log paths and pass/fail per trial. Repeat interruption windows at least three times with fresh recorded starting states.

| Gate | Exact action and expected result |
|---|---|
| Cold/offline launch | Disable network through phone controls, cold-launch and traverse the yard. Movement, collection, bench and Continue work offline. Record device portrait/safe-area screenshots; no obscured controls/text. |
| Real touch | Drag/release joystick, use a second finger, touch UI while moving, pause/resume and press again. No stuck movement or stolen pointer; fresh press is required after focus loss. |
| Recipe and capacity | Collect 8 wood + 4 metal to capacity 12. Check full-cart feedback, supply refill and return-pad behavior. Deliver exactly 6 wood: bench completes, 2 wood + 4 metal remain, Continue is separate. |
| Kill before submission | Carry scrap and force-stop before pad dwell completes: `adb -s SERIAL shell am force-stop com.asjad.scraptoskyline.dev`. Relaunch. No unsubmitted delivery appears. Recent uncheckpointed pickups may roll back; record the actual rollback. |
| Kill during pending commit | Record screen video while entering the orange pad; force-stop during visible Saving state. Relaunch. Load a valid prior or completed snapshot; objective and cargo agree (one delivered wood equals one wood debit), no duplication or mixed state. Staging files alone are not committed. Record timing uncertainty if the window was missed. |
| Kill after displayed commit | Wait for the displayed committed delivery, immediately force-stop, relaunch. That delivery remains, cargo debit matches, excess/metal remain. Repeat for sixth wood/completed bench before Continue. |
| Pending pad exit | Leave the orange pad during Saving. The submitted transfer may finish exactly once; no additional wood leaves while outside. Re-entry requires dwell and resumes normally. |
| Pending mutations | During Saving, cross a supply and the return pad. Collection/return cannot mutate the candidate. After resolution, ordinary collection/return work again. |
| Pause/background | Home/app switch/lock during pickup, dwell and pending deposit; return and explicitly resume. No stuck lock, stale held gesture, duplicate transfer or lost displayed delivery. Verify pause checkpoint when no deposit is pending. Android may terminate without any lifecycle callback. |
| Destroy/relaunch | Force-stop while a checkpoint/deposit is pending, then cold-launch repeatedly. Recovery uses the highest valid compatible committed revision. No hidden queue creates extra deliveries. |
| Continue | With completed bench and excess/metal cargo, tap Continue repeatedly, then kill/relaunch before, during and after its commit. Completion remains; cargo is cleared only by committed Continue; reload does not offer a second transition. |
| Compatible-slot recovery | Preserve originals, deliberately damage the newer slot in this test app, relaunch and confirm older compatible state. Restore originals afterward. Never perform fault injection on another app/package. |
| Both invalid / newer schema | Preserve originals, use test-only corrupt/newer-schema fixtures and launch. Cargo is blocked; Retry preserves bytes. First Reset tap only asks confirmation; second archives slots/staging to unique `.corrupt` names. Newer schema must never be silently overwritten. Retry after restoring supported files resumes. |
| Save latency | Measure the displayed pending interval using timestamped screen capture and/or attached Unity Profiler on this named device; report sample count, range, median/tail and method. Screen-frame intervals bound UI-visible latency and are not direct disk-flush timing. Record stalls; do not weaken atomicity to hide them. |
| Stability/performance | Run the full pickup/delivery/return route repeatedly. Capture actual frame pacing/FPS, PSS and thermal evidence if measured; otherwise retain NOT MEASURED. APK size and Editor memory messages are not device memory evidence. |

M2b acceptance remains pending until physical lifecycle/process-kill/touch evidence is recorded and failures are resolved. This checklist does not authorize M3 work or publishing.
