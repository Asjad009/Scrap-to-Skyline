# Scrap to Skyline — Master Plan

**Phase 1 audit and replacement backlog · 17 November 2026 (IST)**  
**Implementation status: NOT STARTED. Wait for the owner's message "implement".**

This is the replacement executable design/implementation backlog. Earlier roadmaps and handoffs are historical evidence, not instructions to restart their milestones. The requested `docs/MASTER_PLAN.md` is placed in the existing `Docs` directory (case-insensitive in the Windows checkout). The local workspace disconnected before the final write, so this documentation is delivered on a separate GitHub branch; the local checkout has not been updated.

## 1. Current State

Push a cart with one finger, collect replenishing wood/metal, and stand at repair pads to deliver outstanding materials.  
Restore the bench, awning and pavilion; earn coins/XP, buy cart upgrades and open the shortcut.  
Fund Workshop Street and Riverside Park, restore five sites in each, and hire helpers that collect/deliver/sell.  
Build five Skyline Tower stages; collect idle income, offline earnings and a daily gift, or replay the yard while keeping broader progress.

**Verdict:** a substantial working prototype with several presentation passes already implemented. Its main problem is hierarchy, coherence and repetitive progression, not a lack of systems. Adding another pile of features would make it busier before making it better.

### Audit basis and limits

- Reviewed the authored source/content inventory, serialized scene/prefab/material/configuration/settings data, package manifests/lock, project documentation and recent Git history. Project code includes **160 C# files** across game, Studio and tests; the game/Studio/test inventory also contains **7 scenes, 99 prefabs, 30 materials, 5 animation clips, 1 controller and 102 .asset files**. These counts exclude vendor packages and global settings.
- Read/indexed project documentation under `Docs` (50 Markdown files before this task), the two extracted original design documents, README, status and editable-art notes. Large generated mesh/animation payloads were examined through serialized/import/reference data and their builders; binary FBX/Blend/image assets through metadata, source notes and saved rendered captures. Vendor SDK binaries were inventoried, not decompiled. A text-file scan is not a substitute for playing or hearing the result.
- Deep code review focused on the transaction/publication path, UI binding, input/motor/camera, animation/IK, collection/cargo/flight pools, district/helper/tower construction, idle claims, ads/IAP, audio/haptics and relevant tests.
- Visually inspected the five existing V5 captures in `StoreAssets/visual` (later renamed `after_*` by V5), plus their capture fixture. That fixture seeds partial progress and teleports into districts; a locked area or conflicting objective in those images is **not proof that a normal legal playthrough is broken**.
- Audit began at **c23a122**, with V5 work in progress. Before saving the plan, GitHub main advanced to **54f2658369899a5575518ca626b100c78da498df** (`perf(visual): V5 static batching, ASTC, Low tier render scale, checks`). Its source diff and updated status were reconciled with the inspected working tree. **V5 is already committed; do not repeat it.** Generated resolver/fixture changes and capture renames also occurred outside this audit. Re-read affected files before implementation and preserve unrelated work.
- **No code, scene, prefab, balance, material or package changes; no test run, Play Mode session, build, APK/hash/ADB/toolchain check in Phase 1.** V5's updated status reports 215 EditMode passes with one transient file-lock failure passing on rerun, and 86 PlayMode passes plus two opt-in skips; these are inherited reports, not tests run by this audit. Phone frame rate, thermals, physical haptics and first-time comprehension remain unmeasured.

### What exists and must be reused

| System | Existing implementation/evidence | Disposition |
|---|---|---|
| Movement/input/collision | `PointerInputAdapter`, `MovementMotor`, one combined CharacterController; pointer ownership, UI exclusion, focus cancellation, fresh-press handling | Keep; change presentation/tuning only where specified |
| Camera | `FollowCameraRig`: perspective support, portrait framing, bounds, SmoothDamp follow, look-ahead | Keep; tune composition, add a bounded reveal offset |
| Collection | Nonalloc scanner, reserved pickup tokens, replenishing `SupplyZone` pools; material-specific meshes | Keep; replace residual cube flight visuals and cargo churn |
| Three-job yard | Durable 6 wood bench; 8 wood + 4 metal awning; 8 wood + 12 metal pavilion; shortcut, Continue, replay/accent/recovery | Keep recipes and save compatibility; expose intermediate construction |
| Districts/helpers | Two funded districts, ten staged sites, two helpers per district, cached waypoint routes, retained-load failure handling | Keep; differentiate presentation and fix post-commit idle registration |
| Economy | Six 30-level tracks, XP to level 60, item/sale/site coins, daily tasks, five tower stages | Keep stored progress; revise visibility/value and excessive uneventful travel |
| Save | `BenchSave`: two checksummed revision slots, staged verified writes, serialized writer; pending mutation retry and recovery | Keep; extend to cross-system reward claims instead of replacing storage |
| UI | uGUI/TMP kit, safe-area anchors, tall-phone fitting, pause/settings/back, popups, HUD coin roll-up/flights | Keep kit; eliminate competing live views and stale sample text |
| Worker | Existing Quaternius CC0 derivative, 3,797 triangles per worker-polish notes; one skin/material; editable source; valid humanoid/hand IK | Repair existing model/textures; do not redownload/rebuild a character |
| Animation | `AC_Worker`, push idle/walk/jog, upper-body push layer, fidget and celebrate; wheel rotation and cargo wobble | Keep; calibrate feet, fix helper carrying pose, add contextual work gestures |
| Feel | Pickup/deposit arcs, scale punch, rings, confetti, sparkles, drop-in stages, shine sweeps, haptics | Retune and consolidate; do not add duplicate effect systems |
| Art | Shared 1024 world atlas and Kenney/KayKit/Quaternius subsets; resource/cart/restoration/yard/zone kits | Reuse/recolour existing mesh families |
| Audio/settings | Generated pickup/deposit/chime tones, generated 8-second music, saved SFX/music/haptics/reduced effects/quality | Keep controls; replace timbres, add actual mixer and usable sliders |
| Services | Real AdMob/UMP, Unity IAP, Firebase already installed; IAdsService/IIapService seams and NoAdsAdapter | No new SDK integration; make prototype providers explicitly no-op |
| Verification | Inventory/save/race/route/animation/UI/economy tests, visual capture fixture, new V5 texture/static-batching checks | Extend affected fixtures; never confuse structural tests with aesthetic/phone validation |

### Recent history: do not repeat these passes

| Commit | Already delivered |
|---|---|
| `73320a5` | Away-duration display, boot idle multiplier, two-hour cap, tall-phone fit |
| `abdb385` | Cargo wobble, pitch-rising delivery, roll-up, goal arrow, celebrations, ad pacing |
| `226aa33` | Durable mutation queue, real IAP, six-track/30-level economy, XP, daily tasks, tower |
| `26989ae` | Quality selection, pooling/instancing preparation, Back handling and safe areas |
| `82e24a6` | V1 perspective framing, warm look, quality tiers, post profile |
| `d71b065` | V2 atlas-baked pack art, ground, props, surroundings |
| `b3a970c` | V3 worker fidget/celebrate, helper uniform and atlas cart |
| `c23a122` | V4 particles, restoration drop-in/shine, rounded UI and rendered icons |
| `54f2658` | V5 static batching, Android ASTC subtarget, Low render scale 0.85, texture/performance checks and final captures; completed outside this audit |

### Technical baseline

| Item | Inspected value |
|---|---|
| Unity | **6000.6.7f1**, revision b22767f04f04 |
| Render pipeline | **URP 17.6.0**, Forward renderer, linear colour space |
| Input | **Input System 1.20.0**, activeInputHandler = 1; direct Touchscreen/Mouse, InputSystemUIInputModule |
| UI | **uGUI 2.6.0 + TMP**; mixed TMP and legacy Text/TextMesh remain |
| Orientation/resolution | Portrait; UI design reference **540 × 960**, width-match on tall phones. Capture fixture **1080 × 2400**. PlayerSettings desktop defaults **1024 × 768** are not an Android target resolution |
| Scenes in build | `Content/Scenes/Bootstrap.unity` → `Yard_001.unity`; five other scenes are art previews |
| Android | IL2CPP/ARM64; minimum API 26, configured target 36, GLES3 selection, frame pacing enabled; development package identity currently `com.asjad.scraptoskyline.dev` |
| High | RP_Mobile_High: scale 1, 4× MSAA, soft 2048 directional shadows, 2 cascades, 75 m shadow distance, half-resolution SSAO and global post; **HDR off** |
| Low | RP_Mobile: scale **0.85**, 1× MSAA, hard 1024 shadows, one cascade, no post |
| Runtime FPS | GameBootstrap initially requests 30; saved GameSettings defaults to High and BenchObjective subsequently requests **60**; Low requests 30. This is a request, not achieved FPS |
| Direct packages | URP 17.6.0; Input 1.20.0; uGUI 2.6.0; Test Framework 1.8.0; Visual Studio 2.0.28; Unity Purchasing 4.12.2; particle/imageconversion modules 1.0.0 |
| Embedded services | Google Mobile Ads **11.7.0**, legacy Google EDM **1.2.190**, Firebase Analytics/App **14.1.0**. GMA declares newer Unity EDM dependency too: retain current lock; inspect actual conflict only if it causes a failure |
| Missing presentation tools | No DOTween/LeanTween, custom gameplay shader, AudioMixer or SpriteAtlas asset found in the inspected project inventory |
| Fonts/audio | Existing kit uses bundled TMP/default font paths; legacy views use LegacyRuntime.ttf. Authored commercial-quality soundtrack/SFX files are not present |

Installed/resolved transitive dependencies remain governed by `Packages/packages-lock.json`; this plan does not migrate engine or package versions.

## 2. Brutally Honest Review

These are evidence-based criticisms, not a claim that automated authorship can be detected from art.

| Finding | Evidence and player consequence | Fix |
|---|---|---|
| **The HUD is the main object on screen** | Huge white job/cargo cards, XP, NEXT strip, Daily button and mid-playfield ad button surround a very small worker. It resembles a generic UI template sitting on a game | A1/A4: compact shared HUD; reserve ≥70% unobstructed height for play |
| **Colours have no spending hierarchy** | Acid-bright grass, gold upgrade floor, turquoise hire circles, orange ads and gold rewards all compete. Existing global saturation +16 and contrast +14 amplify this | A2/A3: muted surroundings; gold reserved for actual earnings |
| **The world mixes incompatible kits** | Fantasy stalls/flags, industrial scrap, suburban props and modern tower exist together without a strong common silhouette language | A1: reclaimed neighbourhood kit grammar; remove decorative medieval/fantasy flourishes |
| **Street labels look like debug overlays** | Ground-plane TextMesh recipes overlap pads/props; repeated teal diamonds do not explain build/sell/hire/upgrade functions | A4/D2: one context label, icon silhouettes and per-purpose ground symbols |
| **The title promises a skyline that the player rarely sees** | Camera is close to a flat sequence of identical 18×22 plots; tower area begins as an empty slab. Background buildings are already colourful independent of progress | D3/E1: honest city overview, unfinished silhouettes and physical landmark growth |
| **The worker loses the silhouette contest** | Thin limbs and small head disappear at current gameplay scale. V5 close-up shows neck/jacket/skin breakup despite earlier polish; exact UV/mesh/retarget cause needs isolation | B1: repair source, enlarge readable workwear/hat/glove cues, compose at phone scale |
| **Helpers carry a prop with a pushing pose** | HelperWorkforce reuses the push controller with grip IK disabled and a chest-front cargo mesh | B2: actual carry upper-body pose, normal free-hand idle/walk |
| **Animation coverage is narrow** | Idle/walk/jog/fidget/dance exist; pickup/hammer/carry/recoil and contextual hop/land do not | B2/B3: contextual, interruptible actions; no unrelated jump/combat mechanic |
| **Some “polish” is still primitive cubes** | PickupFeedback and DeliveryBuildFeedback create cube flight objects despite proper resource meshes already existing | C1: fly the same wood/metal shapes the player collected |
| **Feedback layers fight or duplicate** | Pickup haptic occurs at acceptance and landing; completion haptics have multiple callers. UIManager has two coin-scale punch mechanisms. WorldFx and older bursts both celebrate | C1: one timed response per event importance, one owner per transform |
| **Reduced effects is incomplete** | WorldFx dust/twinkle emission chooses Reduced at creation; later toggles do not reconfigure existing emitters. Completion still invokes multiple effects | C2/H4: update all live emitters; keep confirmation, suppress motion/overdraw |
| **The speed offer is inaccurate** | Text says 2×; AdMobSettings asset uses multiplier **1.5** | A5/G1: text from the same balance value, or remove the offer in prototype mode |
| **The daily ladder is fiction** | DailyGiftPopup still shows Day 3, escalating amounts and “+1,000 & SKIN”; IdleIncomeSettings actually grants **60 coins/day**, no ladder/skin | A5/E3: render the real flat reward and claim state only |
| **Offline/unlock popups contain template promises** | Prefab buttons still say Collect 450, ad +900; unlock badges say 3 New Jobs/+500 Bonus although each district has 5 sites and no such universal bonus | A5: bind every displayed amount/count or remove it |
| **There are too many UI authorities** | UIManager, hidden YardHud, ProgressHud, YardControls and CartUpgradePad all own overlapping pieces. CartUpgradePad still builds its old panel underneath the kit and says /5 despite 30 levels | A4/H5: one rendered owner per screen; keep needed compatibility APIs without building duplicate panels |
| **“Enter Zone” has a misleading handler** | UIManager.OnZoneUnlockEnterClicked attempts TryHireHelper. CanHire usually prevents it, but navigation should never attempt spending | A5: Enter closes/reveals the district; hiring is an explicit action |
| **Reward persistence is not end-to-end durable** | IdleIncomeService clears pending income/saves claim date **before** UIManager queues AwardCoins into BenchSave. Killing between those writes can lose the payout | H1 first: bank claim debit and wallet credit together |
| **Completed sites register for idle too early** | Yard/district completion handlers call GetRestoredSiteCount while _state still points at the previous snapshot. Count-based pending arrays also assume completed sites form a prefix, which helpers need not follow | H1: derive income eligibility from the newly committed snapshot and stable site IDs |
| **The weaker saves undermine strong claims** | SettingsSave/IdleIncomeService/IapSave delete their only published file before moving temp; IapSave catches write failure and logs it | H1/H2: backups, validated publication and visible failure propagation |
| **The first-session evidence is optimistic** | EconomySimulator assumes routes/overhead; FirstSessionTests inject cargo and teleport to the bench. They prove reward plumbing, not a beginner's 30-second experience | D1: timed fresh-save pointer-driven route; separate unaided human observation |
| **Later progression is quantity inflation** | First park job costs **510 items**; final park bench **918**; tower stages **720–1,440** each. Few new decisions accompany these larger numbers | D2/E2: micro-build milestones and route/value decisions; shorten uneventful gaps |
| **Some paid upgrade levels do nothing visible** | Helper Load rises 3→12 over 30 levels then rounds to integers; many individual purchases change no effective capacity | E2: sell only effective capacity steps while preserving old saved levels |
| **The “months” promise has no content support** | Existing status/simulation says tower ~2.2 h and max upgrades ~3.2 h. Repeating collection with larger prices does not establish D30 retention | E1/E4: real content path after prototype, with observed retention; no invented engagement forecast |
| **Audio is functional test audio** | Single-frequency generated tones and an eight-second C/G/Am/F loop; no material detail, mixer, motion bed or full action vocabulary | F1/F2: tactile material foley, restrained musical progression and mixer |
| **Mobile haptic intensity is currently ignored** | PlatformHapticsDriver uses Handheld.Vibrate on mobile; duration/intensity only affect the gamepad path | C3: platform-aware Android pulses with graceful fallback |
| **The High tier spends more than the style earns** | 4× MSAA + SSAO + long soft-shadow distance + global post; shiny white surfaces can bloom, while reward materials are not HDR emissive | A3/H3: one simple light; shorter shadows; no default SSAO; controlled reward glow |
| **“Pooled/zero GC” is overstated** | Cargo creates/destroys children when counts change, flights allocate MaterialPropertyBlocks, supplies start a coroutine/WaitForSeconds per refill, ShineSweep creates mesh/object per finish, local events perform synchronous file IO | H3: prewarm visual pools, cache blocks, one refill scheduler, queue bounded local logs |
| **Editor counts already exceed old budgets** | Existing Logs/visual/v5_stats.txt: Yard **114 draws/123,035 triangles**, Workshop **129/122,761**, Park **91/110,661**, Tower **57/105,048**; recorder “Batches 0” is not credible proof of zero batches | H3: measure valid counters/frame capture; keep Editor and device budgets distinct |

The four legacy DefaultVolumeProfile missing-script findings are documented historical static-check findings. Determine whether a profile is actually referenced before fixing it; they are not proof of four live gameplay errors.

## 3. Replace the Existing Plan, Item by Item

**Done means existing source, not “never touch again.”** Existing work is retained and receives only the specific delta below. **Removed** means removed from the active backlog, not deletion of historical test/build evidence.

### 3.1 Previous development roadmap disposition

Every task ID in `Docs/Archive/DEVELOPMENT_ROADMAP.md` is assigned here.

| Old item(s) | Disposition in this plan |
|---|---|
| M0.1 | Replaced by this audit and single master backlog |
| M0.2 | Remove serial planning/approval phases |
| M0.3 | Environment exists; only this task's Phase 1/“implement” boundary remains |
| M0.4 | Remove repeated environment/toolchain verification |
| M1a.1, M1a.2 | Done; keep pinned project, assemblies, Bootstrap, settings |
| M1a.3 | Build exists; physical-device observations remain unmeasured, not a gameplay prerequisite |
| M1b.1, M1b.2 | Done; retain pointer/collision contracts |
| M1b.3 | Done with newer perspective camera; tune composition A4, retain input/focus behaviour |
| M2a.1 | Done; do not write another inventory model |
| M2a.2 | Functional; H3 replaces cargo churn/primitive flight meshes, not collection rules |
| M2a.3 | Supplies/full feedback done; ReturnPad now acts as Scrap Market. Rewrite signs/feedback for current behaviour |
| M2b.1 | Done; preserve recipes/dwell; move touched tuning into assets |
| M2b.2 | Done for BenchSave; H1 extends its transaction boundary to idle/gifts |
| M2b.3 | Done for yard, pending rewards and Continue; preserve recovery |
| M2b.4 | Fault tests exist; add cross-file claim interruption case. Phone kill observations remain pending |
| M3a.1 | Done; recipes are partly constants rather than a general content schema. Avoid unnecessary schema rewrite |
| M3a.2 | Done; D2 adds meaningful intermediate visible states to existing parts |
| M3a.3 | Done in existing tests; rerun only if routes/state change |
| M3b.1, M3b.2 | Done; preserve replay confirmation, run IDs, first-clear/accent ownership |
| M3b.3 | Functional; A4/A5 replace duplicate visuals and false text |
| M3b.4 | Shared fixtures exist; cut speculative framework generalization |
| M4a.1 | Functional feedback/settings exist; C/F replace timbre, ownership and timing |
| M4a.2 | Local writer/NoAds exists; services have since been installed. G1 makes disabled providers explicit |
| M4a.3 | Existing validators retained; add only checks for new bindings and claim invariants |
| M4b.1 | Existing regression coverage; H1/H2 add the uncovered failure windows |
| M4b.2 | Keep named-phone performance observations, remove phone-blocks-gameplay gate |
| M4b.3 | Rewrite as focused fixes and measured runtime budget M11; no new hash/receipt workflow |
| M5.1 | Keep small unaided comprehension study; recruitment/outbound messages not part of this task |
| M5.2 | Keep timed uncoached first-job observation in D1 |
| M5.3 | Keep recorded failure reasons; do not declare retention from a ten-person sample |
| M6.1 | Replaced: one style A1, existing art, free-only missing assets; no repeated style approval gates |
| M6.2 | Mostly done by V2/V3; B1 fixes worker surface, D2 fixes construction progression |
| M6.3 | Replace vague UI/audio/VFX refinement with A4, C action matrix, F cue list and checks |
| M6.4 | Affected verification per milestone; full suites only before a new Android build |
| M7.1 | No new provider selection/SDK upgrade. G1 retains interfaces and disabled prototype mode |
| M7.2 | Wallet exists; cosmetic collection/ownership remains a later bounded feature E4 |
| M7.3 | Ad integration exists; G1 prevents unsolicited display/init in hook-only prototype |
| M7.4 | Firebase/local event hooks exist; use D1 events, do not rebuild analytics |
| M8.1 | Later closed-track distribution task, outside this prototype |
| M8.2 | Later observed crash/progression monitoring; no automation created |
| M8.3 | Later actual D1/D7/D30 cohorts with mature denominators; no promised results |
| M9.1 | Later release identity/signing/store readiness, not a visual-polish prerequisite |
| M9.2 | Store art already exists; replace screenshots only after actual visual changes |
| M9.3 | Later release build/update/save/phone checks; no Phase 1 build |
| M9.4 | Later publication/rollout action, outside this task |
| M10.1–M10.4 | Later evidence-led monitoring/fix/content/business decisions, not duplicate prototype milestones |

### 3.2 Previous 3D roadmap, sections 2–7

| Old proposal | Decision |
|---|---|
| Buy Base Character/UAL paid source; acquire Downtown/Nature packs | Cut purchases. Existing worker, source clips and eight art pack subsets are enough |
| Import first humanoid/create first controller | Done; use WorkerPolished, AC_Worker and current Avatar |
| Split acceleration/braking and smooth facing | Done; actual motor now has 24 acceleration, 36 braking, 720°/s turn |
| Feed locomotion from actual displacement | Done; fix residual foot calibration rather than reimplement motor |
| Hand IK/cart sockets | Done; retain contact, fade for authored gestures |
| Distance-driven wheels and bed-aligned cargo | Done; pool cargo and keep wheel/socket contracts |
| “Preserve fixed orthographic camera/no zoom” | Superseded by existing perspective V1. Keep perspective; bounded nonessential reveal only |
| Additional plants/props | Cut bulk additions; reduce existing visual noise |
| Android trials plus hashes/approval stages | Remove repetitive packaging ceremony; M11 measures affected workload |
| Deferred carrying/building animation | B2/B3: existing rig, concrete helper carry and short pad gesture |

### 3.3 Previous asset-production inventory

| Old IDs | Keep / exact replacement |
|---|---|
| MOD-01 | Existing worker; B1 repairs neck/workwear and strengthens readable head/boots/gloves |
| MOD-02 | Existing cart; retain mesh, four wheels, bed and grip sockets |
| MOD-03, MOD-04 | Existing wood/metal; use those meshes for flights too |
| MOD-05, MOD-06, MOD-07 | Existing restoration pairs; split visible seat/frame/roof/planter groups for D2 |
| MOD-08 | Existing shortcut; one 0.3 s visual clear/open cue, collision follows committed unlock |
| MOD-09 | Existing ground; A2 replaces noisy grass and oversaturated colour |
| MOD-10, MOD-11 | Existing boundary modules; retain routes, remove redundant decoration |
| MOD-12, MOD-14 | Existing supply bins/signs; replace text clutter with wood/metal pictograms |
| MOD-13 | Rewrite as current Scrap Market; never describe it as a free discard-only station |
| MOD-15 | Existing pad geometry; purpose symbols and neutral inactive state |
| MOD-16 | Existing plants; keep inside pavilion silhouette/triangle budget |
| MOD-17 | Remove further bulk dressing; use the current subset |
| ANIM-01, ANIM-02, ANIM-03 | Done; B2 calibrates current clips/controller |
| ANIM-04 | Existing assembly feedback; D2 adds committed partial build states |
| ANIM-05 | Existing shortcut state; add only the missing visual transition |
| ANIM-06 | Existing arcs; C1 replaces cube visuals and duplicate motion owners |
| ANIM-07 | Existing overlays; A4/M5 supplies precise press/panel motion |
| ANIM-08 | Celebrate exists; reuse and shorten/contextualize it |
| SURF-01, SURF-02 | Existing shared atlas; A2 remaps colour roles, no new PBR map stack |
| SURF-03 | A4 purpose icon + count, one shared graphic family |
| SURF-04 | Existing two accents; E4 later adds owned cosmetic choices |
| SURF-05 | Existing URP look; A3 reduces overprocessing and isolates glow |
| SURF-06 | D2 thresholds map existing authored part groups; not one part per item |
| SURF-07 | Retain balance assets/IDs; new tunables in SOs, no blanket content-framework rewrite |
| UI-01 | A4 compact HUD |
| UI-02 | Done; preserve joystick and pointer ownership |
| UI-03 | A4/D2 one contextual requirements card |
| UI-04 | C matrix: full-cart/invalid-load cue with clear Market destination |
| UI-05 | Existing Continue; D1 removes interruption overload without changing save semantics |
| UI-06 | Existing completion/accent picker retained |
| UI-07 | Existing settings; add real sliders and Reduced Motion/Effects access |
| UI-08, UI-09 | Existing confirm/recovery retained; H1/H2 extend failures, never auto-reset progress |
| UI-10 | Existing skin; reuse shapes, consistent radius/shadow/press animation |
| UI-11 | Asset #2 Nunito; one TMP family |
| UI-12 | Existing wallet; E4 cosmetic shelf later, no second currency |
| UI-13 | Replace old +20 assumption with a quoted real amount via existing ad port |
| UI-14 | No new consent UI; disabled prototype providers, later provider-owned live flow |
| UI-15 | Keep required notices beside source; existing CC0 packs do not require a new credit screen |
| VFX-01, VFX-02, VFX-03 | Already present; retune using C1 rather than add another pool |
| AUD-01, AUD-02 | Asset #4 wood/metal foley, 3 variants each |
| AUD-03 | Material-specific delivery tick, pitch ladder |
| AUD-04 | Gentle full-cart cue once per blocked entry |
| AUD-05 | Rewrite as sale cue in gameplay, discard cue only in standalone legacy fixture |
| AUD-06 | Gate latch/clear cue |
| AUD-07, AUD-08 | Small completion chord, bigger district/tower layer |
| AUD-09 | Quiet motion bed; disable if repetition is audible at normal phone volume |
| AUD-10, AUD-11, AUD-12 | Asset #3 click/confirm/reject |
| AUD-13 | Asset #5 optional loop; existing generator remains until replacement is ready |

Other old documents are classified in Appendix A. Every “improve UI”, “add polish”, “make it fun”, “add retention” and duplicated “integrate the kit” instruction is retired as an executable item. Only specification IDs A1–H5 and the roadmap below define new work.

## 4. Master Specification

Each row states **exact output → player result → Unity implementation → verification**. All durations, amplitudes, rates, costs, caps and thresholds below are **initial tuning**, authored in ScriptableObjects when implemented. They are not device measurements.

### A. Art direction — reclaimed toy city

**A1. One style: bright, rounded, miniature urban restoration.** Matte, bevelled shapes, broad paint panels, warm paving, controlled teal workwear, friendly chunky props. “Discarded pieces become a place people care about” is the visual story. Use the readability and material restraint of polished casual builders; borrow no competitor branding/assets/layouts.

| ID | Exactly what | Why the player cares | Unity build | Done when |
|---|---|---|---|---|
| A1 | Preserve current cart/worker/building identity; remove spikes, decorative fantasy banners and arbitrary tiny props from the near route. Rounded wood edges, chunky beams, short fences, broad roof planes, opaque glass | The city feels authored rather than assembled from unrelated free packs | Edit WorldKitDesigns/Props/Surroundings and existing kit meshes in place; keep GUIDs/collider wrappers. One world atlas, one worker material per variant | Four district views share roof/trim/edge treatment; no route narrowed or pickup hidden; foreground hero readable at 360 px width |
| A2 | Exact palette below; background detail quieter than interactables; grass becomes broad low-noise patches, not neon photographic-looking noise | Gold/green/blue rewards become immediately legible | Extend WorldArt/WorldLookSettings and a small UI theme SO; update texture-generation swatches and existing materials. Stored palette is the authority | Material/icon swatches match table before lighting; grayscale view preserves worker/pad/resource separation |
| A3 | Warm directional light; limited shadows; selective reward glow; no SSAO by default | Parts read as solid toys while the phone spends frames on movement | Edit existing High/Low pipeline/profile and WorldLookSettings, not a new lighting framework; details below | Ordinary surfaces do not halo, rewards visibly glow on High, Low preserves meaning without glow |
| A4 | Compact HUD, one goal, clear pad purposes, consistent buttons/font/transitions/safe area | More game is visible; each tap has an obvious result | Reuse Resources/UI prefabs and UiSkin. UIManager owns rendered HUD/screens; ProgressHud owns progression data/events/temporary effects, not a second goal bar. CartUpgradePad owns occupancy only | No two rendered goals/panels overlap; correct at 320×568, 360×800, 540×960 and 1080×2400 with simulated top/bottom insets |
| A5 | Replace every stale promise/number in daily/offline/unlock/upgrade/boost screens; Enter Zone never attempts hiring | Rewards and prices can be trusted | Bind from IdleIncomeSettings, quoted claim, ZoneDefinition.sites.Length, CartUpgradeBalance and AdMobSettings. Delete unsupported reward ladder/badges | At 60-coin gift and 37-coin offline quote, every caption/button shows the same real values; no skin/500-bonus claim; boost text matches 1.5× if enabled |

#### A2. Exact palette

| Role | Hex | Usage rule |
|---|---|---|
| Sky/background | **#DCEFF5** | Main camera background, distant haze |
| Distant city | **#A6C3CC** | Low-contrast silhouettes, no emission |
| Ground/grass | **#91AE82** | Calm green; shadows #66806B |
| Path/plaza | **#E9DDC3** | Warm matte neutral |
| Unrestored scrap | **#7F8C91** | Cool dusty state, brown wood remains recognizable |
| Building body | **#F4E8CF** | Warm walls |
| Building secondary | **#DA8C70** | Terracotta panels/brick |
| Roof/worker/cart | **#247E83** | Theme teal, darker than reward cyan |
| Timber collectible | **#D88C4A** | Orange plank shape; bright end grain #F3BE7C |
| Metal collectible | **#69AFC4** | Angled strapped ingot; dark strap #31536A |
| Reward gold | **#FFD34E** | Coins, earned value, milestone highlights only |
| Reward lime | **#A9F264** | New ownership/success burst accent, never grass |
| Reward glow blue | **#68E1FF** | XP/unlock glow, not general scenery |
| UI primary | **#137F82** | Primary action; white caption |
| UI secondary | **#D9E9E7** | Secondary button; dark caption |
| UI panel | **#FFF9EF** | Warm off-white, not glaring pure white |
| UI text / muted | **#183746 / #4D6470** | Dark readable text; no low-contrast gold body text |
| Success | **#20875D** | Status/checkmark plus shape/text, not colour alone |
| Warning | **#C77721** | Capacity/insufficient material, no full-screen orange floor |
| Error | **#BA4A4A** | Save/rejection message, paired with explanation |
| Disabled | **#B8C5C9** | Clearly noninteractive state |

Keep saturation highest on actual earned value. Coin piles stay gold; upgrade pads use teal plus a wrench, markets use a coin-arrow, hire pads use a worker-plus, build pads use a hammer. Restrict coloured paint to the pad rim/symbol; no huge cyan/yellow discs.

#### A3. Lighting/performance recipe

- Keep the current 35° FOV/50° pitch as the starting camera, then frame worker+cart to **12–16% of safe screen height** without clipping supplies. Tune framing in a CameraPresentationSettings SO. Follow stays on gameplay root, not bobbing bones.
- Sun starts at rotation **(48, -38, 0)**, colour **#FFF0D8**, intensity **1.15**, shadow strength **0.60**. Soft ambient fill; no realtime local lights or reflections.
- High starts at **2× MSAA**, one **1024** shadow map, one cascade, **25 m** shadow distance, no SSAO. If a shadow edge fails readability, test 2048 before adding a post effect. Low keeps render scale **0.85**, hard/short shadow or shared contact blob; avoid shadowing small debris.
- White balance temperature **+4**, tint **0**, contrast **+6**, saturation **+3**, exposure **0**; vignette **off** in gameplay. It darkens corners containing routes and does not earn its cost here.
- **Bloom is brightness-based, not an object-layer filter.** Current HDR-off + threshold 0.95 can bloom ordinary bright surfaces. High reward-only treatment: HDR render target, world output bounded below threshold, reward emission **2.5–3.5**, bloom threshold **1.2**, intensity **0.18**, low-quality filtering/downscale. No dirt, motion blur, DoF or chromatic aberration.
- “Rewards only” must pass an ordinary-white-building test. If isolating brightness is unreliable or HDR+bloom misses the frame budget, turn bloom off and use the existing pooled additive reward halo/sparkle. Low always uses that cheaper equivalent. A layer mask alone does not solve bloom selection.
- These are proposed starts; pick final values from the same four views plus active pickup/unload. Verify CPU/GPU cost, not only prettier stills.

#### A4. UI layout and motion contract

At a **540×960** design reference: outer inset **16** units, gap **8**, corner radius **18**; button bevel/shadow **3** units. Show one **52-unit** top row (coins + compact level/XP + pause), one **72-unit** goal card, and one **60-unit** bottom cargo strip. Persistent UI occupies at most **25% of safe height**, leaving **≥70%** clear height after spacing. Daily/album access becomes a small top-row/context entry, not a floating orange button. Routine ad offers have no permanent central button.

One goal card displays **remaining** material icons/counts; pad-level contextual details repeat the same model only when near the active pad. Inactive sites show a silhouette/name, not a ground paragraph. Hide redundant “NEXT” prose. Tower context must actually render tower goals rather than leaving the park job card active.

Use **Nunito SemiBold/Bold/ExtraBold**, body **20**, button **22**, heading **28**, currency **28** reference units. Do not shrink essential text below **18** to fit. Buttons have a **64×64 reference-unit** minimum hit area and are checked for **≥48 dp** physical targets on the selected phone; Close has a large invisible hit rectangle. Long district names use a two-line **full-width** title or separate compact badge, not tiny wrapped text inside a pill.

Use existing rounded sprites, reduce white gloss, render all resource/upgrade icons in the same three-quarter style; do not import a second icon pack. Glyph + silhouette + label communicates status without colour.

Press: scale **1→0.94 over 0.06 s**, release **→1 over 0.12 s OutBack**, disabled buttons do not bounce. Panel: scale **0.96→1** and alpha **0→1 over 0.18 s OutCubic**; close **0.12 s**. Logical input blocking changes immediately, animations remain cancellable. Menus use unscaled time; world effects use game time. Reduced Motion uses alpha-only **0.10 s**. Preserve the existing Back/focus fresh-press semantics and confirmed replay/reset flows.

### B. Character and animation

| ID | Exactly what | Why | Unity build | Done when |
|---|---|---|---|---|
| B1 | Repair neck/shoulder UV/skin breakup; teal work jacket, broad cuff/glove/boot shapes, simple safety hat, distinct hi-vis helpers | A recognizable little builder becomes the hero | Inspect existing WorkerPolished mesh, bindposes, UVs and workwear texture against base FBX/Blend; repair derivative, not Avatar. Hat attaches to head bone, one combined material where practical; ≤4.5k triangles including gear | No skin-colour shards or torso holes during idle/push/turn/celebrate in High and Low, close-up and gameplay view |
| B2 | Keep push blend tree; calibrate stride; helpers use carry pose; breathing/head glance/fidget with restrained variation | Movement feels connected to the ground and helper work makes sense | AC_Worker base locomotion + existing push layer; one masked carry/work layer where needed. Actual planar velocity drives Speed; gait-specific reference stride rates replace one guessed global rate | Hand contact ≤1.5 cm when pushing; flat-ground foot drift ≤3 cm over planted interval at slow/base/max travel; blocked worker settles in ≤0.15 s; no pushing arms on carrying helpers |
| B3 | Add short pickup/release/build/recoil/hop-land gestures listed below; preserve existing celebration | The worker reacts to the job rather than just dancing beside it | Reuse source UAL clips where suitable; author missing poses on existing rig. Short crossfades, movement interrupt, layer weights/hand IK fade. Animation never delivers materials or grants coins | Every mapped event plays once, yields to movement ≤0.1 s, leaves collision/save state unchanged and returns to an exact rest pose |

**Root motion stays OFF.** CharacterController remains the sole movement authority. No Rigidbody trailer, root-motion displacement, new jump control, combat, health or failure economy.

| Required action | Existing / exact planned use | Timing and contact rule |
|---|---|---|
| Idle + small variations | Existing breathing push-idle and Fidget; add head-look/weight-shift variation | First fidget after 5–8 s, then 9–14 s; hands remain at cart unless intentionally released |
| Walk | Existing push-walk | Speed/stride phase calibrated at slow and base speeds, not input magnitude |
| Run | Existing push-jog | Blend to jog at higher actual speed; no sprint animation unrelated to a loaded cart |
| Jump / land | Small **celebratory hop** on a major milestone; presentation only | Visual pivot rises ≤0.12 m for ≤0.40 s, soft landing squash; controller/cart do not leave ground; skipped while moving |
| Pick up | Brief arm/shoulder magnet-pull gesture on a **batch**, not one full-body bend per item | ≤0.22 s masked gesture; throttle ≥0.4 s, cancel if moving; collection remains immediate |
| Carry | Helpers' chest-height hold + normal carry walk; player continues to push cargo in cart | Reuse carried prop socket; matching arm pose, no palm/prop separation |
| Build / hammer | Two quick taps with a simple game-owned hammer during a stationary delivery batch | ≤0.6 s; release push IK, feet fixed; gesture cancels on drag; progress remains commit-driven |
| Celebrate / level-up | Existing celebration shortened to one readable cheer plus optional hop | 0.8–1.2 s; movement always wins; no replay on load |
| Fail / hit | Gentle head-shake/shoulder recoil on a rejected action or newly blocked push | ≤0.18 s, throttle ≥1 s; visual child only. Never punish the player or play it continuously against a wall |
| Land secondary motion | Jacket/hat/upper body settling and existing cart-load wobble | Visual-only squash max 4%; steady pushing does not wobble every bone |

Author action transitions with **0.08–0.12 s** crossfades. Phase-align walk/jog foot contacts. Keep one controller and at most one extra masked action/carry layer; do not add Animation Rigging/Cinemachine solely for this plan. Existing UAL Standard source is already in the repo: inspect actual available clips before requesting anything.

### C. Game feel — one coordinated stack per action

**C1:** Reuse PickupFeedback, DeliveryBuildFeedback, UIManager coin pool, WorldFx, RestorationFx, InventoryStackPresenter and ProgressHud. Each handles its existing role; add no generic “juice framework.” Replace cube flights with the existing resource meshes. One presentation event owns each effect and transform.

**C2:** Use DOTween free for discrete UI/object motion: press/panel/card, flight progress, counter roll, drop-in, bounce, shine and reveals. Keep Animator for skeletal animation, ParticleSystem for emitters, and motor/camera follow for continuous simulation. Reuse/prewarm tweens and pools, kill/reset safely on reuse/disable/reload. Tweens do not write saves, spend money or unlock anything.

**C3:** Existing HapticsController remains the throttle/settings owner. PlatformHapticsDriver uses supported Android duration/amplitude pulses, capability checks and fallback; no additional SDK. Light **18–25 ms**, medium **40 ms**, big **60 ms** initial values; fallback may not distinguish intensity. One pulse per batch with ≥**0.10 s** interval, never acceptance + landing twice.

| Player action | Visual/object feedback | Camera / haptic | Audio |
|---|---|---|---|
| Tap button | 0.94 press, 0.12 s release, 8% local highlight; disabled gives text explanation | No shake; light only on successful purchase/claim, not every navigation tap | Quiet click; confirm on success; soft reject on failure |
| Drag/move/stop | Existing rolling wheels, ≤3° visual body lean, dust on dirt only; load settles over 0.2 s | Keep smooth root follow/look-ahead; no routine shake | Low wheel/step bed, fade in/out 0.1 s; no haptic |
| Collect wood/metal | Actual resource flies to the cart **0.22 s**, 1.1 m arc; stack squash **1.08/0.94** settles **0.18 s**; 2–4 material-coloured sparkles. HUD quantity changes on acceptance; flight is cosmetic | No shake; one light pulse per accepted batch | Wood thunk vs metal clink, 3 variants, pitch **0.96–1.04**, cue cooldown **0.08 s** |
| Cart full / wrong material / insufficient coins | Local capacity rim amber **0.3 s**; single “Cart full — sell or deliver”/missing-material label; no red screen flash | No shake; one light rejection pulse per entry | Soft dull tick; no success sound |
| Deliver/build | Actual wood/metal arcs **0.24 s**, stagger **0.04 s**; icon/remaining count tick; the next committed build segment snaps into its authored socket **0.20 s** | No per-item shake; light pulse at batch end | Short material ticks; rising pentatonic steps capped at 5, reset after **0.7 s** |
| Sell scrap | 3–5 pooled gold coins fly **0.35 s** from market to counter, one +amount label, counter rolls **0.25–0.5 s**, punch **1.08** once | No shake; light batch-end | Sale tick + one coin chime, not a chime per flying coin |
| Finish a site | Last part lands, **1.06** bounce **0.25 s**, single shine **0.35 s**, ≤24 confetti + one ground ring. Building remains visible throughout | Optional camera offset ≤**0.04 m / 0.12 s**, medium pulse; Reduced Motion disables offset | Impact + short warm 3-note completion chord |
| Buy upgrade / hire helper | Cost debit and before→after stat after successful commit, icon punch **1.12 / 0.2 s**, worker cheer or helper wave, no duplicate coin credit animation | Medium once; no camera cut | Ratchet/confirm + small chord; failed save has no success layer |
| Level up | One compact badge expansion, reward coins if actually granted; visible head/body cheer | Bounded **4%** zoom-out/return over **0.9 s**, cancel on drag; medium once | Additional high chord layer; duck music **3 dB** briefly |
| Unlock district | Barrier clears visually **0.3 s**, district name **0.8 s**, reveal **0.7 s**, at most 36 confetti; no fake bonus | Look toward entrance at most **1.2 m**, return **0.4 s**, drag cancels; big pulse | Latch/open + fuller completion layer |
| Finish tower floor / whole skyline | Floor lands; skyline silhouette updates; final spire/flag appears; postcard offer is optional | Floor uses small site stack; final completion uses district reveal, **1.6 s maximum** and tap/drag skip | Floor chord; final 1–1.5 s flourish |
| Claim offline/daily/milestone | Show exact quote → bank commit → coins/counter animation and claimed state | Medium once after commit; never while merely opening popup | Warm coin bundle, no casino/slot-machine sound |
| Change cosmetic / replay | Real preview/equip checkmark; replay confirmation then restored initial pose from new run | No world flash; no replay on ordinary load | Soft equip/confirm; no fake earned reward |

**Verification for C:** trigger each action, then rapidly repeat, pause, close the panel and reload mid-animation. No duplicate reward, growing object count, stuck scale/offset, unreadable numbers or motion surviving Reduced Motion. A successful transfer gets feedback within one rendered frame of published success; uncommitted saves never play success. On slower storage use a neutral “placing” cue, not fake completion.

### D. Core loop and first session

| ID | Exactly what | Why | Unity build | Done when |
|---|---|---|---|---|
| D1 | First wood pickup ≤8 s, bench visible complete target 20–30 s, useful upgrade bought ≤60 s; no gift/shop/daily modal before first upgrade | A new player experiences collection, transformation and increased capability immediately | Reuse TutorialController and current six-wood recipe. Show drag finger then supply→bench→upgrade symbols. Complete tutorial on an actual durable first upgrade, not simply entering its pad. Suppress all competing prompts until then | Fresh-save pointer-driven run reaches each step without injected inventory/teleports; reopen after any step resumes correctly |
| D2 | Every normal unload reveals at least one believable construction change; correct material goes into correct part | Watching the space change is the reward between big completions | Add small SO build-stage bindings to existing parts/meshes. Yard seat/frame/roof groups progress from committed wood/metal; districts reveal groups by 25/50/75/100% with subsegments for larger jobs; tower shows scaffold/column/window substeps within each floor | A 12-item delivery to early sites changes geometry; later no >3 normal full loads without a visible subsegment; reload restores exact stage without celebration |
| D3 | One truthful skyline overview with Yard/Workshop/Park/Tower states; next landmark is visible from early play | The player knows what today's little job contributes to | Extend existing ProgressHud/UIManager with a compact City entry; use fixed camera poses or cached thumbnails of actual existing world, no large scene copy/live per-frame RenderTexture. Overview reads committed site/tower state | Unbuilt sites show silhouettes, built sites stay built, unlocking changes exact card/state, returning restores camera/input |
| D4 | Preserve short collect→deliver→upgrade→build loop; no forced modal on routine XP gains | It is easy to do one more useful trip or stop | Route prompts toward the missing material when empty, active pad when carrying useful cargo, Market only for excess/unneeded load. One current-goal model feeds HUD/arrow/context | At empty cart, wrong full load, partial mixed recipe and completed site, every visible guide recommends the same valid next action |

#### D1. Intended first 60 seconds

| Time | What the player sees/does | Why it is rewarding |
|---|---|---|
| 0–3 s | Directly in yard, broken bench and nearby wood silhouette visible; drag-hand cue | Immediate agency, no menu tax |
| 3–8 s | Touch/drag toward wood; distinct planks arc into cart with soft ticks | The toy responds before instructions become necessary |
| 8–20 s | Route symbol changes to bench; six wood visibly become supports then seat/back | First “I made that” moment |
| 20–30 s | Bench finishes, local cheer/coins, next task previews; one clear Continue if required by current state | Reward remains in the world, not behind a full-screen overlay |
| 30–45 s | Visit upgrade pad; show Capacity **12→13** at its real six-coin initial cost, or a clearly explained alternative | First purchase is concrete and affordable from actual earnings |
| 45–60 s | Collect again with new capacity/speed, see awning framework and locked street silhouette | A short-term next trip and a longer-term skyline goal are both visible |

No automatic performance claim: these are targets for the real route. Existing simulator results (~6 s first reward) assume ideal collection/travel, while existing FirstSessionTests teleport; neither is an unaided-user measurement. Keep economic simulation as a regression aid, add a real movement route, then observe **5 new testers**: initial target ≥4/5 finish bench without spoken help and ≥3/5 voluntarily start the next job. Record actual times and confusion; this is a tiny comprehension sample, not a retention estimate.

Do not silently increase recipes on existing saves. If a later balance changes required amounts, use a versioned migration and preserve completion/paid progress; prefer adding visible subsegments before changing totals.

### E. Honest retention

The current three districts/tower provide hours, not months, of authored goals. The two-week prototype can test whether the loop deserves more content. It cannot demonstrate D30 until players have had 30 days with it.

| ID | Exactly what | Player reason to return | Unity build | Verify |
|---|---|---|---|---|
| E1 | City restoration overview: **13 sites + 5 tower stages**, separate finished skyline view, saved district completion | Ownership of a place with a finish line | Derive overview from BenchSnapshot/zones/progress; one named finish per site, not a second XP currency | Cards/counts equal actual built structures; finish never depends on ads; city remains finished when the app restarts |
| E2 | Keep six tracks, present Player/Workforce/Income groups and exact effective before→after values. No charge for unchanged rounded capacity. Show cart visual changes at capacity 18/24/30 and helper efficiency on real workers | Choices change how the next trip works | Use existing CartUpgradeBalance. For Helper Load, offer the next level threshold that raises rounded capacity, quote summed costs of crossed levels, atomically advance stored level; preserve old saved levels. Gates show actual paid amount and next district, not fake timers | Compare equal-budget choices; capacity/movement/workforce each produce a measurable different route/time result. Every offered paid bundle changes an effective value and survives reload |
| E3 | Keep honest **60-coin once-per-UTC-day gift**, 3 daily goals, real two-hour offline cap. Return screen shows exact away duration, rate, cap and quoted claim | The finished city helps on the next visit without demanding a streak | Reuse IdleIncomeSettings/ProgressionBalance after H1. Generate only tasks reachable from current content/unlocks; if all sites complete, use sales/deliveries/upgrades only where possible or a clearly optional replay. No daily modal before tutorial completion | No seven-day ladder/skin promise; skip three days without losing ownership/multipliers. Clock rollback yields no extra claim. All-maxed/completed saves still receive attainable goals |
| E4 | Later collection shelf: existing 13 restoration postcards plus **4 game-owned cart paint choices**, first supplied by existing accent entitlement; preview/owned/equip states, no random loot | Players can finish a visible collection and personalize their builder | Small CosmeticCatalog SO, stable IDs, append owned/equipped fields to durable snapshot. Reuse current materials/meshes. Prices in SO; no second currency or random crate | Every displayed card corresponds to real content; coin purchase+ownership atomic; no repeat charge; equip persists; unowned preview never pretends to be earned |
| E5 | Later weekly community commission: choose **one of two** material/sales goals for the week; completion awards a real decoration/coins; archive allows unclaimed earned reward later | A different route choice with a finite goal, no forced daily login | Reuse progression evaluator; weekly key/progress/claim IDs in same save, WeeklyGoalDefinition SO. Two example goals: sell 120 scrap or deliver 80 wood; tune from observed session data | Week boundary cannot erase an earned claim; same week cannot reward twice; no unreachable repair goal after city completion; declining has no penalty |
| E6 | Later City 2 “Harbour Works”: first small authored district, five structures, new route shortcut and alternative material sequencing; keep City 1 permanently complete | New places and route decisions justify another week | Current validators/save arrays hard-code 2 districts/10 sites: first migrate fixed arrays to stable city/district/site IDs with old-save fixtures, then reuse content bindings. First Harbour slice: dock bench→crane frame→warehouse awning→walkway→beacon; use existing kit geometry, no new resource currency | Old city save loads identically, switching cities never resets it; all five new sites completable, shortcut reduces a measured route, no empty “coming soon” play button |

**Priorities:** E1/E3 are prototype work; E2 is a bounded refinement if time remains. E4–E6 are explicitly sequenced later work, not disguised promises for the two-week deadline. No energy, loss of streak, forced login, push reminder, fake scarcity, fake player count, random paid reward or escalating recipe grind to fill a calendar.

Retention measurement later uses existing local/Firebase seams, versioned cohorts and real first meaningful build/return times. Compare voluntary return and stop reasons before increasing content quantity. Do not label longer sessions “better” if they are caused by slow travel or saving.

### F. Sound and music

| ID | Exactly what | Why | Unity build | Done when |
|---|---|---|---|---|
| F1 | Tactile wood/metal/stone foley plus soft musical completion layers; full cue table below | The player hears materials turning into a place | AudioCueCatalog SO points to selected CC0 clips; reuse existing coordinators/sources, bounded one-shot pool, no per-pickup source creation | Different materials identifiable with screen hidden, no harsh stacking at max collection speed, no clipped completion peaks |
| F2 | Optional warm instrumental at **90–105 BPM**, plucked/mallet melody, light bass/brush percussion, no vocals; one **32–64 bar** seamless gameplay loop or two compatible shorter loops | The city feels relaxed over repeated sessions | Replace MusicTrackGenerator default clip with imported loop once supplied. Reuse BackgroundMusicController, crossfade **0.5 s**; same track quieter in settings/menu, no separate menu track needed | Five loop joins have no click/gap; 10-minute listening pass is not fatiguing; music does not drown out collection |
| F3 | One AudioMixer: Master → Music and SFX; SFX → Gameplay/UI/Ambience. Saved music/SFX sliders, mute toggles and pause/major-reward ducking | Players control fatigue and can hear key results at any volume | `Content/Audio/Mixer/AM_ScrapToSkyline.mixer`, exposed MusicDb/SfxDb; slider 0–1 maps to dB with silent floor, apply after startup. Keep existing GameSettings fields | Changing Music never changes SFX; mute/volume survives restart/replay; no cue bypasses mixer; no double gain from source+bus settings |

| Cue ID | Trigger / supplied source | Variations / mix |
|---|---|---|
| UI_Click, UI_Close, UI_Confirm | Enabled button press, panel close, successful choice; Kenney Interface Sounds | 2 click variants, quiet, no pitch variation on melodic confirm |
| UI_Reject | Insufficient material/coins or unavailable action | One gentle short tick, visual reason remains |
| Pickup_Wood | Accepted batch landing; Kenney Impact Sounds woody tap | 3 variants, pitch 0.96–1.04 |
| Pickup_Metal | Accepted metal batch landing; Impact Sounds light clink | 3 variants, shorten ring tail |
| Cart_Full | New blocked-full entry | Soft thunk, ≥0.75 s cooldown |
| Delivery_Wood / Delivery_Metal | Successful banked transfer | 2 variants each, capped 5-step musical rise |
| Build_Part | A subassembly reaches its final socket | Soft wood/stone impact, maximum one per subsegment |
| Build_Hammer | Cosmetic hammer tap during delivery | 2 light tool taps, never extra reward |
| Market_Sell | Banked scrap sale batch | Short clink; one UI coin-arrival chime per batch |
| Upgrade / Helper_Hire | Banked purchase, spawned helper wave | Ratchet + confirm; pitch variation only on foley |
| Gate_Open | Shortcut/district barrier clears | Latch + short wood/metal movement |
| Site_Complete | Normal site finished | Impact + 3-note chord, ≤0.8 s |
| Level_Up | New level committed | Higher chord layer, music ducks 3 dB for 0.5 s |
| District_Unlock / Tower_Complete | New district / final spire | Completion chord + short airy accent, ≤1.5 s |
| Offline_Claim / Daily_Claim | Banked quote/gift | Coin bundle + confirmation; opening screen silent |
| Cosmetic_Equip | Real owned item equipped | Soft switch + confirm |
| Replay_Confirm / Save_Error | Confirmed replay / failed durable operation | Confirm / gentle warning; no success on failed write |
| Cart_Move / Step | Moving above low speed | Optional quiet loop/frequency-based steps, 0.1 s fades; remove if repetitive |
| City_Ambience | Optional distant workshop/birds for completed districts | Nice to have only; quiet, sparse, no new sound pack required |

SFX import: mono except deliberate stereo flourish, **Decompress On Load**, normalize/trim offline, 44.1/48 kHz source; ADPCM for appropriate longer foley or Vorbis for longer effects after listening. Music: stereo, Vorbis, Streaming, no forced mono; loop boundaries verified in the actual imported clip. No live audio generation after the imported palette is ready; keep generated tones only as the existing fallback while missing assets are skipped.

### G. Monetisation-ready structure — hooks only

**Existing reality:** SDKs are already installed. Do not “integrate AdMob/IAP/Firebase” again, uninstall them speculatively, upgrade them, or replace functioning service contracts.

| ID | Exactly what | Why | Unity build | Done when |
|---|---|---|---|---|
| G1 | Explicit **prototype no-op providers**; no ad/store/network initialisation from gameplay composition in that mode | Polish testing stays uninterrupted and offline-capable | Add a provider-mode SO used by existing InitAds/InitIap/analytics entry points; use NoAdsAdapter and a small unavailable IIapService implementation. Preserve live adapter code behind the composition switch | Fresh prototype session raises zero SDK init/show/purchase calls; unavailable providers never block movement/save/claims; installed packages unchanged |
| G2 | One natural future placement: optional double **quoted offline amount**, with equally visible plain Collect. Later optional restoration bonus in a dismissible panel | Player chooses a useful bonus without losing the base reward | Existing IAdsService placement IDs, durable claim ID/quote and exactly-once bonus flag; provider result cannot replace a quote with newly accrued earnings | No-fill/close/duplicate/late callback returns to play; base can always be collected; double payout equals the advertised quote ×2 once |
| G3 | Future cosmetics and existing Remove Ads entitlement; preserve owned Starter Pack; no new power sale or consumables in prototype | Fair purchases do not determine completion | Existing IIapService/IapSettings, durable cosmetic ownership and real localized metadata. Hide all buy controls in no-op mode; never show a fabricated price | Owned entitlements survive mode toggle/restart; restore grants once; no UI says a purchase succeeded until durable entitlement/grant succeeds |

Interstitials are disabled in the hook-only prototype. Existing Remove Ads continues to mean no interstitials when live mode is later used; do not quietly redefine ownership. Disable auto-expiring promotional cards; dismissing an offer must not imply a fake “last chance.” Production privacy URL remains a placeholder and receipt validation is disabled: these are later release obligations, not solved by this art task.

### H. Technical quality

| ID | Exactly what | Why | Unity build | Done when |
|---|---|---|---|---|
| H1 | Bank idle/site/daily claims and wallet in one durable revision; stable site eligibility; migration from idle-income.json | Earned progress survives interruptions and real rewards are trustworthy | Extend BenchSnapshot additively with idle/gift data and imported-legacy flag. Calculate accrual/claim on a candidate, then publish wallet+claim together via BenchSave. Map 13 known site IDs explicitly; legacy import commits once before old file is archived | Interrupt before prepare, staged write, publish and UI acknowledgement: claim is either wholly pending or wholly credited once; repeated taps/reloads never lose or double coins. Completion idle eligibility equals newly committed site mask |
| H2 | Verified backup/recovery for settings/entitlements, no swallowed write failures or unsupported-schema reset | Sound choices and purchases do not randomly vanish | Reuse the existing slot/verified-publication pattern narrowly; backups around published files, validate types/ranges/version and surface failures to caller. Keep last good data and original corrupt/too-new file | Truncate either file, fail move/flush or simulate no space: previous valid state loads, purchase callback does not report durable success on failed entitlement persistence |
| H3 | Target 60 FPS on the selected mid-range Android; reduce known allocations/draw/overdraw workload before effects grow | Collecting stays responsive and battery/heat remain reasonable | Pool/cap cargo at 12 representative meshes with true quantity in HUD, reuse real resource flights, cached property blocks, prewarmed shine quad, fixed refill scheduler, bounded buffered local events; static-batch existing immobile groups only | After warm-up, repeating collection/unload creates no visual GameObjects/meshes/materials or refill enumerators; affected race/route tests pass; measured frame/memory budgets below |
| H4 | Existing settings plus real Music/SFX sliders, haptics, High/Low and accessible Reduced Motion/Effects | Players can choose comfort and battery use | Extend current Settings prefab/controller; settings propagate to all existing emitters/tweens/audio, including those already created. Low = cheaper rendering; Reduced Motion independent of quality | Toggle during active delivery/reveal: no lingering shake, dust/glare or stuck transform; readable progress without audio/haptics/effects |
| H5 | One rendered screen/goal owner; retain simple folder/assembly boundaries and canonical assets | Fewer duplicate behaviours cause fewer confusing regressions | Keep current Studio/Core and UnityRuntime and game assemblies. Canonical runtime UI is Content/Resources/UI; change legacy Content/UI builders to write/refresh that source only when touched; remove obsolete copies only after reference checks. Extract small touched presentation responsibilities from BenchObjective/UIManager, no whole-project rewrite | No duplicate live panels, listener growth or inconsistent goal; current GUIDs/saves retained; actual render/state tests use public seams rather than invisible dummy button aliases |

#### Runtime budgets and measurement rules

| Metric | Prototype target | Verification |
|---|---|---|
| Normal quality frame time | 60 FPS target; active-play p95 ≤16.7 ms; avoid >33 ms stalls during a warmed route | Named mid-range ARM64 device, frame time capture. If unavailable: mark not measured, proceed with Editor checks and send phone checklist |
| Low/battery mode | Stable 30 FPS; p95 ≤33.3 ms | Same route/quality documented separately |
| Draw/SetPass/geometry | Start with ≤100 draws total and ≤30 SetPass in a representative normal gameplay camera frame; ≤100k **rendered** triangles, including shadow passes | Existing capture recorder + Frame Debugger; reject unsupported zero counters. Editor captures are diagnostics, not Android GPU timing |
| Visual budgets | Player ≤4.5k triangles, one skin/material; four helpers reuse mesh; background small details no shadows; cap live opaque/transparent visual counts | Existing asset tests + worst view/full cargo/all helpers/celebration |
| Allocations | Zero per-frame managed allocations from idle presentation/movement after warm-up; no per-item visual/spawn/coroutine churn. Save encoding and actual text changes have separate measured budgets | Profiler allocation call stacks on steady loop; no blanket “whole game zero GC” claim |
| Textures | World atlas ≤1024; worker 512; Android **ASTC 6×6** world/worker, **4×4** critical UI; sprites/no-mips, world mips, Read/Write off for runtime textures | Inspect imported formats/settings; preserve transparent edges/legibility. TMP SDF atlas uses a suitable non-lossy/supported mask format, not forced block compression |
| Sprite atlases | One UI icon/skin atlas ≤1024 per page, padding 4, rotation off; separate TMP font atlas | Reused UI sprites batch without slicing artifacts; dynamic numbers do not rebuild static HUD canvas |
| Memory | Initial Android PSS aim <300 MiB, no monotonic retained growth across ten scene/replay cycles | Record named-device observed peak and equivalent checkpoints; Unity managed memory is not PSS |
| Lifecycle | Last acknowledged banked progress survives tested pause/reload/kill windows; no save reset on load error | Fault injection plus phone checks later; no claim that local storage survives uninstall/device loss |
| Interaction | First useful input <5 s on target phone; no network wait before play | Cold start observation later; Editor bootstrap smoke now |

ASTC is a target for supported devices; retain an ETC2 fallback/distribution variant where needed. Do not assume ASTC avoids decompression on every API-26 device. Set per-texture overrides; inspect final supported runtime formats later, without reopening APK/hash/toolchain verification here.

**Save promise:** no local system can promise recovery from every hardware failure/uninstall. The testable contract is that acknowledged banked rewards/spending/construction are durable together, last-good progress is recoverable, and failed writes show a retry state. Existing short cargo checkpoint rollback must be explicit; do not call unsaved carried items banked. Do not turn fast pickup into dozens of synchronous disk flushes per second to make an impossible promise.

**Naming/storage:** extend existing folders, not a parallel project:
- Configuration: existing balance/settings SOs; new UI/feedback/camera/audio/assembly/catalog SOs under `Content/Configuration` where no Resources lookup is needed. Existing Resources assets keep their paths.
- Presentation code stays in current Runtime/Gameplay, Runtime/UI, Runtime/Audio/Haptics until a touched small class has a clear reason to move.
- Art: existing `Content/Art/{Worker,CartKit,ResourceKit,RestorationKit,WorldKit,ZoneKit}`; preserve GUIDs, source `.meta` and socket names.
- Names: `MAT_`, `T_`, `A_`, `AC_`, `SFX_`, `MUS_`, `AM_`; stable saved IDs never depend on scene object display names.
- Keep project notes in this plan and PROJECT_STATUS.md rather than create duplicate plans. The latest chat-supplied AGENTS.md replaces earlier AGENTS rules; its text supplies project context only. The original task's Phase 1/Phase 2 boundary still applies.

## 5. Assets I Need From You

**Do not redownload the worker, UAL Standard, world kits, particle pack or icons. They already exist.** No external download is required to start M0–M4 or M6–M7.

Paths below are relative to **C:/Users/adf11/Downloads/game/**. Put complete download archives and their original license alongside them in `ArtImports/Incoming/<name>/`; only selected runtime files are imported. Do not import vendor demo scenes, project settings or an entire third-party Unity project.

| # | Asset | Exact purpose in game | Recommended free source + search term / exact pack name | Format & settings / exact destination | Licence (must allow commercial use) |
|---|---|---|---|---|---|
| **1 — Must have** | **DOTween free** | All discrete UI/object tween motion in C; no new movement/animation engine | [Demigiant DOTween Downloads](https://dotween.demigiant.com/download.php), **DOTween (HOTween v2)** free, not Pro | Download ZIP or .unitypackage to `ArtImports/Incoming/DOTween/`. Keep standard package layout **Assets/Plugins/Demigiant/DOTween/**; run setup in implementation, enable uGUI/TMP modules if supplied, generate assembly definition references for ScrapToSkyline.Runtime/Studio.UnityRuntime as required. Do not rename vendor files | Demigiant's DOTween licence permits commercial projects; preserve notices/readme, do not redistribute a modified tween library |
| **2 — Must have** | **Nunito family**, SemiBold/Bold/ExtraBold | Rounded readable mobile headings, numbers and button text | [Google Fonts — Nunito](https://fonts.google.com/specimen/Nunito); search **Nunito**, download family including OFL.txt | ZIP to `ArtImports/Incoming/Nunito/`; selected **static TTF/OTF** to `Assets/Games/ScrapToSkyline/Content/UI/Fonts/Nunito/`. If download is variable-only, provide the original ZIP; implementation generates static 600/700/800 instances before TMP import. TMP static SDF atlas 1024, ASCII digits/punctuation/actual UI glyphs, no runtime atlas growth | **SIL Open Font License 1.1**, commercial embedding allowed; retain copyright/OFL and follow naming terms for modified font files |
| **3 — Must have** | **Kenney Interface Sounds** | Click, close, confirm, reject; soft coin/upgrade layers where suitable | [Kenney — Interface Sounds](https://kenney.nl/assets/interface-sounds), exact pack name **Interface Sounds** | ZIP to `ArtImports/Incoming/Kenney_InterfaceSounds/`; selected OGG/WAV only to `Assets/Games/ScrapToSkyline/Content/Audio/SFX/UI/`. ≤8 short selected files; mono, Decompress On Load, Preload Audio Data, trim silence; keep source licence | **CC0**, commercial use allowed; attribution optional |
| **4 — Must have** | **Kenney Impact Sounds** | Wood pickup/hammer, metal pickup/deposit, site-part landing and gate/upgrade foley | [Kenney — Impact Sounds](https://kenney.nl/assets/impact-sounds), exact pack name **Impact Sounds** | ZIP to `ArtImports/Incoming/Kenney_ImpactSounds/`; select ≤12 complementary OGG/WAV clips to `Assets/Games/ScrapToSkyline/Content/Audio/SFX/Materials/`. Mono, short decoded one-shots, match perceived loudness, no harsh/long metal tails; final variants chosen by listening | **CC0**, commercial use allowed; attribution optional |
| **5 — Nice to have** | **One friendly instrumental loop** | Replace the generated eight-second tone loop; no need for separate menu music | [OpenGameArt — Happy Clappy Loop](https://opengameart.org/content/happy-clappy-loop), exact candidate **Happy Clappy Loop**. Alternative search **CC0 warm plucked mallet loop** with the item itself labelled CC0 | Original WAV + CC0 item/license copy to `ArtImports/Incoming/Music/`; selected file to `Assets/Games/ScrapToSkyline/Content/Audio/Music/MUS_CityLoop_01.wav`. Stereo, Streaming/Vorbis, loop checked after import; candidate must pass listening/loop/fit before replacing current music | Candidate is listed **CC0**; choose only an individual CC0 item. Do not assume every OpenGameArt track is CC0 |

These sources were checked against publisher/font licence pages on 17 November 2026. Exact SFX internal filenames are deliberately not invented before auditioning the supplied pack. Music recommendation is a licence-checked candidate, **not a claim that its sound has been auditioned**.

**Optional animation acquisition is not on the download list.** Existing `Content/Art/Worker/Source/UAL1_Standard.fbx` plus editable worker source comes first. If a required carry/hammer pose is absent, author it on the same rig. The [Quaternius Universal Animation Library](https://quaternius.com/packs/universalanimationlibrary.html) is CC0, but its advertised full clip count is not a guarantee about free-tier contents; no paid/extra animation pack blocks the core loop.

**Import trap:** `ThirdPartyImportRules` currently disables animation for all models under `Assets/ThirdParty/`. Any future character animation must use the existing Worker/Source path or a narrowly scoped importer exception. Do not put a humanoid animation there and assume Humanoid import will survive.

## 6. Ordered Implementation Roadmap

**All checkboxes below are open.** Existing systems above are not new deliverables. Work starts only after **"implement"**.

One session means approximately **2–4 focused hours**, an estimate rather than a guarantee. The existing status describes a two-week prototype; use that as a planning assumption, not a reinstated AGENTS rule. Core priority is M0a–M8 plus M11; M9–M10 follow if time remains, otherwise carry forward unchanged. L1–L4 are later content work.

For every implementation session:
1. Re-read its affected files and this spec; identify existing completed work and the delta.
2. Skip only missing-asset portions, finish independent work and record exact remaining dependency here. Do not replace missing art with worse placeholders.
3. Compile with zero errors and no **new** warnings, run the affected existing tests plus meaningful new regression cases, and exercise the changed interaction in Play Mode.
4. Mark only verified subitems done; phone checks may remain pending and do not block the next milestone.
5. Commit only that milestone's changes with a clear message. Preserve pre-existing unrelated changes; no blanket stage/reset. If HEAD/worktree changes externally, reconcile only affected files.
6. Append at most five status lines. Report what changed, what to test on phone and what is next. If the same operation fails twice, stop that operation and report its exact error; do not loop retries or silently weaken tests.

Use affected tests per milestone; broaden only for a justified integration risk or before an Android build. Phase 2 requires compilation and Play Mode checks per milestone as requested. APK hashes/toolchain/ADB re-verification, release publication and SDK migration are outside this polish plan. This Phase 1 delivery may create documentation commits on its isolated branch only.

### M0a — Make earned claims one transaction

**Scope:** H1, stable restored-site registration; no new save framework.  
**Re-read:** BenchObjective.cs/partial publish paths, BenchSave, IdleIncomeService/Settings, UIManager claim callbacks, ZoneExpansion and save/idle tests. **Assets:** none.

- [ ] Migrate legacy idle data once into the durable snapshot with stable IDs.
- [ ] Commit claim debit + coins + daily claim date together; use exact frozen quote.
- [ ] Register income from newly published site state, including nonsequential helper completions.
- [ ] Fault tests cover pending write, failed publish, reload, duplicate taps and migration repeat.

**Phone done when:** collect a displayed amount, background immediately, reopen: either the full amount remains claimable or it is in the wallet once; a just-built site begins earning without needing another restoration.  
**Commit:** `fix(save): bank idle and daily claims with wallet progress`

### M0b — Preserve preferences/entitlements and quiet prototype services

**Scope:** H2/G1; keep installed/live adapter code.  
**Re-read:** SettingsSave, IapSave/IapService, BenchObjective Ads/Iap composition, AnalyticsService, IAdsService/IIapService. **Assets:** none.

- [ ] Add last-good recovery/failure propagation to preference/entitlement persistence.
- [ ] Explicit prototype mode chooses unavailable/no-op providers; no automatic ad/store initialisation.
- [ ] Existing ownership and live provider restore paths remain intact.
- [ ] Corrupt-file/write-failure/provider-call tests prove intended outcomes.

**Phone done when:** offline launch immediately permits play; no ads/store offers appear in prototype mode; settings persist after restart. Test ownership only with an existing entitlement/test provider, never a fabricated real purchase.  
**Commit:** `fix(core): preserve saved settings and isolate prototype providers`

### M1 — Show more game and remove false UI promises

**Scope:** A4/A5/D4, existing prefabs and screen ownership.  
**Re-read:** UIManager, ProgressHud, YardHud, YardControls, CartUpgradePad, Resources/UI and UIKitBuilder. **Assets:** #2 optional for this session; retain existing font until supplied.

- [ ] Compact top/goal/cargo layout; one goal source; ≥70% clear height.
- [ ] Hide/unbuild duplicate legacy rendered panels while retaining needed APIs.
- [ ] Bind all gift/offline/job/boost/upgrade captions to real state; Enter does not hire.
- [ ] Safe-area, long name, max currency and modal Back checks at four sizes.

**Phone done when:** worker/active pad are visible, long district titles fit, daily gift says 60 with no fictitious skin/ladder, offline buttons match the displayed amount.  
**Commit:** `feat(ui): unify compact HUD and bind truthful reward text`

### M2 — Establish the reclaimed toy-city look

**Scope:** A1/A2/A3, readable pads and camera composition.  
**Re-read:** WorldKit builders, texture tools, WorldArt/Dressing/Look, YardEnvironment, URP assets and current captures. **Assets:** none.

- [ ] Author exact palette in SO/theme and existing atlas generation; quiet grass/background.
- [ ] Distinct build/sell/hire/upgrade symbols with neutral pads and one nearby label.
- [ ] Remove mismatched foreground clutter; retain collisions/routes/footprints.
- [ ] Tune lighting/short shadows/no SSAO; reward glow high-only with Low equivalent.
- [ ] Compare four legal-state views plus ordinary-white/reward glow test; measure render counters.

**Phone done when:** no neon carpet, coins pop, each pad function is recognizable, worker/cart occupy a useful screen size, gates/supplies remain reachable on both quality modes.  
**Commit:** `feat(art): unify city palette lighting and interaction silhouettes`

### M3 — Repair the hero worker

**Scope:** B1, no model replacement.  
**Re-read:** Worker source/mesh/UV/meta/materials, WorkerPolishTools/AssetBuilder, prefab, current pose captures. **Assets:** none.

- [ ] Isolate UV/mesh/skin source of neck/jacket breakup; repair derivative in place.
- [ ] Clear head/hat/cuffs/boots at gameplay scale; helper uniform coherent.
- [ ] Preserve Avatar, bone ordering, grip sockets and ≤4.5k-triangle budget.
- [ ] Inspect idle/walk/jog/turn/celebrate and Low skinning, not just a neutral pose.

**Phone done when:** no neck/shoulder shards, limbs remain readable, hands meet cart, costume does not flicker or look broken during celebration.  
**Commit:** `fix(character): repair worker surface and strengthen mobile silhouette`

### M4a — Ground the feet and make helpers carry

**Scope:** B2; retain actual-velocity motor.  
**Re-read:** MovementMotor, WorkerGripIK, CartWheelVisual, HelperWorkforce, AC_Worker and source clip curves. **Assets:** none.

- [ ] Calibrate separate walk/jog stride rates and contact phases at slow/base/max speeds.
- [ ] Carry upper-body state/prop socket for helpers, free-hand idle instead of pushing air.
- [ ] Stops/blocks/turns/focus cancellation leave no stepping, hand pop or sliding cart.
- [ ] Run existing worker/wheel/helper motion regressions with new contact observations.

**Phone done when:** feet stay planted in slow motion, a blocked cart stops stepping, helpers visibly hold their cargo, no wheel spin at rest.  
**Commit:** `feat(animation): calibrate stride and pose helpers for carrying`

### M4b — Let the builder react to the job

**Scope:** B3 action set; no new movement mechanic.  
**Re-read:** WorkerLife, controller/layers, committed delivery/purchase hooks, IK. **Assets:** none; use current UAL source/author simple poses.

- [ ] Context pickup batch, release/hammer, short cheer/hop/land and reject recoil.
- [ ] Movement cancels each gesture ≤0.1 s; hand weights recover; no root drift.
- [ ] Body squash/secondary motion restricted to visual pivot and comfort settings.
- [ ] Gesture triggers follow successful authoritative events; load never replays celebration.

**Phone done when:** builder taps/cheers at the right time, moving away is immediate, no repeated wall-hit animation or cargo grant from animation.  
**Commit:** `feat(animation): add interruptible builder action reactions`

### M5 — Coordinate tween motion and reward feedback

**Scope:** C1/C2/C3; improve existing effects.  
**Re-read:** GameFeelSettings, PickupFeedback, InventoryStackPresenter, DeliveryBuildFeedback, WorldFx/RestorationFx/DropInMotion/ShineSweep, UIManager coin motion and haptics. **Assets:** **#1** for tween migration; sound-file work waits for M8.

- [ ] Install/configure DOTween free only when supplied; route discrete motion through it.
- [ ] Actual wood/metal flight meshes; pool/reuse cargo, flights, shine and cached blocks.
- [ ] One pulse/chime/punch owner per event; event-tier caps and haptic differentiation.
- [ ] Press/panel/coin timing, cancellation/reuse/reset and Reduced Motion live propagation.

**Phone done when:** collecting/unloading is crisp, no duplicate buzz/overlarge burst, icons arrive where counters are, pause/close/reload never leaves scales or camera offsets stuck.  
**Commit:** `feat(feel): coordinate pooled resource rewards and tween motion`  
**Missing #1:** finish mesh/pool/haptic/ownership fixes; mark only tween subitems blocked, continue M6/M7.

### M6 — Deliver the first minute and visible construction

**Scope:** D1/D2; existing tutorial/recipes.  
**Re-read:** TutorialController/Settings, BenchObjective transitions, RestorationPresentation, stage meshes, ZoneExpansion/LandmarkSite, FirstSessionTests. **Assets:** none; #1 used if ready.

- [ ] First-upgrade completion is durable; avoid tutorial skipping merely because bench is complete.
- [ ] Suppress unrelated popups; current goal chooses useful supply/pad.
- [ ] Yard wood/metal visibly becomes supports/seat/frame/roof; large jobs gain subsegments.
- [ ] Real pointer-driven fresh-save route timed; preserve all three recipes and reload stages.
- [ ] Add build thresholds/timing SO; no hardcoded new economy values.

**Phone done when:** fresh start teaches itself, bench transforms early, first purchase changes next trip, each unload visibly builds something and restart returns to the correct stage.  
**Commit:** `feat(loop): make the first minute teach through visible construction`

### M7 — Make the skyline a visible goal

**Scope:** D3/E1; existing city content only.  
**Re-read:** ProgressHud/UIManager, BenchSnapshot/ZoneProgress, LandmarkSite, camera rig. **Assets:** none.

- [ ] City overview of 13 real sites/five tower stages, named silhouettes and current completion.
- [ ] Landmark preview from first session; bounded cancelable district/tower reveal.
- [ ] Actual committed construction updates overview; no scenic finished buildings presented as player-owned progress.
- [ ] Return from overview restores exact camera/control state; no per-frame offscreen rendering.

**Phone done when:** player can explain what remains to finish the city, sees a floor added after its job, and returns from overview without a camera jump/stuck input.  
**Commit:** `feat(progression): show the skyline growing from saved city progress`

### M8 — Replace test tones with a coherent sound palette

**Scope:** F1–F3 and settings sliders.  
**Re-read:** BackgroundMusicController/MusicTrackGenerator, AudioHapticsCoordinator, all one-shot callers, GameSettings/SettingsSave and Settings prefab. **Assets:** **#3/#4**; **#5 optional**, **#2** for final typography if supplied.

- [ ] Mixer routing/sliders independent of clips; apply saved controls to all emitters.
- [ ] Audition/select small material/UI palette, variation and completion layers.
- [ ] Duck/fade priorities; max-rate unload does not clip/machine-gun.
- [ ] Music loop optional; do not replace existing fallback with an unauditioned track.
- [ ] Listen to full loop joins/mute/pause/phone speaker balance.

**Phone done when:** wood and metal sound different, rewards have weight, music/SFX independently adjust and remain saved, no click at loop joins or sudden loud ads in prototype mode.  
**Commit:** `feat(audio): add tactile cue palette mixer and saved volume controls`  
**Missing sound packs:** complete mixer/sliders/rate limits, retain current tones, mark imported cues blocked and continue.

### M9 — Give upgrades effective choices

**Scope:** E2; use current stored tracks, no new tree framework.  
**Re-read:** CartUpgradeBalance, upgrade purchase/validation, UI descriptions, EconomySimulator/tests, helper cadence/capacity. **Assets:** none.

- [ ] Player/Workforce/Income groups with exact current→next results.
- [ ] Helper-load purchase targets next effective integer threshold and quotes crossed-level cost atomically.
- [ ] Capacity milestone visual trim uses existing cart geometry; no collider change.
- [ ] Old level saves retain effective values; simulator profiles include no-ad/no-helper/returning cases.
- [ ] Do not fix pacing tests by widening their assertions without a deliberate documented balance change.

**Phone done when:** every paid purchase changes a real stat, choices are understandable, old save loads with no lost capacity/coins and visible capacity milestones match ownership.  
**Commit:** `feat(upgrades): sell effective stat steps with readable choices`

### M10 — Make returns fair and goals reachable

**Scope:** E3, real daily/offline systems.  
**Re-read:** ProgressionRules.RollDaily, ProgressionBalance, IdleIncomeSettings, snapshot claim state, popup binding. **Assets:** none.

- [ ] Attainability filters use actual unlocks/maxed/completed state.
- [ ] Keep 60-coin gift/no streak; show real rate, elapsed amount and two-hour cap.
- [ ] Only one chosen return panel; daily tasks stay optional and unobtrusive.
- [ ] Clock rollback/date-boundary/full-city/full-upgrades cases have attainable outcomes.

**Phone done when:** skipping days loses nothing, claimed rewards do not return, completed city never demands an impossible mandatory repair, plain Collect remains clear and honest.  
**Commit:** `feat(retention): keep return rewards truthful and goals attainable`

### M11 — Verify the polished workload and finish the prototype

**Scope:** H3/H4/H5, affected regressions; performance before extra features.  
**Re-read:** V5 changes/tests, latest captures/counters, all changed presentation paths and quality assets. **Assets:** none; report any missing M5/M8 subitems.

- [ ] Preserve committed V5 static batching; optimize only the measured remaining workload, keeping dynamic restoration roots animatable.
- [ ] Enforce texture/sprite atlas/cargo/particle budgets; cache/reuse allocations and buffered logs.
- [ ] Measure four views, dense cargo, all helpers, reward burst and ten reload/replay cycles.
- [ ] Compiler zero errors/no new warnings; changed UI/loop/save/animation tests and Play Mode route pass.
- [ ] Phone FPS/memory/thermals explicitly measured or labelled pending with concise test route.
- [ ] If producing a new Android build, run full suites first; build once from the finished milestone state, no new hash/APK/ADB re-verification workflow.

**Phone done when:** ten-minute warm play and twenty-minute repeat remain responsive on selected mid-range phone, no expanding memory trend/stuck state, comfort settings work, no progress loss in tested interruptions. Device absence records pending observations and does not block completion of code/Editor work.  
**Commit:** `perf(mobile): bound polished city rendering and runtime allocations`

### Later work — retention content, after the prototype

| Milestone | One-session output / dependencies | Phone done when |
|---|---|---|
| **L1 — Collection shelf** | E4: 13 real postcards, owned preview/equip and four paint options. Depends on M7, H1 and catalogue SO; no downloads | Each finished site adds one permanent card, cosmetic purchase spends once/equips after restart |
| **L2 — Weekly commission** | E5: two attainable choices, one selected weekly goal, durable reward archive. Depends on M10/L1 | Choose a route goal, finish/claim once; boundary/skip days never deletes earned reward |
| **L3 — Multi-city save/content bridge** | E6 technical prerequisite only: fixed-array→stable-ID migration and equivalent City 1 binding. No new city content in this session | Existing completed/partial City 1 saves remain identical and can switch to a small development fixture and back |
| **L4 — Harbour Works first slice** | E6 five authored sites/one shortcut using current kit; only after L3 | Finish five distinct builds, use a measured shorter route; City 1 remains complete; no empty selectable districts |

If any later session proves larger than 2–4 hours, split by the listed durable output (e.g. postcard shelf before cosmetic purchases), not by dumping half-finished invisible infrastructure into the prototype.

## 7. Done Ledger and Next Action

- [x] Phase 1: source/content/history audit and current-state reconciliation.
- [x] Phase 1: replace stale executable plans with concrete A–H specifications and ordered milestones.
- [x] Phase 1: verify tight free commercial-use asset shortlist.
- [ ] Phase 2: **not authorised yet — wait for "implement".**
- [ ] M0a–M11 and L1–L4: not implemented by this task.

The first implementation action is to re-read M0a's files and the current dirty tree, then close the idle/wallet transaction gap. Do not regenerate the project, reimport every kit, reset progress or restart V1–V5.

## Appendix A. Documentation authority and audit map

This file supersedes executable tasks in all older plans without erasing the evidence they contain.

| Earlier document(s) | Treatment |
|---|---|
| README, PROJECT_STATUS | Entry points; link this plan. Historical status is not current proof of a passed test |
| 3D_UPGRADE_ROADMAP | Superseded; individual dispositions in §3.2 |
| Archive/DEVELOPMENT_ROADMAP | Superseded; every task ID assigned in §3.1 |
| Archive/ASSET_PRODUCTION_PLAN | Superseded; all MOD/ANIM/SURF/UI/VFX/AUD IDs assigned in §3.3 |
| Original GAME_DESIGN_DOCUMENT and GAME_THEME_CONFIGURATION | Preserve fantasy/three recipes/controls. Replace orthographic/no-economy/no-SDK/old reward assumptions with inspected current state and D/E/G |
| Archive/TECHNICAL_ARCHITECTURE, PROJECT_SETUP_BLUEPRINT, Game_Studio_Phase_1 | Preserve invariants/assembly boundaries; retire setup/deferred-system instructions already overtaken by code. Do not build speculative generic services |
| Archive/MONETIZATION_PLAN | Retire repeated vendor/economy integration and approval phases; G defines hook-only prototype behaviour and preserves existing entitlements |
| Archive/RELEASE_PUBLISHING_PLAN | Later release reference only; no current publication task |
| Archive/TESTING_GUIDE, ANDROID_TEST_PLAN, M2A/M2B/M4B2_DEVICE_ACCEPTANCE | Reuse relevant scenarios; old APK pointers/30-FPS-only goals superseded. Device observations remain pending unless actually measured |
| ASSET_REGISTER | Preserve provenance; initial “no final assets imported” wording is historical; November CC0 additions describe actual newer packs |
| SHARED_VISUAL_DIRECTION | Preserve approved bright/toy readability principle; A supplies exact palette/composition and is the current specification |
| BRIGHT_MOBILE_HUD, PLAYABLE_YARD, VISIBLE_PROTOTYPE_UPDATE | Delivered history; do not recreate HUD/yard integration |
| CART_KIT_HANDOFF, RESOURCE_KIT_HANDOFF, RESTORATION_KIT_ASSET_REPORT, YARD_KIT_ASSET_REPORT | Existing assets/contracts, not a request to import their old patches |
| CART_PLAYABLE_INTEGRATION, RESTORATION_PLAYABLE_INTEGRATION | Integration completed; preserve sockets, materials, collision and save contracts |
| WORKER_POLISH and ArtSource/WorkerPolish README | Existing derivative/source/contact metrics; B fixes current visible defects without erasing earlier work |
| CODEX_NEXT_CHAT_PROMPT, CODEX_PLAYABLE_YARD_NEXT and Handoffs copies | Retire duplicated next prompts/patch instructions; this roadmap replaces them |
| GEMINI_ANTIGRAVITY_NEXT_PROMPT, GEMINI_RESOURCE_KIT_NEXT, GEMINI_RESTORATION_ART_NEXT, GEMINI_YARD_ART_NEXT | Historical bounded asset assignments; do not rerun/delegate them or rebuild finished kits |
| WORK_SPLIT_AND_PROGRESS | Historical handoff; no current parallel work instruction |
| CONTINUATION_AUDIT, M2A_REVIEW, M2B_REVIEW, MILESTONE_RECONCILIATION | Preserve fixes/evidence limits; newer source determines whether a finding is still open |
| M4_CLOSEOUT_INDEX, M4_SAVE_AUDIO_INTEGRATION, M4B1_SAVE_INTEGRATION, M4B2_CANDIDATE_BUILD, M4B2_RELEASE_LIKE | Historical integration/build pointers; never reapply patches or restart save/audio integration |
| Archive/AUTOMATION_REPORT, BUILD_REPORT, DEVELOPMENT_LOG, FINAL_AUDIT_REPORT, PERFORMANCE_REPORT, BUG_TRACKER | Historical observations, not current acceptance. Recheck only a finding relevant to the changed milestone |
| Verification JSON, fixture traces, old screenshots/recordings/patch archives | Evidence artifacts, never executable work. Do not regenerate receipts/hashes for this audit |

## Appendix B. External primary references

Links support asset rights/API constraints, not a claim that imported assets or phone measurements already exist.

- [Kenney commercial-use/CC0 FAQ](https://kenney.nl/support), [Interface Sounds](https://kenney.nl/assets/interface-sounds), [Impact Sounds](https://kenney.nl/assets/impact-sounds).
- [DOTween licence](https://dotween.demigiant.com/license.php), [official documentation](https://dotween.demigiant.com/documentation.php): reuse/lifetime/independent-time motion.
- [Nunito Google Fonts](https://fonts.google.com/specimen/Nunito), [Nunito OFL](https://github.com/googlefonts/nunito/blob/main/OFL.txt).
- [Quaternius Universal Animation Library](https://quaternius.com/packs/universalanimationlibrary.html): CC0/commercial permission; free edition is a subset.
- [Happy Clappy Loop item](https://opengameart.org/content/happy-clappy-loop): search-indexed CC0 candidate; direct page fetch returned 403 during audit, audition and preserve its item licence on supply.
- [Unity 6000.6 URP Bloom reference](https://docs.unity.com/en-us/engine/6000.6/manual/post-processing-and-full-screen-effects/urp/effect-list/bloom): brightness threshold, not object-layer filtering.
- [Unity 6000.6 texture format support](https://docs.unity.com/en-us/engine/6000.6/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/texture-formats-reference): ASTC support/fallback depends on device/graphics API.
- [Unity 6000.6 AudioMixer API](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/audio/audiomixer).
