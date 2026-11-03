# Scrap to Skyline — Testing and optimization guide

Version 0.2 · 3 November 2026 · Phase 6 complete for review; approval pending

## 1. Authority, scope and current evidence

This expands the existing v0.1 `TESTING_GUIDE.md` inside `Scrap_to_Skyline_Design_v1.zip`. This root file is the working testing guide; the ZIP remains the unchanged historical delivery. It preserves the existing cases and device/study gates, refining storage cases to match approved root `TECHNICAL_ARCHITECTURE.md` v0.2. It is not another architecture, asset inventory or roadmap.

The owner's latest “ok” approves Phase 5 and authorizes Phase 6 planning only. Sources: approved GDD in the archive; root architecture (persistence, interactions, UI, analytics, performance and test matrix); `PROJECT_SETUP_BLUEPRINT.md` (platform/settings/assemblies); approved `DEVELOPMENT_ROADMAP.md` (M0–M10 and stage gates); approved `ASSET_PRODUCTION_PLAN.md` (production handoffs and inventory IDs).

**All test cases are Planned / Not run.** No Unity project, test code, packages, APK, device connection, profiling session or game test has been created or executed. Document checks do not establish gameplay correctness. All prior files remain unchanged. No implementation is authorized by approval of this guide; Phases 7 and 8 remain separate approval gates.

P0 coverage is the approved offline portrait yard: cart capacity 12; bench 6 wood; awning 8 wood + 4 metal; pavilion 8 wood + 12 metal; free return, replenishing supplies, shortcut, replay, saved accent/settings and local events. P1 tests are conditional future coverage only; no wallet, shop, ad/analytics vendor or purchase system belongs in P0.

## 2. Test layers, owners and execution order

| Layer | Purpose / technique | Owner and evidence | When |
|---|---|---|---|
| Domain / EditMode | Plain inventory, recipe/state transitions, reward identity and rejected commands; table-driven inputs and invariant sequences | Developer; named test results and failure inputs | With M2–M3 features and relevant fixes |
| Storage / integration | Real codec and slot files in isolated test storage; deterministic injected failures at write/read/validation/publication boundaries | Developer; before/after files, revisions and outcomes | M2b onward; serialization also checked in IL2CPP |
| PlayMode | Input ownership, query masks/pools, pads, scene binding, overlays, presenters and unload cleanup | Developer; reproducible fixture/run output | M1b onward as scene features arrive |
| Physical Android | Actual IL2CPP/ARM64 touch, graphics, audio, lifecycle, save survival, cold launches and update compatibility | Developer/tester; device/build record and observations/traces | Early M1a smoke; M1b/M2b checks; M4b and later gates |
| Observed players | Uncoached comprehension, route decisions and voluntary continuation | Independent participants; neutral observation records | M5, then targeted M6 retest |
| Later services / cohorts | Conditional economy, consent/provider faults and event reconciliation | Developer plus owner-approved data/service setup | M7–M8 after Phase 7 decisions |

Run in order: validate content/dependencies → relevant domain/storage checks → scene interaction → ARM64 smoke → real-device regression/profile → stage report. Fix basic failures before spending time on a long profile. Write meaningful tests for invariants, transactional outcomes and regressions; do not create one test per configured constant or assert implementation steps. UI screenshots do not prove logical/save correctness.

Use the pinned editor's compatible Unity Test Framework when future setup is authorized; no new testing dependency is selected now. Verify actual supported APIs against that installed version before test authoring. Keep Core free from Unity and game references. A theme-neutral test objective proves reuse without building a second game. Test-only fault controls/fixtures must not ship in ordinary player builds.

## 3. Repeatable setup and result records

Use isolated development app data/test fixtures, never a participant's only save. Before corrupting files, simulating low storage or testing schema changes, copy the fixture and preserve the original. Simulate failures through the storage seam first; do not fill or damage a personal phone's storage. Test process termination on a designated test installation. Reinstall/uninstall tests use disposable data and are distinguished from preserving an update.

Each run records:

`Run ID | Case IDs | UTC time | Build/version/hash | Config/schema version | Editor/packages/toolchain | Profile (Development/ReleaseLike) | Device ID/model/SoC/GPU/RAM | Android/API | Resolution/aspect/refresh rate | Navigation/font/display settings | Battery/charging/thermal conditions | Starting fixture/revision | Steps | Expected | Actual | Pass/Fail/Blocked/Not run | Evidence/bug link | Tester`

Do not include private device identifiers or participant personal details in public reports. Use local labels for participants/phones. Preserve failing snapshots/logs privately with a controlled retention decision; diagnostic output may contain device paths or data. Exact owner app identity and tooling are future prerequisites, not invented in this plan.

Case tables specify minimum scenarios. Execute a case as soon as its dependency exists; do not postpone all verification to M4b. Reuse a small fixture set: clean yard, partly filled inventory/recipe, pre-final delivery, completed job awaiting Continue, awning complete, yard complete/owned accent and replayed yard. P1 adds wallet/offer fixtures later. Fixture IDs use the existing content IDs rather than new gameplay IDs.

## 4. Gameplay, input and state cases

Layers: **D** domain/EditMode, **P** PlayMode/integration, **A** physical Android. A case listing multiple layers needs the relevant proofs; a mock is not device evidence.

| Case | Scenario / action | Expected outcome | Layer / first gate |
|---|---|---|---|
| GAME-01 | Touch joystick, drag in each screen direction, release; repeat with editor mouse | Camera-relative ground movement; release stops with approved ease-out; bounds respected | P/A · M1b |
| GAME-02 | Press HUD/overlay UI while touching/dragging; add/remove second finger | UI owns its input; only one gameplay pointer; no jump, stolen pointer or unwanted cart movement | P/A · M1b/M3b |
| GAME-03 | Background/lock/focus loss while holding movement; resume, then touch again | Input/dwell cleared; no old touch resumes motion; gameplay clocks paused appropriately | P/A · M1b |
| GAME-04 | Traverse corners, all supplies/pads and open/closed gate with empty/full cart | Whole worker/cart footprint fits approved paths; no clipping, hiding or irrecoverable stuck position | P/A · M1b/M3a |
| GAME-05 | Inventory at 11/12 receives multiple candidates in one scan; same token encountered twice | At most one added; token collected once; count/stack agree; no negative/overflow state | D/P · M2a |
| GAME-06 | Exercise add/remove/return sequences, zero/invalid quantities and supported integer bounds | Capacity/nonnegative invariants hold; invalid command changes nothing; visuals never decide counts | D · M2a |
| GAME-07 | Scanner/pool at maximum density and query-buffer saturation | Bounded pool; deterministic candidate ordering; saturation is reported in development, not silent loss/duplication | P/A · M2a/M4b |
| GAME-08 | Full mixed cart contains unusable material; return all; collect required material again | Free reachable recovery; no currency/credit from collecting/returning; supplies replenish | D/P/A · M2a |
| GAME-09 | Enter pad briefly, dwell, depart and re-enter; include in-flight write | Starting dwell/cadence follows tuning; exit cancels unstarted work; submitted transfer resolves once; exact progress resumes | D/P/A · M2b |
| GAME-10 | Wrong material, excess cargo, already filled recipe or inactive pad | Only outstanding matching quantities accepted; rejected/wrong/excess items remain; no alternate job advances | D/P · M2b/M3a |
| GAME-11 | Complete first yard normally with varied collection order | Bench → awning → pavilion; exact recipes; pavilion requires ≥2 loads at capacity 12; all jobs possible offline | D/P/A · M3a |
| GAME-12 | Complete awning, leave during opening, reload before/after gate animation ends | Gate ultimately opens/traversable; collider only clears when visually safe; reload derives final pose from job state | P/A · M3a |
| GAME-13 | Measure same route before/after awning using consistent endpoints | Shortcut reduces travel; supplies/return remain reachable after all builds; no resource required only behind its own prerequisite | P/A · M3a |
| GAME-14 | Repeated completion/Continue taps; callback repetition; stale previous-run command | One valid claim/transition; current run unchanged by stale commands; UI cannot directly grant progression | D/P/A · M3b |
| GAME-15 | Yard complete → confirm/cancel replay; select accent, quit/reload | Cancel preserves yard; confirm creates fresh run; first-clears/unlocks/settings/owned accent persist; no duplicate permanent grant | D/P/A · M3b |
| GAME-16 | Back/pause/settings from Playing/JobComplete/YardComplete; repeated scene reload | Back closes correct top view; prior state restored; no duplicate root/subscription; gameplay frozen under blocking overlays | P/A · M3b |
| GAME-17 | Interrupt build motion/feedback; load partially/fully built structures | Exact logical recipe progress and final poses shown; animation callbacks cannot award or block a claim | P/A · M3b/M4a |
| GAME-18 | Missing/duplicate IDs, invalid supplies, ambiguous pad volumes or unsafe saved position | Useful validation/recovery; no silent invalid play; unsafe position uses safe spawn retaining valid cargo/progression | D/P · M3b/M4a |
| GAME-19 | Load neutral objective using shared assemblies without game assembly | Shared contracts work without restoration types; no Studio→game reference edge | D/P · M3b |

Approved starting dwell 0.3s, cadence 0.12s, pickup radius 0.8 units and speed 4 units/s remain tuning hypotheses. Tests use elapsed-time tolerance appropriate to frame scheduling; they must detect incorrect behaviour without assuming sub-frame precision. Shipping tuning changes must remain within approved design authority and be recorded by config version.

## 5. Save/load, atomicity and recovery cases

The approved design alternates `slot_a.json`/`slot_b.json`, verifies schema/checksum/revision and publishes only after validation. Completion and its panel phase commit together; Continue is a **separate** transaction. The old archive's temporary-file replacement/combined-next-job design is not the expected result.

For interruption cases, compare the loaded logical snapshot against known complete pre/post candidates: inventory, deposits, job/phase, claims, first-clears, unlocks, selected accent and settings must agree as a whole. The result cannot be a hybrid. A fully valid newer slot may load after a kill even if the previous process had not displayed it; that is not a double grant. After displayed committed success, that committed transaction must survive ordinary tested termination/storage conditions.

| Case | Fault / scenario | Expected outcome | Layer / first gate |
|---|---|---|---|
| SAVE-01 | No files; then normal save/restart with partial inventory/deposit | Clean default state; later valid snapshot restores exact declared progress/settings | D/P/A · M2b |
| SAVE-02 | Two valid slots in either order, different revisions | Highest valid compatible revision selected; filename order never decides freshness | Storage · M2b |
| SAVE-03 | Truncate/corrupt inactive slot during write; previous slot valid | Previous valid complete revision survives; corrupt candidate is not published as success | Storage/A · M2b |
| SAVE-04 | Invalid checksum/length/JSON or invalid counts/IDs/recipe bounds in newest slot | Invalid candidate rejected; valid recoverable snapshot used with appropriate indication; no invalid progression | Storage · M2b |
| SAVE-05 | Both slots invalid or an unsupported newer schema encountered | Preserve files; explicit recovery/reset choice; no silent overwrite or downgrade past newer schema | Storage/P · M2b/M3b |
| SAVE-06 | Inject write/open/flush/readback failure or safe low-storage error | No displayed committed success or speculative model publication; useful retry/recovery; preserve usable snapshot | Storage/P/A · M2b |
| SAVE-07 | Kill before write, mid-write, after validation/before publication, after displayed success | Reload a complete valid pre/post transaction as applicable; displayed committed deliveries survive; no half inventory/objective update | Storage/A · M2b |
| SAVE-08 | Kill at last delivery, completion-panel display and before/after Continue | Persisted completed job/claim/panel remains coherent; Continue does not skip/double next job; unused cargo returns once | Storage/P/A · M2b/M3b |
| SAVE-09 | Pickup/settings/checkpoint attempts during a pending deposit | Deferred mutation/writer order prevents newer-state overwrite; bounded queue; movement remains usable | D/Storage/P/A · M2b |
| SAVE-10 | Exit pad, pause, replay request or scene change during pending transfer | Unstarted transfers canceled; submitted one resolves once; stale scene/run work cannot mutate new run | D/Storage/P/A · M2b/M3b |
| SAVE-11 | Abrupt kill after recent pickup or setting change before its checkpoint | Recent uncommitted state may roll back; no disappearance of required supply; committed delivery/claim does not roll back | Storage/A · M2b |
| SAVE-12 | Rapid repeated Continue/replay/claim commands and delayed callbacks | Idempotent transition/reward; run IDs reject stale work; no unbounded per-replay claim ledger | D/Storage/P · M3b |
| SAVE-13 | Reset active yard; cancel full reset; confirm full reset only in disposable fixture | Yard replay preserves permanent records/settings; canceled full reset changes nothing; explicit destructive reset scope communicated | D/P/A · M3b |
| SAVE-14 | Compatible app update using same app identity/signing, then load previous save | Valid compatible data/settings retained; migrations transform copies and are tested when schemas change | Storage/A · M4b, later M9 |
| SAVE-15 | Uninstall/reinstall disposable test app; contrast with in-place update | No promise of local-only recovery after uninstall; record platform backup behaviour separately, without assuming a cloud service | A · M4b/M9 |

Repeat each deterministic injected boundary under both slot parities. On Android, repeat critical commit/kill windows using recorded instrumented milestones rather than claiming a manual tap killed the process at an exact instruction. Test development fault hooks and the normal release-like path separately. Test ordinary quit/background, forced process stop and OS/lifecycle pressure as distinct conditions; one is not proof of all others. Do not simulate arbitrary power failure or promise hardware durability.

Disk failure after bytes have reached storage may leave a valid candidate despite an error response; preserve evidence and reconcile from valid revisions on reload/recovery. A retry must not duplicate completion/claim. Snapshot selection, newer-schema handling and UI recovery must be tested together. Never delete a failing fixture simply to make a test pass.

## 6. UI, accessibility, art and audio cases

| Case | Coverage / action | Expected outcome | First gate |
|---|---|---|---|
| UX-01 | HUD/pad label at every job, empty/full/mixed inventory and completed recipe | Remaining quantities clearly labelled, separate held total/capacity; wrong material not presented as deposited | M2b–M3b |
| UX-02 | Normal/pressed/disabled/selected states; fast taps; safe-area edges; largest supported font/display scale | Controls visible/reachable, text not clipped/overlapping; starting 48dp touch-target aim checked through Canvas scaling | M3b/M4b |
| UX-03 | Small/tall portrait screens, cutouts, gesture and button navigation; rotation/resize where OS permits | Intended portrait layout stable; crucial UI/joystick reachable; no cropped status/recovery button or accidental movement | M3b/M4b |
| UX-04 | Inspect without colour distinction, muted and reduced effects | Materials identifiable by shape/icon/text; objective, capacity, gate and unlock changes understandable visually | M4a/M4b |
| UX-05 | Complete/replay/accent/recovery dialogs; Android back and cancellation | Honest choice labels; persistent selected accent; no silent reset or trapped overlay; P0 has no monetization view | M3b/M4b |
| UX-06 | MOD-01/02 rig/cart at idle/walk/corners; all build stages from actual camera | Hands/feet/silhouette acceptable; no severe clipping, hidden worker, missing parts/materials or root-motion drift | M6 sample and final |
| UX-07 | Imported assets and scene variations, duplicate roots and unload/reload | References/.meta intact, provenance recorded, correct collision/query layers, no leftover views/subscribers/pools | M6 |
| AUDIO-01 | AUD-01–12 cues, rapid pickup/full-capacity loops and movement start/stop | Correct cue once per accepted event; no repeated full-cart spam, clipping, harsh stacking or loop clicks | M4a/M4b |
| AUDIO-02 | Independently mute/change sound/music/haptics; restart and replay | Preferences applied/preserved; Music/SFX/UI routing correct; unsupported haptics handled without errors | M4a/M4b |
| AUDIO-03 | Background/lock/resume, route audio through speaker and available headphones | No unintended continuing game loop in background; focus/device changes recover without duplicate audio or unwanted playback | M4b/M6 |
| AUDIO-04 | Reload completed job/owned accent; interrupted animation; optional music loop | No replayed reward chord/grant from load; music seamless and independent if included; optional music absence is not a P0 failure | M4b/M6 |

Art checks refer to the production inventory, not additional assets. Treat missing shaders/fonts/materials or unreadable counters as functional defects. Final art, fonts, music and effects trigger relevant Android memory/render/audio regression because their costs differ from proxies. No new rendering or sound middleware is prescribed.

## 7. Android compatibility matrix

| Device role | Planned coverage | Required evidence / status |
|---|---|---|
| L — lower-end physical ARM64 phone | 3–4GB RAM; available older/slower GPU; OpenGLES3 baseline | Model/SoC/GPU/RAM/Android/API TBD; full gameplay/save/lifecycle/profile at M4b and major gates |
| M — mid-range physical ARM64 phone | Different device/GPU or OEM where available; modern Android behaviour, cutout and gesture navigation | Exact model/OS TBD; full critical regression and profile; record differences from L |
| Coverage gaps | Actual minimum supported Android version, newer OS, small/tall screens, high refresh, tablet/window behaviours where claimed supported | Add available physical/remote testing later if needed; emulator for supplementary layout/API checks only; no fabricated device coverage |

Two phones are the minimum planned sample, not proof of all Android compatibility. Choose the actual phones before device claims. Proposed minimum API 26 remains subject to the approved editor/package/device validation; exact target API and store requirements are future configuration/release checks. If L/M do not cover the oldest claimed supported version, record a gap and arrange further validation before making that support claim. Do not silently raise minimum requirements or add Vulkan/32-bit/iOS support to pass QA.

For each selected phone cover fresh install, retained-data launch/update, offline/airplane mode, portrait safe area, default/larger supported text scale, available navigation modes, lock/unlock, Home/app switching, interruption while input is held and cold restart. Exercise a five-job-equivalent sequence by replaying the yard, then at least one full yard with an intentionally unusable load/return. Observe low-memory/background survival using supported safe tools; record OEM behaviour and actual available options.

Use Android_Development for diagnostics and Android_ReleaseLike IL2CPP/ARM64 for acceptance, both with the approved gameplay/config and no ordinary test assemblies. Record stripping/serialization results in release-like mode. A Development-only pass is insufficient for release. M1a needs an actual smoke APK; an Editor run, emulator frame rate or compile log cannot satisfy the physical-device requirement.

## 8. Performance and memory targets

Targets below carry forward the approved architecture; they are not benchmarks already achieved or platform guarantees. Record a miss as Fail/Blocked with a fix plan, or an explicit owner-reviewed exception where permitted by the roadmap. No benchmark threshold or device-support change may be hidden inside an optimization.

| Metric | Initial target | How to assess |
|---|---|---|
| Active-play frame pacing | Steady 30fps; p95 frame time ≤33.3ms after warm-up | 10-minute real-device replay; report p50/p95, sample count and frame-interval measurement source; record stutters/worst spikes separately |
| Memory | Aim <300MB Android app PSS | Sample at idle, dense play, completion/replay, background/resume and thermal run; report observed peak and conditions, not Unity heap as PSS |
| Render workload | Aim ≤100 draw calls and ≤100k visible triangles | Device/diagnostic rendering capture at representative and worst visible build/effect states; report CPU/GPU bottleneck too |
| Scrap/stack density | ≤80 active scrap entities; 12 stack visuals | Pool counters and stress fixture; no hidden unlimited effects/queues |
| Texture assets | Most 512–1024px; shared atlas/palette where useful | Imported dimensions/compression/material count plus device readability; not every UI icon must be 512px |
| Package size | Compressed prototype APK aim <100MB | Measure actual generated artifact; report installed size separately; later AAB-delivered size needs its own measurement |
| Cold startup | First interactive yard aim <5s on selected phone | Three retained-data cold-process launches; report each, median/max; first-ever install launch separately |
| Steady-state allocations | No recurring per-pickup/per-frame allocations in the hot loop after warm-up | Development trace links spikes to code; bounded save/log encoding reported separately; investigate GC stalls in release-like play |
| Repeated runs | No progressive leak or severe stutter over 20 confirmed yard replays and a 20-minute thermal run | Track app PSS, retained objects/subscriptions/pool counts and frame trend; compare equivalent states after warm-up |
| Reliability | No observed crash/ANR, progression blocker or loss of displayed committed delivery in required runs | Record duration/build/device and faults; passing finite runs is not a population crash-rate guarantee |

The architecture's 300MB aim is Android **PSS**, not managed allocated memory, RSS or Java heap. Record raw tool units and conversion (prefer raw kB plus the stated MB/MiB convention), all app processes if applicable, and timestamps. PSS fluctuation alone does not prove a leak; corroborate trends with retained object/pool counts and equivalent checkpoints. Sample counts cannot claim unsampled absolute peak memory. Android documents `dumpsys meminfo` for point-in-time app memory and PSS accounting. [Android memory diagnostics](https://developer.android.com/tools/dumpsys)

Frame work-time, presented frame intervals, a wait-for-target frame and FPS averages are different measurements. Keep capture methods/refresh rates consistent; do not label a CPU-only profiler duration as total player frame pacing. Preserve the ≤33.3ms target and disclose precision/rounding and tool limitations instead of silently relaxing it. Do not pool traces across devices/builds or hide long stalls behind averages.

## 9. Profiling procedure and optimization order

1. **Freeze a reference.** Record build/config, exact phone, quality, screen brightness/refresh setting, battery/charging/network state, starting save and selected route. Remove avoidable background workload. Report uncontrolled conditions instead of silently discarding poor runs.
2. **Startup separately.** Measure from launch request to the yard accepting a new movement touch with HUD ready, using a documented monotonic marker/capture method. Run three cold-process launches with data retained; do not uninstall to simulate an ordinary cold launch. Report first-install initialization separately.
3. **Warm then capture.** Use a consistent roughly two-minute warm-up, then ten minutes of active replay at normal and maximum bounded pickup/effect density. Include deposits, gate opening and yard completion. Mark pause/loading/background intervals separately; retain full traces and report transition stalls even if excluded from active-play percentiles.
4. **Thermal/replay checks.** Run twenty minutes on the same route/workload and record frame/memory/thermal changes. Complete the twenty-replay leak check, which may require a separate longer session; it is not assumed to fit into twenty minutes. Do not claim battery-per-hour or surface-temperature guarantees from this test.
5. **Diagnose with the development build.** Capture CPU/main/render threads, GPU where supported, allocations, rendering and audio/pool/save/log activity. Use short focused traces; heavy/deep profiling is diagnostic, not the benchmark run. Memory snapshots and frequent diagnostic sampling can perturb performance, so separate them from clean timing captures.
6. **Verify release-like behaviour.** Disable development/autoconnect/debug overhead as specified in the setup blueprint. Use suitable platform timing/log tools or supported low-overhead instrumentation for that build; verify capabilities at implementation. Do not pretend a Unity Profiler attachment to an unsupported non-development player produced the measurements.
7. **Change one measured cause.** Compare the same fixture/route/device/build mode, retain before/after traces, and rerun affected functionality. Re-profile both phones after final art, SDKs or rendering/toolchain changes. Broaden tests only for new risk or a changed dependency.

Unity recommends target-device profiling because Editor resource use affects timing/memory; development players support the standard target Profiler workflow. Exact workflow and API availability must match the pinned patch. [Unity 6.3 profiling introduction](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/profiler/profiling-applications/profiling-collect-data-introduction), [target-player profiling](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/profiler/profiling-applications/profiling-target-device)

Use already approved/available Unity and Android tools when execution is authorized; no new profiler package/install is requested now. Android's official troubleshooting guide identifies tools such as Logcat, platform tracing and memory/profiling tools for crashes, ANRs and performance investigation. Recheck tool compatibility before a concrete task. [Android performance diagnosis](https://developer.android.com/topic/performance/issues)

Optimization order follows the observed bottleneck:

| Evidence | First narrow changes | Preserve |
|---|---|---|
| Pickup/query CPU or GC spikes | Bound scan buffers/pools; remove hot-loop scene searches/LINQ/string churn; check cadence and saturation | Capacity, deterministic token ownership, collision/readability |
| Save/log stalls | One background byte writer, bounded pending work/log rotation; profile encoding separately | Atomic committed delivery, recovery and mutation ordering; no silent durability downgrade |
| GPU/overdraw/render pressure | Reduce shadows, particles, transparent layers, material switches and unnecessary visible geometry | Clear materials, route landmarks and responsive controls |
| UI CPU/layout pressure | Update counts on change, avoid repeated layout rebuilding, separate HUD/overlays as approved | Remaining-count accuracy, touch targets, text scale and safe areas |
| Memory growth | Inspect retained listeners/scene roots/arrays/textures/audio; remove unintended references; verify pool limits and imported sizes | Required cues, save state and usable recovery |
| Thermal degradation | Reduce measured effects/shadow workload and unnecessary update work; use approved quality fallback | Ordinary loop, input responsiveness and supported-device decision |

No ECS/networking/Addressables/framework migration is justified solely by a slow trace. Algorithm/layout/schema/dependency changes beyond approved boundaries require technical/design review. Passing lighter visuals cannot excuse an inventory, save or control defect.

## 10. Local events and later service coverage

| Case | Scenario | Expected result / gate |
|---|---|---|
| DATA-01 | Complete/replay a known run; compare local event log with accepted commands | Correct session/run/job/config identifiers and committed outcomes; no reward from animation; event order/deduplication strategy documented · M4a |
| DATA-02 | Fill log to rotation limit, fail logging/export, pause/background/resume | Bounded storage/buffer; failure cannot block saves/play; active time excludes pause/background; session handling follows architecture · M4a/M4b |
| DATA-03 | Offline P0, inspect dependencies/merged manifest and ordinary views | No live ad/analytics SDK or required service connection; NoAds returns unavailable; no personal/ad identifier required by prototype · M4b |
| DATA-04 | P1 first-clear versus replay, purchase twice, insufficient/overflow balance | Conditional M7 wallet tests: correct exclusive grant; atomic debit+ownership; no duplicate owned purchase or negative balance |
| DATA-05 | P1 ad unavailable/no-fill/error/close without reward, repeated/late reward callbacks | Conditional M7: base reward/Continue preserved; close is not reward; one valid bonus per offer/run context |
| DATA-06 | P1 consent changes, SDK failure, raw-event/dashboard reconciliation | Conditional M7–M8: only approved data/requests, correct session/retention timezone, eligible cohort denominators; no economics claims from test ads |

P1 rows schedule regression expectations only. Phase 7 owns provider selection, consent/data decisions and metric definitions; do not implement those systems or invent live policy thresholds in Phase 6. IAP, cloud/backend authority and paid entitlements remain separately scoped.

## 11. Bug tracking, severity and fixing workflow

Use one issue/backlog list in the later authorized local repository or chosen tracker; do not create accounts/remotes now. Reference roadmap task and case IDs rather than copying entire documents into every issue.

Bug record: `BUG-ID | short trigger/outcome title | build/config/device | severity/priority | reproducibility | exact steps | expected/actual | save fixture/revision | logs/video/trace | affected cases/milestones | owner | status | fix reference | verification run | known limitation`.

| Severity | Examples | Decision |
|---|---|---|
| Blocker | App cannot launch or ordinary three-job progression cannot complete; unrecoverable softlock | Stop affected milestone; fix before advancing/distribution |
| Critical | Crash/ANR, loss of committed save, duplicate claim/debit, required recovery broken, later serious consent/data failure | Same no-advance rule; investigate transaction/data impact first |
| Major | Reproducible important feature failure with workaround; substantial clipping/input/audio/UI fault; target performance miss | Fix for relevant stage, or explicit scoped owner exception where permitted; record impact/support limits |
| Minor | Cosmetic issue without material readability/control/progression effect | Prioritize by observed impact; disclose known issues at stage exit |

Priority is separate from severity: how many users/builds are affected and whether a workaround exists determine scheduling. AI can help classify evidence but cannot downgrade a critical defect to meet a deadline. Missing device coverage is Blocked/Not run, not Pass.

Workflow: **New → Triaged → Reproduced → Fix planned → In progress → In review → Ready for verification → Verified/Closed**. Use **Needs information**, **Blocked**, **Duplicate** or **Reopened** when applicable; duplicates link to the main issue. For intermittent defects, record occurrence count/attempts and collect evidence before editing; “could not reproduce once” is not verification.

Developer steps: preserve failing data → reproduce with smallest relevant fixture → identify responsible layer → add a meaningful failing regression where possible → make a narrow reviewed fix → run focused checks → verify the original steps on the reported device/build mode → run affected gate smoke → close with evidence. Have a second tester verify major/critical issues where available; otherwise disclose self-verification. A code diff alone does not close a phone/lifecycle defect.

For build reports, list all blocker/critical issues and counts of other unresolved issues with dispositions; never label a partial test pass as a full gate pass. Keep main buildable once a repository exists; use small reviewable branches/commits as already planned. Update status with actual results only when execution occurs.

## 12. Stage gates and observed player testing

| Gate | Required coverage/evidence |
|---|---|
| Prototype — M1a–M2b | Named-phone ARM64 smoke; input/cart cases; inventory/return cases; durable bench and storage fault/kill boundaries |
| MVP/P0 — M3a–M4b | All applicable GAME/SAVE/UX/AUDIO/DATA P0 rows; full yard/replay; two-phone critical compatibility; measured budgets and declared gaps; zero blocker/critical |
| Alpha — M5–M6 | Observed study then accepted production slice; rerun visual/audio/scene/save/lifecycle/profile cases after final assets; no critical regression |
| Beta — M7–M8 | Relevant P1 rows after approved integration; actual cohort/data validation, compatibility and service-failure evidence; zero blocker/critical; owner decision on product/business findings |
| Release candidate — M9 | Final signed release-like build, retained-data update/save validation, required device matrix, current applicable service/privacy/store checks owned by Phases 7–8, honest known-issue report and publication authorization |

For M5, observe 10–20 people independent of development. Use the existing neutral prompt: “Try this game. Stop whenever you want.” Do not coach or announce the desired behaviour. Record time to first movement/pickup/delivery/bench, wrong deposits, capacity recovery, shortcut use, next-job choice and stop reasons. Ask afterwards what they expected and found repetitive. Stated intent is not observed replay.

Preserve initial internal gates: **at least 8/10 complete the bench without spoken help; at least 6/10 voluntarily choose another job when stopping is easy**. Report actual denominators/familiarity/recruitment; for larger samples show counts/proportions and the predefined comparison subset rather than cherry-picking ten successes. If targets are missed, diagnose/revise/retest before polished expansion or seek the explicit owner decision required by the roadmap. A small study cannot establish D1/D7/D30 population retention or profit.

Run evidence bundle: build/artifact/hash, implemented scope, case results with Not run/Blocked visible, named device matrix, performance/memory methods/raw traces, save/recovery proof, issues/limitations and gate decision. Keep reports under the later repository's existing `Docs/` policy; create them only when real results exist, not as empty paperwork now.

Routine tests belong to their feature milestones; M4b's existing 5–11h allocation is the final pass/profile/fix allocation, not a promise that every possible fault matrix and substantial remediation can be completed there. Device access, unsupported tools, failures and repeated study/thermal runs may require revised estimates. Reuse automated fixtures and prioritize changed paths, but never waive required save, duplicate-claim, ordinary-play or physical-device evidence to save time.

## 13. Phase 6 completion and stop point

Delivered: gameplay and state cases; two-slot save/load/failure/race procedures; Android compatibility plan; measurable performance/memory targets and profiling method; UI/audio/accessibility and asset checks; local-event/conditional service coverage; bug triage/fix/verification workflow; stage acceptance and player-study requirements. Original design, architecture, roadmap, asset plan and archive remain unchanged.

**Await owner approval of Phase 6.** After approval, continue with **Phase 7: Monetization & Analytics Plan**, expanding the existing monetization plan. Do not begin Phase 7, publishing planning, coding, Unity setup, package installation, asset acquisition or game testing automatically.
