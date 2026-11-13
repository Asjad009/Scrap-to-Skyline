## Main project consolidated - 13 November 2026

The Unity project at this repository root is the primary playable source, promoted from the resource-integrated isolated copy. Worker, cart, resources, yard, restoration, HUD, saves and audio are included. Unity 6000.6.7f1 and existing packages are preserved. Fresh root-project checks: 126 EditMode and 67 PlayMode passed, with one explicit manual capture skip; four Python tool tests passed. Build outputs, local verification artifacts, handoff files and signing credentials stay outside version control. Earlier entries below are historical.

## Worker model and animation polish delivered — 12 November 2026



Latest source `.utmp/m4b1-isolated` now has clean teal workwear, fuller jacket/boots, balanced idle, elbow guidance and actual-travel walk/jog blending. Editable rigged Blender source and compatible FBX are delivered. Worker remains 3,797 triangles, one skinned renderer/material, at most two normalized influences and approximately 1.4 m tall.



Fresh sequential suites: **115 EditMode pass; 66 PlayMode pass, zero failed; one explicit capture fixture skipped in the complete suite and passed separately**. Matched 14-second in-engine before/after and gameplay/close-up recordings are included. New verified APK: `Builds/Worker_Polish_20261112/ScrapToSkyline.apk` (26,588,734 bytes). [Report](Docs/WORKER_POLISH_2026-11-12.md), [source/patch receipt](Docs/Verification/worker-polish-20261112.json), [build receipt](Docs/Verification/worker-polish-build-20261112.json), [visual comparison](Docs/Screenshots/worker-polish/worker-before-after.png).



All 440 tested/package source hashes verified; binary patch actually applied and hash-checked. 412/419 earlier source files remain identical, including original FBXs, saved yard, packages/settings and gameplay systems. ResourceKit implementation remained separate; no kit edits or completion wait. Earlier APKs/history/captures preserved. Continuous desktop playback opening hit an automatic-review usage limit; temporal rendered sequences were reviewed. Phone acceptance/performance remain unmeasured. No push, merge, publication, download or Unity/package upgrade.



## CartKit integrated into playable yard — 12 November 2026

Latest source `.utmp/m4b1-isolated` now includes Antigravity's frozen CartKit in the live yard, full twelve-piece cargo in its bed, worker handle IK and actual-travel wheel motion. Pause-frame wheel movement is fixed. Final sequential suites: **112/112 EditMode, 65/65 PlayMode**, zero failed/skipped. Fresh verified APK: `Builds/Cart_Playable_20261112/ScrapToSkyline.apk` (26,548,214 bytes).

[Integration report](Docs/CART_PLAYABLE_INTEGRATION_2026-11-12.md), [source/tests/patch/captures](Docs/Verification/cart-integration-20261112.json), [build receipt](Docs/Verification/cart-build-20261112.json), [gameplay contact sheet](Docs/Screenshots/cart-integration/cart-gameplay-contact-sheet.png). Both cart review patches are apply-proven and include required preview evidence. All 419 final source hashes verified after packaging; 385/390 prior files unchanged, with original art, worker, HUD/save/audio, movement, packages and settings preserved. Root history recovered from the isolated current copy after the art task reverted the root status to M2a.

Antigravity's next separate assignment is [the two-resource wood/metal visual kit](Docs/GEMINI_RESOURCE_KIT_NEXT.md), also in the canonical next-prompt file. Prepared for manual dispatch; no running claim. No phone connected: new physical install/lifecycle/serialization/audio-vibration/performance remain unmeasured. Earlier owner manual acceptance/continuation persists. No push, merge, publication or upgrade. Historical entries below describe earlier snapshots.

## RestorationKit integrated into playable yard — 11 November 2026

Latest source `.utmp/m4b1-isolated` now includes all six Gemini damaged/restored assets through durable completion, reload and replay. Pavilion accents, existing feedback/Reduced Effects and the prior YardKit/HUD/save/audio remain intact. Final sequential suites **102/102 EditMode, 63/63 PlayMode**; affected Editor **18/18**, graphics gameplay **18/18**. Fresh APK: `Builds/Restoration_Playable_20261111/ScrapToSkyline.apk`.

[Report](Docs/RESTORATION_PLAYABLE_INTEGRATION_2026-11-11.md), [source/tests/patch/captures](Docs/Verification/restoration-integration-20261111.json), [build evidence](Docs/Verification/restoration-build-20261111.json). Apply-proven combined and integration-only patches under Docs/Patches/restoration-*.patch. All 390 final source hashes verified; authored scenes/settings/packages, HUD/save/audio and original Gemini/sibling sources preserved. Prior Docs archived; regenerated legacy captures restored from that archive.

RestorationKit hookup is complete. Physical phone lifecycle/serialization/performance/audio-vibration evidence remains open; no whole-release completion claim. Owner manual acceptance/continuation remains approved. No push, merge, publication or package upgrade.

## Bright playable yard completed - 11 November 2026

Latest source remains `.utmp/m4b1-isolated`, now with Gemini YardKit integrated into actual gameplay, brighter ground/path/lighting, corrected portrait framing and nonblocking perimeter/supply dressing. Final sequential suites: **93/93 EditMode, 62/62 PlayMode**; affected assets **9/9**, graphics movement/routes/progression **4/4**. All three jobs, supply routes, shortcut and completed save reload are proven. Latest HUD/save/audio preserved; authored scenes/settings/packages and original checkouts unchanged.

Fresh APK: `Builds/Bright_Playable_Yard_20261111/ScrapToSkyline.apk`. [Report](Docs/PLAYABLE_YARD_2026-11-11.md), [source/tests/patch/captures](Docs/Verification/playable-yard-20261111.json), [build evidence](Docs/Verification/playable-yard-build-20261111.json). Combined and integration-only patches are under Docs/Patches/playable-yard-*.patch, each apply-proven. Actual portrait gameplay screenshots and scripted walkthrough are under Docs/Screenshots/playable-yard.

Separate Gemini RestorationKit delivery/hookup remains pending; independent YardKit work is complete. Physical phone performance/lifecycle/serialization/audio-vibration remain unmeasured. Owner manual acceptance/continuation approval preserved. No push, merge, publication or package upgrade.

## Current: bright mobile HUD delivered - 11 November 2026

Owner-confirmed direction: **Bridge Race-like bright, toy-like 3D**. The latest isolated source `.utmp/m4b1-isolated` now has rounded job/material/cargo cards, clear progress and contextual hints with safe-area/touch-control preservation. World-art presentation is still awaiting the separately assigned Antigravity YardKit; this is a HUD slice, not completed reference-level art.

Current complete sequential suites: **84/84 EditMode, 61/61 PlayMode**. Final graphics-enabled proof: **3/3**. Current source-bound Android candidate: `Builds/Bright_HUD_Prototype_20261111/ScrapToSkyline.apk`. [Report](C:/Users/adf11/Downloads/game/Docs/BRIGHT_MOBILE_HUD_2026-11-11.md), [test/source/patch evidence](C:/Users/adf11/Downloads/game/Docs/Verification/mobile-hud-clarity-20261111.json), [build evidence](C:/Users/adf11/Downloads/game/Docs/Verification/bright-mobile-hud-build-20261111.json). Incremental four-file patch: `Docs/Patches/bright-mobile-hud.patch` on the previous visible-feedback source.

Owner reports Antigravity's next art task has been given; earlier failed app dispatch is historical. Preserve its asset ownership. Original checkouts, authored scenes/settings/packages, save flows and imported audio files remain preserved. Unity/packages unchanged. Owner manual acceptance and continuation remain approved. New phone performance remains unmeasured; no push/merge/publication. Historical entries below describe earlier artifacts and do not supersede this current pointer.

---

# Scrap to Skyline — Current development status

## Visible prototype iteration delivered — 11 November 2026

The playable game now has delivery-pad dwell rings, confirmed +WOOD/+METAL captions and decorative construction reveals, with Reduced Effects and durable-save boundaries preserved. Focused 4/4 and real graphics-enabled proof 1/1 pass; complete sequential **84/84 EditMode and 59/59 PlayMode** pass. Updated release-like APK: `Builds/Visible_Prototype_20261111/ScrapToSkyline.apk`.

[Visible update](Docs/VISIBLE_PROTOTYPE_UPDATE_2026-11-11.md), [combined rough progress/work split](Docs/WORK_SPLIT_AND_PROGRESS_2026-11-11.md), [Gemini yard-kit assignment](Docs/GEMINI_YARD_ART_NEXT.md). Estimate: playable prototype ~90%, full planned release ~30-35%; effort-based approximation, not an exact counter. Gemini's existing audio work is already integrated and counted once. Its new yard-kit brief is prepared but direct app dispatch timed out; not claimed sent/running.

Original projects, scenes/settings/packages and audio components remain preserved. Phone metrics are still unmeasured; owner manual approval remains accepted. No push/merge/publication/dependency changes.


## M4 save + music/haptics integration completed — 11 November 2026

Gemini's passing components were imported unchanged, and owned gameplay/settings/pause/durable-feedback hookups are completed in `.utmp/m4b1-isolated`. Complete sequential suites pass **84/84 EditMode and 56/56 PlayMode**, zero failed/skipped. Both integrated Development and release-like APKs are rebuilt and verified under `Builds/M4_Integrated_Development_20261111/` and `Builds/M4_Integrated_ReleaseLike_20261111/`.

[Integration/build report](Docs/M4_SAVE_AUDIO_INTEGRATION_2026-11-11.md), [tests/source/patch receipt](Docs/Verification/m4-audio-integration-20261111.json), [closeout index](Docs/M4_CLOSEOUT_INDEX.md). Exact Gemini component/test/meta bytes, all M3/M4 flows, reviewed BenchSave, original checkouts, authored scenes/settings/packages/existing meta and earlier artifacts are preserved. Combined and incremental review patches pass application checks.

Audio hookup is no longer pending. Actual phone audio/vibration, runtime lifecycle/serialization and performance remain unmeasured; no connected phone was available. Owner prototype manual acceptance and continuation remain approved. Code integration/package work is complete; separate device/profile evidence remains open. No new dependency, push, merge, publication or M5 recruitment.


## M4b.2 release-like packaging verified — 11 November 2026

Release-like pre-audio APK: `Builds/M4b2_ReleaseLike_PreAudio_20261111/ScrapToSkyline.apk`, **26,328,218 bytes**, SHA-256 `77956735cc622c17a3695310e941858d131f167a70d081fa038bc283e74cd778`. Build exit 0; signature/ZIP/ARM64 and packaged native/metadata inputs pass. Development/profiler/debugging are disabled; all 16 M4 save field names remain in metadata. This is static stripping/build evidence; phone serialization and performance remain unmeasured. All 235 authored files match the previously tested source (62/62 EditMode, 48/48 PlayMode).

Gemini now has component code in progress, with handoff/dedicated tests incomplete at inspection. It was left untouched; final audio hookup remains pending. Owner manual approval persists. No connected phone or new physical/profile result. [Release-like report](Docs/M4B2_RELEASE_LIKE_2026-11-11.md), [receipt](Docs/Verification/m4b2-release-like-20261111.json), [closeout index](Docs/M4_CLOSEOUT_INDEX.md). Original sources, prior APKs/evidence, Unity/packages remain preserved; no push/merge/publication.


## M4b.2 Android candidate packaged — 11 November 2026

Save-integrated M4 Development APK is ready at `Builds/M4b2_SaveIntegrated_PreAudio_20261111/ScrapToSkyline.apk`, **35,442,056 bytes**, SHA-256 `d0019ff3dcd9fa5c3744435be3d4e5ddb4d010bcd5db68b29f713e31e0646b4a`. Build exit 0; APK signature/ZIP/ARM64 and packaged native/metadata inputs verified. All authored source/assets/settings/packages match the tested source after preservation. Existing sequential suites remain 62/62 EditMode and 48/48 PlayMode; no gameplay revision or new full-suite run was needed for packaging.

This is a **pre-audio candidate**. Gemini's dedicated worktree was located but had no implementation patch at inspection. Final audio/haptics hookup remains pending. No phone is connected; candidate launch, FPS/frame-time, PSS, thermals, startup/save latency and physical lifecycle/process-kill results are unmeasured. Owner reconfirmed prototype manual tests passed and fully approved continuation; do not request that approval again.

[Build report](Docs/M4B2_CANDIDATE_BUILD_2026-11-11.md), [source/APK receipt](Docs/Verification/m4b2-candidate-build-20261111.json), [device record sheet](Docs/M4B2_DEVICE_ACCEPTANCE.md). Final M4b.3/audio/release-like/device evidence remain open. Originals, engine/packages and prior evidence are preserved; no push, merge or publication.


## M4b.1 save integration completed in isolated QA — 11 November 2026

The M4 gameplay and newer save/recovery safeguards are integrated in `.utmp/m4b1-isolated`. Originals remain preserved. Final sequential suites: **EditMode 62/62; PlayMode 48/48; zero failed/skipped; exit 0**. Focused save 31/31 and gameplay 29/29 pass. Main-thread save preparation, serialized byte writer, revision/external-slot protection, publish-failure retry and preserving recovery/reset/cargo handling are integrated while retaining the M3/M4 schema and closeout flows.

Review/export: [integration report](Docs/M4B1_SAVE_INTEGRATION_2026-11-11.md), [source-bound receipt](Docs/Verification/m4b1-save-integration-20261111.json), [eight-file patch](Docs/Patches/m4b1-save-safeguards-integration.patch). The patch targets current `game-m3b` plus local closeout changes and includes the earlier five-file QA patch. Authored scenes/settings/packages/meta are byte-identical to the M4 source. The earlier reconciliation evidence is retained unchanged as baseline.

**Still pending:** Gemini music/haptics patch and final audio hookup; final integrated M4 APK/source binding; separately recorded phone profiling/lifecycle evidence. No audio/haptics files were edited. Owner manual-test acceptance and continuation approval remain recorded; phone performance/save latency are **NOT MEASURED** here. No new APK, dependency change, push, merge or publication.


## Current M4 position — 11 November 2026

**Resume at M4 closeout / M4b.1.** The owner reports manual testing passed, approves it and authorizes continuation. This checkout is `candidate/m3b-m4a` at `9ceca2e` plus local NoAds/interrupted-build closeout files. M3a, M3b and substantial M4a implementation are present. The old M2a-only status below is historical.

The original `C:/Users/adf11/Downloads/game` checkout remains a separate M2b review branch with later save safeguards that still need reconciliation into this M4 source. Do not discard either checkout or restart completed milestones.

Active QA copy: `C:/Users/adf11/Downloads/game/.utmp/m4b1-isolated`. Current evidence: `C:/Users/adf11/Downloads/game/Logs/m4-reconciliation-20261111`. The original M4 gameplay files remain untouched by the resumed test work; the review patch is stored under the root project's Docs/Patches.

Read [the current reconciliation](/C:/Users/adf11/Downloads/game/Docs/MILESTONE_RECONCILIATION_2026-11-11.md), [Codex continuation](/C:/Users/adf11/Downloads/game/Docs/CODEX_NEXT_CHAT_PROMPT.md) and [Antigravity assignment](/C:/Users/adf11/Downloads/game/Docs/GEMINI_ANTIGRAVITY_NEXT_PROMPT.md). Music/haptics completion was not found in the inspected candidate. GitHub main remains at `e197796`; the local M4 work has not been merged or pushed there.

Owner manual-test approval is accepted. Unprovided device identities, APK binding and performance measurements remain unknown. Keep Unity 6000.6.7f1 and package choices unchanged.

## Historical candidate status

# Scrap to Skyline — Current development status

Updated: 4 November 2026. Continue in `C:\Users\adf11\Downloads\game`; this is the existing repository and Unity project root.

M2a handover completed in this existing repository. Recovered the original clean `m2a-inventory-collection` branch at `48a717fd537cafdbaeda9beb7df93cac2fcce12b` from `C:\Users\adf11\.copilot\copilot-worktrees\Scrap-to-Skyline\asjad009-scaling-fishstick` through a verified Git bundle. Local `main` remains at `e197796`; no push, merge or history rewrite. The owner's handover authorizes M2a Editor integration/validation; M2b remains out of scope and physical Android acceptance remains pending.

Latest request completed: M2A-007–009 are fixed in source and the saved yard, with fresh Core/Editor regression proof. Core compilation has 0 warnings/errors; EditMode 14/14 and PlayMode 13/13 pass, including all four M1 cases. Receipt: `Docs/Verification/m2a-p2-fixes.json`. Physical Android acceptance remains pending. The existing development APK is still the earlier `c12b7ad` build and does not contain these fixes; no APK rebuild was requested in this task.

## Current authority and decisions

- The current implementation request authorizes readiness/setup and approved P0 development here. FINAL_AUDIT_REPORT §1 confirms completed planning and earlier design/architecture/structure approvals. Do not repeat those phases or treat old pending-approval headings as new gates.
- The new brief explicitly selects **Unity 6.6**, superseding the plans' Unity 6.3 LTS version choice. Installed/pinned Editor: **6000.6.7f1 (b22767f04f04)**. Other architecture contracts remain unchanged.
- Owner explicitly approved Android Build Support with matching SDK/NDK/OpenJDK, the required URP/Input System/uGUI/TMP/Test Framework packages, Visual Studio integration and their transitive dependencies. No unrelated software/SDK/asset installation is authorized.
- After reviewing the documented owner/game identity, proposed `com.asjad.scraptoskyline.dev`; owner replied “wo karru jo best h” (use best judgment). Use it only for local development. Product name: Scrap to Skyline. Asjad is the owner namespace; no legal studio brand or production identity has been invented.
- No physical phone model or emulator is confirmed. Prepare preliminary Editor/emulator checks while retaining physical-device acceptance gates. No Play Store setup, remote upload, paid service or publication is authorized.

## Source-of-truth map

| Decision | Controlling source |
|---|---|
| Current authorization/version/dependencies/test identity | Latest owner instructions above; this current status records them |
| Approved gameplay/recipes/controls/replay/accent | ZIP entry `Scrap_to_Skyline_Design_v1/GAME_DESIGN_DOCUMENT.md` v0.1 |
| Modules, composition, interaction and two-slot transactions | Root `TECHNICAL_ARCHITECTURE.md` v0.2, especially explicit boundaries, scene lifecycle and persistence sections |
| Folders, ownership, naming and Android setup | Root `PROJECT_SETUP_BLUEPRINT.md` v0.1; create folders/assemblies as files actually need them |
| Execution order and acceptance | Root `DEVELOPMENT_ROADMAP.md` v0.2, M0 then M1a–M4b; no gate bypass |
| Art/source/license budgets and greybox status | Root `ASSET_PRODUCTION_PLAN.md` v0.1 |
| Tests, severities and performance acceptance | Root `TESTING_GUIDE.md` v0.2; new `Docs/ANDROID_TEST_PLAN.md` supplements preliminary testing |
| P0 local events/no ads and later economy/privacy | Root `MONETIZATION_PLAN.md` v0.2 |
| Later signing/store/release gates | Root `RELEASE_PUBLISHING_PLAN.md` v0.1 |
| Audit findings / stale handoff reconciliation | Unchanged `FINAL_AUDIT_REPORT.md`, AUD-01–12 |
| Stable content IDs/tuning, reuse and coding discipline | ZIP entries `GAME_THEME_CONFIGURATION.md`, `REUSABLE_FRAMEWORK.md`, `CODING_RULES.md` |
| Historical design research | `Game_Studio_Phase_1.md`; does not override the selected GDD |

The ZIP and its aggregate reading copy remain historical and unchanged. Its architecture v0.1 is superseded: implement alternating checksum/revision save slots and a separate Continue transaction from root v0.2. The explicit later scope defers functional upgrades; the older module summary does not authorize them in P0/P1. Original images/concept board are absent; no claim to have reviewed them in this session.

## Current implementation and evidence

| Area | State / evidence |
|---|---|
| Preservation | Completed and verified: local baseline commit `fe3e967` contains all supplied files; SHA-256 snapshot `Docs/Verification/supplied-file-hashes.json`. Existing subject documents/ZIP preserved; this status receives the current update. |
| Environment review | Completed and verified for installed tools, including editor-matched Android Build Support, SDK/NDK/OpenJDK; see `Docs/ENVIRONMENT_REPORT.md`. Owner approved the Windows prompt directly. |
| Local Git | Existing repository on `m2a-inventory-collection`, original M2a history preserved. Main unchanged at `e197796`; no push/merge during this handover. Recovery bundle: `Logs/m2a-transfer.bundle`. |
| M1a.1 root project | Completed and verified for current source: pinned Editor/dependencies/lock, root URP project, successful Editor and Android-target compilation. Bootstrap/setup/test assemblies added only where consumed; unused Studio modules are deferred. No reusable Core is claimed implemented. |
| M1a.2 baseline/scenes | Completed and verified: setup exits 0; Bootstrap → Yard_001 and repeated startup pass the PlayMode test (1/1). Native Android_Development/Android_ReleaseLike profiles verified with distinct diagnostic flags and ETC2. Portrait, minimal mobile URP, Player/WorldObstacle collision mask, layers 8–12, ARM64/IL2CPP and approved dev ID recorded in settings. |
| M1a.3 Android smoke | Partially implemented: development APK built and verified (35,715,573 bytes; ARM64/IL2CPP; approved ID; API 26/36; ES 3.1; signature/ZIP integrity pass). ETC2 preserved after build. Physical installation/cold-start remains blocked by unconfirmed device access; BUILD_REPORT.md and JSON receipt contain exact evidence. |
| M1b Editor slice | Completed and verified within the owner-approved Editor scope: worker/cart proxies, combined CharacterController, reusable Studio input/movement/camera, perimeter collision and prototype pause/resume. Final PlayMode suite **4 passed / 0 failed**, including tall-portrait corner framing/escape, UI priority, focus/resume/new press, touch ownership and bootstrap reload. `Logs/m1b-verified.log` exits 0; receipt `Docs/Verification/m1b-editor.json`. No M1b Android build or physical acceptance. |
| M2a inventory/collection | **EDITOR VERIFIED:** saved Yard_001 includes unscaled pickup anchors and a reusable full-cart banner in the existing safe-area UI. Oversized bulk additions are rejected without mutation; capacity remains 12. Core build: 0 warnings/errors; EditMode **14/14**, PlayMode **13/13**, exit 0, including saved references/reopen/idempotence and all four M1 regressions. Current receipt: `Docs/Verification/m2a-p2-fixes.json`; older integration receipt retained. No physical Android claim. |
| M2a Android development | **EARLIER BUILD VERIFIED:** source `c12b7ad`, APK 49,719,100 bytes (47.42 MiB), with the original signature/manifest checks retained in `Docs/Verification/m2a-android-apk.json`. This APK predates the three P2 fixes and must be rebuilt before their Android acceptance. No phone install/performance result. |
| M2b–M4b gameplay | Not started: bench objective, persistence, recipes, complete UI/replay, audio, events and final reusable systems. |
| M5–M10 | Not started: observation, polish, economy/services, cohorts, release and post-launch work remain gated. |

## Execution plan and blockers

1. Editor setup/compile and bootstrap/duplicate-root PlayMode proof are complete; retain their logs/results.
2. Android tools, both native profiles and the plain ARM64 development APK are verified; source fix commit `31d8e08` and full artifact receipt are recorded in BUILD_REPORT.md. Setup defects SETUP-001–003 are verified/closed.
3. Execute best-effort preliminary tests when compatible emulator access exists. No emulator or image installation is implied by the plan.
4. Complete the M1a smoke install/cold-start and M1b device-facing checks on named compatible phones when available. The approved sequencing exception covers the verified Editor M1b slice; physical acceptance remains open.

4 November scope: the handover authorizes M2a serialized integration/Editor validation; the follow-up authorizes review, a development APK and device-acceptance preparation. These preparation results do not grant physical acceptance or authorize M2b. The primary APK now contains M2a source `c12b7ad`; the old M1a artifact is archived at `Builds/M1a_31d8e08/ScrapToSkyline.apk`. Phone acceptance, manual visual/touch/traversal, safe areas, lifecycle and performance remain pending.

## M2a P2 fixes — 4 November 2026

- M2A-007: each supply now saves a `PickupAnchor` with world scale one. Existing pooled pickup renderer/collider bottoms are 0.05 units above the unchanged base top; scanner layers and replenishment code are unchanged. The saved-yard PlayMode test verifies all six items per supply before and after refill, then collection/capacity/return behavior.
- M2A-008: saved uGUI banner reads “Cart full (12/12) / Unload at the return pad.” It stretches within the existing safe-area canvas below Pause, uses non-raycasting graphics and fixed text, and reuses one object. Existing 0.75-second throttling remains; repeated attempts extend the visible period, unscaled time expires it after two seconds without another report, and returning cargo dismisses it on the next update. No new per-notification objects, strings or coroutine timers; existing throttled logging remains. No zero-GC/device performance claim.
- M2A-009: compare requested amount with remaining capacity before adding. New boundary cases reject int.MaxValue on empty, partly filled, full and cross-material inventories without state mutation, then confirm exact filling to 12 remains possible.
- **EDITOR VERIFIED:** Core build 0 warnings/errors; setup/save exit 0; EditMode 14/14; PlayMode 13/13, including four M1 cases. Portrait layout/text-fit checks pass at 320×568, 360×800 and 1080×2400. Repair, repeated setup and close/reopen checks pass.
- **STATICALLY VERIFIED:** 160 YAML records, 34 GameObjects, 328 local references and 24 external GUIDs; ownership/hierarchy/bindings and original M1 preservation pass. **NOT VERIFIED:** physical Android, rendering/touch feel, FPS/PSS/thermal performance and a new APK containing these fixes. M2b remains out of scope.

## M2a device-acceptance preparation — historical pre-fix snapshot, 4 November 2026

- Independently rechecked source/lifecycle/scene/build configuration and verified every recorded source/result/log hash in the Editor receipt. Existing 6/6 EditMode and 12/12 PlayMode results were reused because runtime source is unchanged; no fresh phone test is implied.
- Development build exits 0. APK SHA-256: `43f2df215542b76e918b91d9ef04679cefc330f5d8914aafb168a27113e0649a`. Main remains unchanged. No gameplay code, dependency, test, scene or build-profile revision was made for this task.
- Open P2 findings: some pickup visuals inherit flattened supply scales and sit inside opaque bases; full-cart feedback only logs; a direct oversized bulk-add command overflows the Core count. Ordinary scanner collection adds one and does not reach that overflow. Details/proposed fixes: `Docs/M2A_REVIEW.md`. APK availability is not closure of these issues.
- Checklist covers launch, movement/touch, camera, both materials, capacity, feedback, return, replenishment, stability, FPS/PSS and pause/resume. Every physical row is NOT RUN; performance NOT MEASURED. Current ADB device count is zero. M2b remains out of scope.

## M2a integration completion — 4 November 2026

- **Licensing resolved for this session:** reproduced exit 198 with no cached token/license files and zero entitlements. Opening installed Store Hub 3.22.5 restored its existing activated Personal entitlement. `com.unity.editor.headless` was a failed entitlement lookup, not an installation component. No install, license modification or credential automation. Keep the signed-in Hub session available; if this recurs, open Hub → Settings → Licenses → Refresh and authenticate manually if requested. [Unity license management](https://docs.unity.com/en-us/hub/manage-license).
- Fixed setup blockers: separated two EditMode asmdefs sharing a folder, added the Editor's direct Core reference, and serialized ReturnPad's `_player` binding. Setup now explicitly saves pickup mask/parent and creates an empty stack anchor. Core test GUIDs are preserved.
- **STATICALLY VERIFIED:** 148 YAML records, 30 GameObjects, 302 local references and 24 external GUIDs; ownership, transform relationships, unique required objects and M2a bindings pass. All original M1 scene records are preserved; only M2a components, stack child and new root were appended.
- **EDITOR VERIFIED:** real setup/save exit 0; EditMode 6 passed/0 failed, including deliberate reference repair, identical repeated setup output and fresh-scene reopen. PlayMode 12 passed/0 failed covers capacity 12, both materials, reservation/filtering, replenishment/pool reuse, stack/return clearing, feedback throttling and M1 regressions. Failed first-run evidence is retained; fixture interference/timing assumptions were corrected.
- **NOT VERIFIED:** manual visual/touch/traversal, Android lifecycle/performance. The saved-yard test teleports the controller between pickups/pad; it does not certify route reachability. Feedback remains the existing console-log prototype, not a completed HUD. **BLOCKED:** physical acceptance requires a named compatible device; no Editor blocker remains in this session. Do not start M2b.

## M2a audit continuation — historical pre-integration snapshot, 4 November 2026

- Added unsupported-material guards, lazy inventory initialization, safe scanner behavior for an unconfigured layer, PickupQuery assignment for pooled pickups, and a test seam for stack presentation.
- Expanded regression coverage for unsupported materials, pool identity reuse, scanner layer filtering, distinct full-cart attempts, stack shrink after return, setup idempotence, serialized references and scene reopen persistence.
- Core inventory compilation passes with 0 warnings and 0 errors. Unity setup, EditMode and PlayMode launches remain blocked before compilation by license error 198; no Unity test result is claimed.
- The saved `Yard_001.unity` contains the serialized M2a collection setup and repaired references. Re-run `ProjectSetup.Configure()`, save, close/reopen, and run both test platforms only when changing the scene or validating a new source revision; physical Android acceptance remains pending.

Remaining decisions stay at their relevant audit gates: OS backup/transfer policy (AUD-06); mixed newer-schema slot precedence before M2b (AUD-08); frame-time precision before M4b (AUD-05); production art/language choices before their slice; P0→P1 rewards/telemetry/privacy/providers before M7; production identity/signing/release later. None licenses speculative systems or changes approved mechanics.

## Historical migration snapshot

The following original review is preserved as dated history. Its “awaiting instruction/approval” and “no Unity/Git” statements describe the earlier migration, not current authorization or implementation.

# Scrap to Skyline — Project status (historical)

Reviewed: 3 November 2026. Documentation migration review only; awaiting the owner's next instruction.

## Review coverage and authority

Read all 15 supplied Markdown files: three at the workspace root and twelve inside `Scrap_to_Skyline_Design_v1.zip`, without extracting or changing originals. The archive includes eleven source documents and `READ_FULL_DESIGN.md`; its entire source content was verified verbatim against those eleven documents and its remaining introduction was read. The root architecture is v0.2; the archive architecture is the older v0.1.

Preserve the selected concept and the GDD supplied in the archive. The owner's migration instruction identifies the GDD as approved, although the archived heading predates that approval. This status file records the review; it does not grant approval, replace `PROJECT_MASTER.md`, or revise any design.

## Design and technical baseline

- **Game:** Android-first, portrait, offline single-player 3D restoration game. One worker/cart, floating one-finger joystick, fixed-angle orthographic follow camera, one authored yard.
- **Loop:** collect wood/metal, choose loads/routes, deposit only outstanding recipe items, assemble repairs, open a useful shortcut, finish or replay. Capacity is 12; supplies replenish; a free return pad prevents unusable-load deadlocks.
- **Ordered jobs:** bench = 6 wood; awning = 8 wood + 4 metal and opens the shortcut; pavilion = 8 wood + 12 metal, requiring at least two loads. First yard unlocks a saved cart-accent choice. Replay preserves settings, unlocks and first-clear records.
- **P0:** three-job loop, movement/collision, assembly feedback, HUD, pause/settings, local saves/recovery, local events and replay. No coin shop, live ads, purchases, backend, multiplayer or open world.
- **Architecture:** documented Unity 6.3 LTS/C#, minimal URP, Input System, uGUI/TMP and Test Framework; exact compatible patch/packages remain unselected. One kinematic CharacterController root includes the cart footprint; no towing simulation. Immutable content definitions and authoritative logical state are separate from presentation.
- **Persistence:** root v0.2 specifies two checksum/revision-validated save slots, one serialized writer, commit before displayed success, atomic inventory/objective/reward state, and a separate Continue transaction. Reward claims are idempotent; animations never grant rewards. Preserve recovery files and unsupported newer schemas.
- **Structure:** Unity project at repository root; `Assets/Studio/{Core,UnityRuntime,Services,UI}` for shared systems; `Assets/Games/ScrapToSkyline/{Runtime,Content,Editor}` for game logic/assets; `Assets/Tests`, `ThirdParty`, `Settings`; root `Packages`, `ProjectSettings`, `ArtSource`, `Docs` and ignored `Builds`. Core is plain C#; Studio assemblies never reference game assemblies. Bootstrap loads Yard_001. This hierarchy is a specification, not existing folders.
- **Later scope:** P1 introduces authored variations, coin/cosmetic economy and optional test services after validation; P2 requires separate review for new districts/mechanics, functional upgrades, iOS/cloud. No speculative framework expansion.

## Completed and pending work

| Phase / milestone | Current state |
|---|---|
| Phase 1 — discovery and design | Delivered: research, 15 concepts, comparison/shortlist and documentation bundle. Concept selection recorded; GDD approval stated by owner in this migration request. |
| Phase 2 — technical blueprint | Root architecture v0.2 delivered. Approval is asserted by Phase 3 but not recorded in the supplied master; confirmation/history is missing. Do not repeat blueprint work. |
| Phase 3 — structure/setup planning | Root setup blueprint v0.1 delivered; explicitly awaiting approval. No actual setup performed. |
| M0 — review gate | Design documents exist; technical/setup approval record remains unresolved. |
| M1a–M4b — P0 implementation | Not started: environment/version pinning and Android smoke build; movement; inventory/collection/return; bench/save transactions; remaining jobs/gate; UI/replay/settings; audio/events; device QA. |
| M5–M10 | Pending: observed playtests, polished slice, economy/services, closed cohorts, release preparation, authorized launch and post-launch iteration. |

No Unity project, C# implementation, imported game assets, Git repository, APK, device measurements, user studies or SDK integration is supplied. Historical preparation checks are documentation checks only. P0's 40–80 focused hours is an unvalidated effort estimate excluding installation/learning; performance and playtest thresholds are targets, not achieved results.

## Missing records and contradictions

1. **Approval history is incomplete.** Phase 3 says GDD/architecture are complete and historical approval wording is superseded by `PROJECT_MASTER.md`. The only supplied master is archived v0.1, with D003–D005 still proposed; archived status/continuation files and the root architecture also retain pending-approval language. A later master/status/decision record or confirmation of technical approval is needed before execution. Preserve the owner's stated GDD approval without inventing architecture/setup approval.
2. **Architecture versions differ.** Archived v0.1 uses temporary-file replacement/current-backup loading and advances the next-job pointer in final delivery. Root v0.2 explicitly replaces this with alternating slots and a separately committed Continue. Treat v0.2 as the latest technical specification for review; its approval cannot be inferred solely from its existence. The aggregate reading copy contains only v0.1 and omits Phase 3.
3. **Upgrade timing conflicts within the architecture.** The carried-forward module summary puts generic upgrade configuration at P1; the later scope mapping/contracts and GDD postpone functional upgrades to later separately reviewed work. No upgrades belong in P0; resolve P1/P2 wording before that later work.
4. **Documents are split across deliveries.** All eleven planned source documents exist inside the ZIP; none is absent. Updated master/status/continuation records matching Phases 2–3 are not supplied. `PROJECT_STATUS.md` is this migration snapshot; the archived `CURRENT_STATUS.md` remains unchanged.
5. **Referenced source material is absent.** Original studio instructions, eight reference images and the generated concept board are described but not included. Their historical review is reported by the documents, not independently reproduced here.
6. **Future decisions/evidence remain open.** Actual Unity/Android tooling, pinned versions, physical phones, owner-selected app identity, audience/markets/privacy, licenses/name clearance, provider selection and release/signing decisions are unrecorded. Asset registers and build/test reports are intentionally future artifacts, not missing completed deliverables. External platform/version claims were not revalidated during this document review.

## Current action boundary

Review complete. Existing documents and ZIP remain unchanged; only this status file was added. No coding, installation, Unity setup or completed-phase repetition was performed. Wait for the owner's next instruction; ask before major changes and reconcile the approval record before any setup or implementation.
