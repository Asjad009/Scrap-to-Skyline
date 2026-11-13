# Scrap to Skyline — Phase 2 technical blueprint

Version 0.2 · 3 November 2026 · GDD approved; awaiting technical blueprint approval

This expands the existing architecture document. GAME_DESIGN_DOCUMENT.md remains byte-for-byte unchanged. This is an implementation plan, not implemented functionality. No Unity project or C# source has been created.

## Stack and rationale

Propose Unity 6.3 LTS, C#, Universal Render Pipeline with a minimal mobile configuration, Android first, Unity Input System and simple GameObject components. Unity's current release/support page lists 6.3 LTS [T1]. Pin the exact tested patch and package versions at project creation; no patch number is guessed here. Match package compatibility to that editor, and record ProjectVersion.txt and packages-lock.json. iOS-specific builds require later platform setup and testing.

Use a kinematic CharacterController for the worker/cart root; render the cart as a child, not a freely colliding trailer. A transform camera rig is enough for P0. This avoids a towing simulation, camera package dependency and nondeterministic scrap physics. Validate the combined cart collision footprint against obstacles. Use trigger-based interactions and explicit transaction ownership rather than one script per animation callback.

Unity Personal is a candidate free starting plan subject to its current eligibility rules; the official editor terms set the Personal financial threshold at US$200,000 over the most recent 12 months [T2]. Eligibility must be checked for the actual individual/business circumstances. No subscription purchase is authorized or necessary for this proposal. Existing legitimate coding tools are sufficient; student access and AI limits are not assumed.

## Proposed source layout

| Folder / assembly | Responsibility | Allowed dependencies |
|---|---|---|
| Assets/Studio/Core | Plain C# inventory, objective state, reward transactions and save DTOs | Standard library only |
| Assets/Studio/UnityRuntime | Input, movement, camera, pooling and scene binding | Core, Unity APIs |
| Assets/Studio/Services | Save, local analytics, no-op ads; later provider adapters | Core, Unity APIs; vendor dependencies isolated later |
| Assets/Studio/UI | HUD, completion, pause/settings presenters | Core, runtime-facing interfaces |
| Assets/Games/ScrapToSkyline | Recipe objective, pad interaction, yard/gate binding | Studio assemblies |
| Assets/Games/ScrapToSkyline/Content | Configurations, prefabs, models, audio, materials | Theme data and assets |
| Assets/Tests | Meaningful state/transaction and interaction tests | Relevant production assemblies |

Studio assemblies never reference ScrapToSkyline. UI observes models and issues commands; it does not grant rewards directly. Avoid a global event bus or dependency-injection framework until there is a demonstrated need. A small bootstrap composition root constructs and passes services.

## Modules and contracts

- SessionController: Boot → Playing → JobComplete → Playing or YardComplete; Pause is an overlay that restores the prior state. Recovery errors have an explicit UI route. Input is disabled in boot/completion overlays and while paused.
- InventoryModel: integer counts keyed by stable material ID, capacity invariant, Add/Remove/Return commands. No GameObject or visual stack is authoritative.
- CollectService: reserves a pickup instance, updates inventory once, emits a committed outcome; then presentations animate. Two triggers cannot collect one piece twice.
- RecipeObjective: tracks required and deposited counts; accepts min(cart count, outstanding need). Completes when all outstanding counts are zero. Wrong material leaves state unchanged.
- DepositService: runs a bounded transfer cadence; cancellation on leaving a pad stops further transfers. Re-entry resumes. It commits inventory reduction and objective increment together.
- ProgressionService: tracks first-clear and unlock flags independently of an active run. P0 grants only milestone colour. Coins and generic upgrade configuration arrive at P1.
- RewardService: applies claims by unique transaction ID; persisted claim ledger and balances commit in the same save snapshot. A repeated completion signal is harmless.
- BuildPresenter and GatePresenter: display committed progress; they never decide whether the job is completed. Reload sets the correct final poses without replaying rewards.
- SaveService: versioned snapshots, validated loading and last-good backup. Settings have their own section so yard resets cannot clear them.
- IAnalytics: Append(event), flush/export; local JSONL initially, bounded buffer. Vendor service failures never block the loop.
- IAdsService: availability and explicit show result; NoAds returns unavailable. A future RewardEarned event is separate from Closed; closing never implies a reward.

## Scene and content configuration

Bootstrap loads a single yard scene. It binds one worker/cart, fixed camera, input region, supplies, return pad, three build pads, gate, UI and service objects. Use explicit references and stable content IDs. Validate references in-editor and at load with useful error messages.

ScriptableObjects hold immutable definitions for material visuals, recipes, jobs, yard layout, palette options and reward tables. Runtime progress lives in separate serializable state. Do not mutate assets as saves. Authored layouts come first; procedural generation is postponed because it complicates reachability and balance validation.

## Persistence and transaction semantics

Save envelope: schemaVersion, contentVersion, monotonically increasing revision, settings, first-clear IDs, unlocked palettes, selected palette, active run ID, job ID, cart counts, deposited counts, gate state derived from job completion, reward claim IDs, and optional P1 wallet.

For every deposit: derive a candidate immutable snapshot; validate capacity and recipe bounds; write the inactive one of two snapshot slots; flush/close and verify its checksum and revision; only then publish the new authoritative state and present success. The older valid slot remains the backup. This concrete two-slot design replaces the earlier temporary-file/replace proposal and avoids relying on identical File.Replace support across targets. Serialize saves through one writer. A failed write does not report committed completion or change authoritative state; allow retry with a concise recovery message. Hardware-level durability still requires real-device validation and cannot be guaranteed against arbitrary power/storage failure.

The final delivery transaction also includes the job's completed flag, its unique reward claim, milestone effects and the pending completion-panel phase. Continue is a separate transaction that returns unused cargo and moves the next-job pointer. These are not animation-triggered writes. A dedicated writer avoids frame-blocking disk I/O. While its candidate is pending, defer inventory/settings/economy mutations to prevent a late commit overwriting newer state; movement can continue. Keep only one deposit pending and cancel unstarted transfers on pad exit. An already-submitted transfer resolves once. Profile cadence on the actual phone before claiming smoothness.

Pickup and settings state are checkpointed at sensible intervals and on pause; a sudden process death can roll back recent uncommitted pickups but never a displayed committed delivery. Respawnable supplies ensure recovery does not remove necessary material. Do not promise application-pause callbacks run before every process kill.

On load, validate both slots' schema, checksum, revision, nonnegative counts, capacity, objective ranges and content IDs; choose the highest valid compatible revision. Preserve a newer unsupported schema and request recovery rather than silently loading/overwriting it. If both slots fail, preserve corrupt files and offer a clear reset/recovery choice. Restore build/gate views from saved logical state. Include migration tests when schema changes. JSON is inspectable and acceptable for this offline prototype; it is not tamper-proof or suitable as purchase authority.

## Analytics specification

Common fields: event ID, UTC timestamp, monotonic elapsed time where appropriate, app/config version, install-local random ID where permitted, session ID, run ID, job ID and build type. No real names, email, precise location or advertising ID is needed for the local prototype. External collection requires a separate data inventory, applicable privacy decisions and a documented retention period.

Events: first_launch; session_start/end; tutorial_complete; job_start; material_collected (aggregate rather than every frame); capacity_blocked; material_returned; deposit_committed; job_complete; yard_complete; cosmetic_unlocked/selected; replay_started; save_failed/recovered; and P1 ad_offer/accepted/requested/loaded/shown/reward_earned/closed/failed plus impression_revenue. Paid economy later adds currency_earned/spent and purchase outcomes.

Exactly-day D1/D7/D30 retention means a qualifying return on the specified calendar day after install, using one explicitly selected reporting timezone. Track foreground active session time, excluding pause/background/ad time. A new session follows cold launch or more than 30 minutes background. Avoid counting a crash or process kill as a reliable session_end; reconstruct duration from heartbeats when external telemetry is added. DAU/MAU deduplicate the permitted user identifier.

## Initial performance budgets

All budgets below are proposed engineering caps, not measured results. Select an available 3–4 GB Android test phone and one mid-range phone before approving performance claims; exact models remain unknown.

| Metric | Initial target | Measurement |
|---|---|---|
| Sustained baseline | 30 fps; p95 frame time ≤33.3 ms during active play after warm-up | Device profiling over a 10-minute replay test |
| Main scene draw calls | Aim ≤100 | Unity profiler/frame debugger; verify device behaviour |
| Visible geometry | Aim ≤100k triangles | Profiler; reduce based on GPU time |
| Active scrap entities | ≤80; pooled visuals | Stress layout and allocation capture |
| Textures | 512–1024 px for most assets; atlases where useful | Memory profiling and visual check |
| Memory | Aim below 300 MB measured app memory; method recorded | Device/Unity memory profile; not a guarantee |
| Size/loading | Prototype download aim <100 MB; first interactive yard <5 seconds on selected phone | Actual packaged build and cold launch |

Use simple lighting, no post-processing at baseline, constrained shadows, no per-pickup allocations in steady state, and pooled effects. Profile physics queries and UI updates. Quality fallback disables extra shadows/particles before reducing control responsiveness. Thermal and battery results must come from real devices; emulator frame rate is insufficient.

## Repository and build policy

After approval, create a local project and Git history; use GitHub only when a repository/destination is authorized. Track Assets including .meta files, Packages and ProjectSettings. Exclude Library, Temp, Logs, UserSettings, local builds, credentials and signing files. Use Git LFS only for justified large binary source assets and check storage limits before relying on it. Use stable main, small feature branches, review and relevant checks, milestone tags.

No vendor secrets in source. Record Android SDK/JDK/NDK installed through the matched Unity modules. Production package ID, signing key ownership, target/min SDK choices and distribution track remain release decisions; verify current store and SDK requirements at integration rather than hardcoding an unverified API level now.

## Architecture approval scope

Approve: Unity 6.3 LTS/C#, minimal URP, one portrait yard, kinematic cart, configured recipes, Studio/theme separation, local versioned saves, local events, and no live monetization in the first playable. Approval authorizes project setup and this P0 implementation, not asset purchases, account creation, paid traffic or store publication.

Sources checked 3 November 2026:

- T1: https://unity.com/releases/unity-6/support
- T2: https://unity.com/legal/editor-terms-of-service/software
- T3, future ad consent: https://developers.google.com/admob/unity/privacy
- T4, future test ads: https://developers.google.com/admob/unity/test-ads

No Unity scene, C# module, build, device result or SDK integration currently exists.

## Implementation baseline and scope mapping

| Stage | Required systems | Deferred systems |
|---|---|---|
| P0 first playable | One yard, kinematic cart, 12 capacity, wood/metal, return pad, bench 6 wood, awning 8 wood +4 metal, pavilion 8 wood +12 metal, shortcut, save/settings, local events, replay, milestone accent | No wallet/shop/live ads/backend |
| P1 after validation | Authored layout variations, coin wallet, cosmetic shop, optional test-ad integration, consent and external cohort analytics | No automatic paid acquisition or store publication |
| P2 separate scope | Functional upgrades, new districts/mechanics, missions/achievements if justified, iOS/cloud support | Not implemented as speculative P0 stubs |

The pavilion totals 20 items and needs at least two 12-capacity loads. No recipe, collection rule or reward priority is changed. Difficulty remains single material → mixed load → multiple trips using the shortcut. Progression cannot depend on purchasing or ad availability.

### Package and platform choices

Use Unity Input System, URP, uGUI/TextMeshPro support compatible with the chosen editor, and Unity Test Framework. Pin the editor-supported package versions when setup begins. UI uses one EventSystem and InputSystemUIInputModule. No DOTS/ECS, NavMesh, networking, Addressables, dependency-injection framework, Cinemachine or third-party tween package is required for the first yard. A simple local animation driver handles assembly parts.

Start Android acceptance builds with IL2CPP/ARM64, portrait, OpenGLES3 baseline and conservative managed stripping verified against serialization. Vulkan is a later measured option, not a second untested baseline. Use the editor-matched Android SDK/NDK/JDK. A proposed minimum API 26 is a device-support choice to validate against that editor, packages and actual phones; target API must satisfy the current store/SDK requirements checked at build configuration. No stale target API number is prescribed here. APK is the direct-test artifact; AAB and production signing belong to later release work. Fast editor iteration does not replace an IL2CPP device smoke test.

## Explicit assembly boundaries

Unity assembly definitions enforce these references. In the table, references are project assemblies; Unity/package references are also added where needed. No Studio assembly references the game assembly. Names below are planned types, not generated code.

| Assembly / namespace | Direct project references | Contents |
|---|---|---|
| Studio.Core / Studio.Core.* | None; disable Unity engine references | Plain models, commands/results, objective contracts, save DTOs and service ports |
| Studio.UnityRuntime / Studio.Runtime.* | Core | Input, kinematic movement, camera, interaction scanner, pools, audio/haptics |
| Studio.Services / Studio.Services.* | Core | JSON codec, slot storage, serialized save coordinator, local log, NoAds |
| Studio.UI / Studio.UI.* | Core | Generic presenters, navigation and safe-area handling; uGUI/TMP bindings |
| ScrapToSkyline.Runtime / Games.ScrapToSkyline.* | Core, UnityRuntime, Services, UI | Composition, recipe objective, jobs, definitions and theme views |
| ScrapToSkyline.Editor | Game runtime and necessary Studio assemblies | Editor-only config/scene/build validators |
| Studio.EditModeTests | Core and Services as necessary | Domain and storage/transaction tests; test-only |
| ScrapToSkyline.PlayModeTests | Game and relevant Studio assemblies | Scene/input/lifecycle tests; test-only |

Core uses stable IDs, primitive values and immutable outcomes; it does not know benches, colours or prefabs. RecipeObjective is game-specific and implements a Core objective-evaluator contract. Shared UI receives generic display data and command ports; the game binds wood/metal icons and localized text. Avoid a global service locator/event bus. A composition root constructs dependencies and injects them explicitly; interfaces exist at real seams rather than for every class.

Dependency flow: game composition → runtime/UI/services → Core. Editor and tests consume runtime assemblies but are excluded from player builds. Add Editor-only asmdefs explicitly so editor scripts under custom assemblies do not accidentally compile into the player. Validate the dependency graph during M1a. A theme-neutral objective test fixture must work without a game-type reference before calling the framework reusable.

## Complete future project folder map

This is a directory specification only. The Unity project is not generated during planning. Listed child folders are relative to their parent; assembly files cover their subtree unless a child has a separate asmdef.

| Parent path | Required children / contents |
|---|---|
| Assets/Studio/Core/ | Studio.Core.asmdef; Session/, Inventory/, Objectives/, Progression/, Persistence/, Ports/ |
| Assets/Studio/UnityRuntime/ | Studio.UnityRuntime.asmdef; Input/, Movement/, Camera/, Interaction/, Presentation/ |
| Assets/Studio/Services/ | Studio.Services.asmdef; Save/, Analytics/, Ads/ with NoAds only |
| Assets/Studio/UI/ | Studio.UI.asmdef; Presenters/, Navigation/, Prefabs/ |
| Assets/Games/ScrapToSkyline/Runtime/ | ScrapToSkyline.Runtime.asmdef; Composition/, Gameplay/, Presentation/, Configuration/ |
| Assets/Games/ScrapToSkyline/Content/Configs/ | Materials/, Recipes/, Jobs/, Yards/, Tuning/, Palettes/, AssemblyStages/ |
| Assets/Games/ScrapToSkyline/Content/Prefabs/ | WorkerCart/, Pickups/, Pads/, Builds/, Gate/, Environment/ |
| Assets/Games/ScrapToSkyline/Content/Scenes/ | Bootstrap.unity, Yard_001.unity |
| Assets/Games/ScrapToSkyline/Content/Art/ | Models/, Materials/, Textures/, Animations/, VFX/ |
| Assets/Games/ScrapToSkyline/Content/Audio/ | SFX/, Music/, Mixer/ |
| Assets/Games/ScrapToSkyline/Content/UI/ | Icons/, Fonts/, Theme/, Screens/ |
| Assets/Games/ScrapToSkyline/Editor/ | Editor-only assembly; config, scene and build-profile validators |
| Assets/Tests/EditMode/ | Studio.EditModeTests.asmdef and fixtures |
| Assets/Tests/PlayMode/ | ScrapToSkyline.PlayModeTests.asmdef and scene fixtures |
| Assets/ThirdParty/ | Approved external assets/packages with provenance and notices |
| Assets/Settings/ | URP renderer/pipeline assets, input actions and quality configuration |
| Packages/ | manifest.json, packages-lock.json |
| ProjectSettings/ | Unity project settings, including editor version |
| ArtSource/Blender/ | Editable .blend sources outside Assets |
| ArtSource/Audio/ | Editable original recording/design sessions if any |
| Docs/ | Existing eleven source documents; no duplicate GDD or blueprint |
| Builds/ | Ignored local APK/AAB output |

The repository ignores Library/, Temp/, Obj/, Logs/, UserSettings/, builds, secrets and signing keys. Every Unity asset retains its .meta file. Store FBX exports inside Assets and .blend sources outside it to avoid requiring Blender for every build. Add Git LFS only for actual large binary sources after checking its limits.

## Scene composition, lifecycle and prefab contracts

Bootstrap is the first build scene. GameBootstrap validates definitions, creates one persistent ApplicationRoot, loads the highest valid snapshot, builds Core models, then loads Yard_001. YardInstaller owns scene references and their subscription/disposal lifetime. ApplicationRoot survives yard reloads; scene installers, interaction queues and visual subscriptions do not. Direct editor loading of a yard uses an editor/test bootstrap path with duplicate-root protection.

| Prefab | Required bindings |
|---|---|
| WorkerCart | CharacterController, MovementMotor, worker/cart visuals, pickup origin, twelve stack anchors, animation binding; no independent trailer Rigidbody |
| MaterialPickup | Material ID, instance token, simple query collider and pooled view; no reward-grant script |
| SupplyZone | Material definition, spawn anchors, bounded respawn scheduler |
| BuildPad | Job ID, authored occupancy volume, requirements label and build-view reference |
| ReturnPad | Occupancy volume, recovery hint and return-command binding |
| Build views | Stage parts/thresholds and final pose; no progression authority |
| ShortcutGate | Closed/open transforms, obstacle collider and safe animation endpoint |
| GameplayUI | One EventSystem, safe-area root, HUD and overlay stack |

States are Boot, Playing, JobComplete and YardComplete. Pause/Settings/SaveRecovery are overlays preserving the underlying state. Completion is persisted with its panel phase; Continue commits the next job separately. Replay requires confirmation, creates a fresh run ID and resets active-yard state while preserving first-clears, unlocks and settings.

On focus loss/background: clear pointer ownership, cancel dwell/movement, pause gameplay clocks, request a checkpoint and suspend active-time measurement. On resume: bind views from current state and require a new touch. Android may kill the process without a pause/quit callback; every important transition must already have its declared durable state.

## System responsibilities and interaction ordering

| Planned classes | Contract / acceptance |
|---|---|
| PointerInputAdapter, MovementMotor | Own one gameplay pointer; UI wins; camera-relative ground direction; normalize/dead-zone input; stop on release/focus loss |
| FollowCameraRig | Fixed-angle orthographic position follow with bounds; no automatic gameplay zoom |
| InventoryModel | Nonnegative integer material counts; total never exceeds capacity; no view or Rigidbody authority |
| PickupScanner, CollectService | Reserve instance token; check current capacity; accept once; animate after model acceptance |
| SupplyController | Spawn only into available anchors, bounded pool and two-second starting respawn; required materials remain available |
| PadInteractionController, DepositService | Start after 0.3s dwell; one item per 0.12s starting cadence; one pending transaction; deterministic material order |
| RecipeObjective | Accept min(held, outstanding) by ordered recipe material IDs; wrong or surplus pieces remain held |
| ReturnService | Release held pieces at return pad without charge or currency; supply replenishment handles physical respawn |
| JobDirector | Enforce ordered jobs, inactive-pad rejection, confirmed Continue and replay boundaries |
| BuildPresenter, GatePresenter | Display committed progress; derive final state on reload; interrupted animations cannot block unlocks |
| ProgressionService, RewardService | First-clear/milestone records and one claim per valid run/job; no grant from animation callbacks |
| SettingsService, AudioService, HapticsAdapter | Persist preferences, pool/rate-limit cues, apply mute/reduced effects independently of replay |

Movement and camera update each frame with elapsed time; animation uses actual speed with root motion off. Start at four world units/second and tune on device. Treat worker and cart as one controlled footprint. A conservative capsule must be checked against visible cart width and corners in M1b; a capsule is not accurate rectangular trailer collision. If footprint checks need extra sweeps, add a small scene adapter. A route-affecting design change requires approval.

Use a nonallocating pickup sphere query at roughly 20 Hz, starting radius 0.8 units, with query-only colliders. This avoids relying on implicit CharacterController/Rigidbody trigger behaviour. Pad occupancy is an authored volume test on the same bounded scene tick. Layers: Player, WorldObstacle, PickupQuery, InteractionQuery and Decoration. Player collides with WorldObstacle; query colliders do not push the cart. Query-buffer saturation is a development error, not silently ignored content.

Process pickup candidates nearest first with token tie-breaking. Reserve the token before incrementing; subsequent scans cannot collect it twice. Visual attraction and stacks never decide inventory totals. Full-cart cues are rate-limited. Pause/completion stops supply, scan and deposit gameplay clocks.

During a pending disk commit, defer state-changing commands so newer pickups/settings cannot be overwritten by the candidate. Movement remains responsive. At most one deposit waits on disk; backpressure replaces unlimited queuing. Leaving a pad cancels unstarted transfers; an in-flight atomic transfer resolves once. Test the edge rather than pretending submitted writes can always be cancelled.

Build stage thresholds depend on committed accepted counts. They select authored transforms and do not replace exact per-material recipe checks. The gate keeps its obstacle until visually clear, then disables collision. On reload, the awning completion flag applies the final open gate/collider immediately. A presentation watchdog restores final state if an animation is interrupted.

## UI, progression and economy contracts

Use a small overlay stack, a low-frequency HUD canvas and a separate overlay canvas. Presenter subscriptions update counts/text only when changed. UI never directly edits inventory, wallet or save files. Game commands return Success, Rejected with a reason, or PendingCommit; repeated Continue/purchase taps cannot enqueue duplicates. The game supplies icon/text bindings to shared presenters.

| View | Required data / actions |
|---|---|
| HUD and pad labels | Active job, outstanding wood/metal, held count/capacity, pause; inactive pads visibly disabled |
| Recovery hint | Capacity blocked or unusable load → indicate return pad; never force reset |
| Job complete | Finished object, yard progress, Continue once |
| Yard complete | Accent unlocked, choose/equip, confirmed replay or finish |
| Pause/settings | Sound/music/haptics/reduced effects; back closes top overlay; settings persist |
| Save recovery | Retry or valid backup/recovery choice; reset only explicitly confirmed |
| P1 shop | Balance, exact price, preview, ownership, purchase/equip states |
| P1 optional bonus | Exact +20 coins, separate equally visible Continue, unavailable state when no ad |

Use shapes/icons as well as colours, readable text scaling and safe-area layout. Initial button sizing target is at least 48 device-independent pixels mapped through Canvas scaling, verified on phones. Reduced effects removes long bursts/travel but never hides state changes. No screen shake is required. Localization keys can be supported without buying a service.

Progression keeps permanent first-clear IDs, unlocked palette IDs and selected palette separately from ActiveRun. Yard milestone claim grants palette_yard001 once. Gate state derives from completed awning. Replaying does not revoke cosmetics, and an invalid selected palette falls back to an owned/default palette.

P1 WalletModel uses checked integer coin arithmetic. RewardTable remains first clears 40/60/80, replays 20/30/40, with one reward type per clear. ShopService validates balance/ownership and commits coin debit plus cosmetic entitlement together. Palette packs remain 60 and 120 coins; an owned nonconsumable cannot be bought twice. Preview cancellation spends nothing, and equip is separate from purchase. Pickup counts never mint currency.

Claim keys include game/run/job, or game/yard/milestone for permanent unlocks. Keep only accepted claims for the active run plus permanent first-clear/milestone flags so ordinary replay does not grow an unlimited ledger. Reject stale run commands. Future ad claims retain offer tokens/pending state long enough to handle valid delayed callbacks; their pruning policy is part of the later provider integration.

Upgrade, mission and achievement boundaries are optional future modules, not speculative implementations now. IAP needs separately approved purchase verification, entitlement/restore/refund design; a local wallet cannot authorize real payments.

## Configuration schemas and storage details

ScriptableObjects author immutable definitions. Bootstrap converts their data to Core-friendly models; runtime mutations never overwrite definition assets. The primary configuration schemas are:

| Definition | Required fields |
|---|---|
| MaterialDefinition | Stable ID, display key, icon/shape, prefab/material, cue key |
| InventoryDefinition | Capacity, radius, stack anchors/visual limit |
| RecipeDefinition | ID, ordered material ID/positive quantity entries |
| JobDefinition | ID, recipe/build IDs, prerequisite, next job and unlock IDs |
| YardDefinition | ID, scene, ordered jobs, spawn/supply/pad/gate bindings, bounds |
| AssemblyDefinition | Build ID, thresholds/part poses, final pose and feedback |
| TuningDefinition | Movement/dead-zone, scan/dwell/deposit/respawn timing and limits |
| PaletteDefinition | ID, preview/material overrides, unlock; P1 price |
| RewardTableDefinition | Config version, first/replay/milestone rewards; P1 bonus |
| UIThemeDefinition | Icons, fonts, panel skin, text keys |

Validate unique IDs, nonnegative counts, positive recipes/capacity, asset references, supplied material types, acyclic ordered jobs, valid unlock/gate references and unambiguous pad volumes. Multitrip recipes exceeding capacity are valid. Automated scene checks support, but cannot replace, real cart reachability tests. Released ID changes require migration rather than reusing an ID for unrelated content.

Persist explicit DTO fields and ID/count entry lists, not runtime Dictionary/interface object graphs. Envelope fields: schemaVersion, contentVersion, revision, payload byte length/checksum. Payload: settings, first-clears/unlocks, selected accent, current run/job/phase, inventory, deposits, completion/claims and optional P1 wallet. Gate is derived, not a second conflicting saved authority.

Use Application.persistentDataPath. Optional player position is validated against bounds/collision clearance; unsafe positions reset to a safe spawn with cargo/progression retained. Physical pickup locations do not need saving because supplies replenish. Local files are inspectable and not cheat-proof or backed up automatically by this design.

The two slots are slot_a.json and slot_b.json. Never truncate the highest valid slot while committing. Encode the small snapshot with JsonUtility on the main thread; use explicit lists/fields it supports. Only plain bytes/paths enter background disk I/O. No Unity object is accessed on the writer thread. Write/flush/close inactive slot and validate readback before main-thread publication. An interrupted inactive write leaves the preceding valid revision available. Checksum detects accidental corruption, not malicious edits. Test real-device flush and process-kill behaviour before claiming durable persistence.

Dirty pickup/settings checkpoints start around two seconds plus lifecycle transitions and share the single writer. A checkpoint cannot overtake a deposit/reward transaction. A final deposit includes inventory, objective, first-clear/milestone and completion-panel phase together; Continue and replay each have their own transaction. Recent uncommitted pickups may roll back on abrupt kill, while displayed committed deliveries must survive ordinary process termination under the tested storage conditions. If both slots are invalid, preserve them and request explicit recovery/reset. A newer schema is never silently overwritten. Migration transforms copies and is tested before writing a new schema.

## Required asset inventory and source decisions

These are production requirements, not acquired assets. Greybox all of them first. Custom Blender work should define the game's identity; generic support assets can come from properly licensed compatible libraries. Counts and triangle caps are proposed budgets, not measurements.

| Asset group | Required quantity/content | Create or source | Import/production requirement |
|---|---|---|---|
| Worker | 1 friendly low-poly worker, 1 rig | Blender custom; licensed base only if suitable | Aim ≤4k triangles, one material/skin, hands fit cart |
| Cart | 1 body and wheel set with stack anchors | Blender custom | Aim ≤2k triangles; controlled-root pivot, wheels visual only |
| Materials | 1 plank, 1 angular ingot | Original primitives or Blender | ≤300 triangles each, shared materials, distinct shape/colour |
| Bench | 1 kit, about 3–5 assembly groups | Blender custom | Separate part transforms; aim ≤2k triangles complete |
| Awning | 1 kit, about 4–6 groups | Blender custom | Static fabric, no cloth sim; aim ≤3k triangles |
| Garden pavilion | 1 signature shelter and 2–3 planter/plant variants, about 5–8 groups | Blender custom; licensed plants optional | Aim ≤8k triangles combined, merge tiny static details |
| Gate | 1 gate/hinge and frame | Blender custom | Explicit open/closed poses, simple obstacle collider |
| Yard shell | Ground, 2–3 wall/fence modules, corner and markings | Primitives, Blender or licensed low-poly kit | Consistent scale, simple static collision, no large terrain system |
| Supply/return props | 2 supply bins, 1 return station, 2 material signs | Blender or licensed compatible props | Clear silhouettes and readable requirements |
| Background decoration | Roughly 6–10 optional crate/plant/pipe/roof modules | Licensed library preferred where coherent | Decoration layer; low priority and cheap rendering |
| Character animations | Idle/push-idle and walk/push-walk; optional celebrate later | Blender or licensed rig-compatible clips | Root motion off, two-state speed blend, loop/hand alignment verified |
| Assembly motion | 3 build sequences, gate opening, pickup/deposit arcs | Unity-authored transforms | Deterministic final state; no reward-bearing animation event |
| Materials/textures | Shared palette, ground/worker/scrap/build materials; 1–2 atlases where useful | Original or licensed textures only as needed | Most textures 512–1024, no routine 4K maps |
| Gameplay sounds | Wood/metal pickup, deposit, full cue, return, gate, complete, unlock, wheel/step loop | Original audio or individually licensed library | Around 10–12 cues; mono short SFX where appropriate; rate limits |
| UI sounds/music | Click/confirm/error; optional one calm music loop | Licensed/original | Music optional in earliest playable; no ripped tracks |
| UI icons/font | About 12–16 material/control/settings/replay/accent icons; one readable font family | Original set or coherent licensed source | Keep licenses; readable small icons, TMP glyphs/fallback verified |
| UI prefabs | HUD, labels, joystick, buttons, pause/settings, completion/recovery, accent picker | Unity uGUI original theme | Reusable controls; theme sprites remain game-owned |
| VFX | Pickup arc, small deposit cue, completion burst | Unity Particle System/transform driver | About 3 pooled effects and reduced-effects variants |
| Store media | Icon, screenshots and listing visuals | Later, from approved identity and actual build | Not needed for P0; concept art is not live-game proof |

Use Blender for source meshes/rigs with metre-based scale, applied transforms, predictable pivots and named assembly parts. Export FBX and necessary textures; test one worker and one build kit before creating the rest. Disable unwanted cameras/lights, inspect material slots and avoid negative-scale rigs. Do not auto-generate detailed mesh colliders for moving props. Keep sources outside Assets and exports in the theme content folders.

Potential licensed support source: Kenney's official FAQ states game assets on its asset pages are CC0 and can be used commercially [T10]. Retain the exact license included with each chosen pack. For Unity Asset Store or other libraries, check the specific item's license, seat/redistribution/attribution requirements, modification rights, URP compatibility, dependencies and rig format; a free download is not automatically an unrestricted license. No paid pack or download is selected in this phase.

When actual asset import begins, add one asset-register table with path, author/source, exact license/proof, modifications, attribution and dependency notes. Do not create dozens of empty asset documents now. Reuse in future games requires rights for those uses too.

## Audio, effects and analytics implementation

AudioService provides Music/SFX/UI groups, pooled sources and per-cue cooldowns. The game maps cue IDs to clips; shared modules do not contain theme sounds. Sound and effects follow accepted/committed outcomes. Loading an already finished build does not replay its unlock chord or grant. Haptics are optional and capability-checked. Pool scraps, attraction arcs, deposit streaks and a capped completion burst; no physical collision per stack piece.

Local analytics uses bounded JSONL, initially rotating around 5 MB total; log failure does not block progress or delete saves. No network upload or ad identifier is required in P0. Common event fields and event names are specified above. Record command outcomes, not animation callbacks. Developer export is optional and separate from the player's normal flow. External telemetry requires later audience/data decisions and retention-period documentation.

NoAds reports unavailable immediately. P1 separates offer/request/load/show/reward-earned/close/fail events; only reward-earned can create a bonus claim, and late callbacks must match their valid offer/run context. Ordinary progress never waits on provider readiness. SDKs live in their own later adapter assemblies and are added one at a time with consent/testing. A client-only local file cannot guarantee recovery of an unpersisted ad reward after process death; investigate provider verification/support recovery before production promises.

## Android acceptance and optimization details

The proposed limits above are engineering budgets. Select an actual lower-end ARM64 phone with 3–4 GB RAM plus a mid-range phone; models/OS versions remain unknown. Record device, refresh rate, battery/thermal state, build/config hash and measurement method. The 300 MB app-memory target means Android PSS; Unity tracked allocations are a separate measure and must not be compared as if identical.

Profile a development build for diagnosis and a release-like IL2CPP build for acceptance. Capture a ten-minute warmed replay at normal and maximum pickup/effect density, plus a twenty-minute thermal stability run. Record p50/p95 frame time, CPU/GPU bottlenecks, allocations, memory and load time. Target steady 30 fps, p95 active-play frame time ≤33.3ms, no crashes/ANRs or progressive severe stutter. Do not invent a battery-per-hour guarantee. Measure compressed APK and installed size separately; the existing <100 MB target is compressed prototype package size.

One base camera, no baseline post-processing, simple materials, constrained directional lighting/shadows, static batching/instancing only where measured useful. Prefer baked-looking lighting/blob shadows if realtime shadows exceed budget. No per-frame scene searches, recurring HUD layout rebuilds or LINQ/string allocations in the hot loop. Snapshot/log encoding may allocate bounded amounts away from interaction bursts and must be measured. Pool active scraps (≤80), twelve stack visuals, effects and audio. Quality fallback removes shadows/particles before damaging controls or requirement readability.

## Small implementation steps and acceptance gates

This table subdivides M1–M4 from DEVELOPMENT_ROADMAP.md. It preserves the total initial 40–80h allocation, excluding environment installation, beginner learning and major unexpected blockers. Estimates are not a launch date.

| Step | Output and dependency | Focused hours | Acceptance |
|---|---|---:|---|
| M0 | Approved blueprint; depends on approved GDD | Review | Explicit technical approval before project setup |
| M1a | Pinned editor/packages, asmdefs/scenes/build profile; depends on M0 and tooling | 3–6 | Plain IL2CPP/ARM64 smoke APK starts on actual phone |
| M1b | Touch, cart collision and camera; depends on M1a | 5–10 | Move/stop/back/focus behaviours pass; no stuck input |
| M2a | Inventory, pickup pool, supplies/return; depends on M1b | 5–9 | Capacity and duplicate-pickup invariants; no resource softlock |
| M2b | Bench recipe, pad timing and save transactions; depends on M2a | 7–13 | One complete durable bench; write-failure/process-kill cases pass |
| M3a | Awning/pavilion, shortcut and ordered jobs; depends on M2b | 5–10 | Correct recipes; reachable shortcut; two-load pavilion |
| M3b | Completion/replay, accent, HUD/settings/recovery; depends on M3a | 7–14 | One milestone claim; settings/unlocks survive replay/restart |
| M4a | Basic sound/effects/local events and validators; depends on M3b | 3–7 | Muted/reduced-effects readability; no reward from animation |
| M4b | Real-device stress/lifecycle/profile and blocker fixes; depends on M4a | 5–11 | P0 test matrix and recorded device budgets pass or exceptions escalated |

Re-estimate after M1b and M2b. At 2–3 focused hours daily, 40–80 hours is roughly 3–6 weeks if working every day; learning/setup can add substantial time. Use small reviewable commits, not one giant generated code drop.

M5 observes 10–20 independent testers; M6 polishes a small art slice; M7 adds economy/test services after gameplay evidence; M8 measures cohorts; M9 prepares a reviewable signed release. Their existing roadmap gates remain in force. No publisher, acquisition budget or store submission is authorized by this plan.

## Test matrix and completion evidence

TESTING_GUIDE.md remains the checklist. This blueprint's two-slot save semantics refine its earlier generic current/backup wording.

| Layer | Required cases | Gate |
|---|---|---|
| Domain/EditMode | Simultaneous full-capacity pickups; wrong/excess items; integer bounds; first-clear/replay exclusivity; duplicate claims; invalid transitions | Pass before domain feature merge |
| Storage | Higher valid slot wins; interrupted inactive write; checksum error; both invalid; unknown/new schema; migration; write failure/low storage | Pass before calling saves complete |
| Race tests | Pickup/settings during pending deposit; repeated Continue; pad exit during in-flight commit; checkpoint order; stale run command | No newer-state overwrite, hidden queue or duplicate grant |
| PlayMode | Query masks/buffer limits, UI pointer blocking, dwell interruption, supplies, gate reload, scene unload and duplicate-root prevention | Pass before P0 sign-off |
| Android lifecycle | Background/resume with touch held, cold start, process kill at transaction stages, offline play and update preserving package ID | No blocked ordinary progression; limitations recorded |
| Performance | Full pools/effects, warmed replay, repeated resets, memory/GC and thermal behaviour | Real-device measurements against budgets |
| UX/accessibility | No coaching, muted/reduced-effects, colour-independent requirements, text scale and safe areas | Understandable first job and recovery |
| P1 services/economy | No fill/error/late callbacks, consent change, repeated rewards, insufficient balance, repeat owned purchase | Core play unaffected; no double credit/debit |

Record build/config, exact device/method, expected/actual result, reproduction, severity and evidence. P0 exit needs all three jobs/replay on Android, tested persistence at declared boundaries, no blocker/critical issue and actual profile results. Editor-only or source-only work is never labeled Android verification. Final assets/SDKs trigger relevant regression profiling because their workload differs.

## Technical risk register

| Risk / early warning | Prevention and response |
|---|---|
| Collecting feels like chores, few voluntary replays | Observe M5; tune route choice/shortcut value within approved mechanics before adding rewards or content |
| Cart clips corners or cannot turn | Validate combined footprint in M1b; conservative collider and authored path widths; seek approval for route-design changes |
| Duplicate pickups/completions/rewards | Token reservation, serial commands, unique claim IDs and no animation authority |
| Saves stall 0.12s delivery cadence | One writer, bounded pending work and early M2b device profiling; adjust cadence/checkpoint engineering explicitly, never silently weaken persistence |
| Corruption/interrupted write loses progression | Two slots, checksum/revision, joint inventory/objective/reward transaction, explicit recovery and process-kill tests |
| Wrong load or locked material deadlocks progress | Return pad, replenishing supplies and whole-yard reachability tests |
| Gate visual/collider disagrees after restart | Derive both from completed awning; apply final pose on load; presentation watchdog |
| Studio core imports restoration types | Assembly reference gate, Core ports and theme-neutral objective test |
| Framework grows before playable loop | Implement only real P0 seams; postpone missions/upgrades/providers |
| Licensed assets mismatch art/rig/URP or rights | One import sample and per-asset license check before bulk import; custom signature assets |
| Android plugin/Gradle/stripping problems | Early ARM64 smoke test; pin toolchain; add SDKs one at a time later |
| Low-end memory/thermal degradation | Pooling, scene budgets, real-device warmed tests and measured quality tiers |
| Old ad callback or double cosmetic debit | Offer/run validation and atomic claims/purchase transactions; P1 fault tests |
| Editable local coins exploited | Accept offline prototype threat model; local JSON never authorizes paid entitlements |
| Content/cost scope grows | First-yard acceptance gate, later feature approvals and effort re-estimates |
| Retention/LTV insufficient despite attractive art | Measure cohorts/economics before paid scale; no income guarantee |

These are risks identified before implementation, not observed defects. Track evidence as development proceeds.

## Approval and handoff checklist

The technical proposal is ready for review: module/assembly boundaries, folder map, scene/prefab contracts, gameplay/UI/economy rules, content schemas, two-slot persistence, assets/source plan, Android baseline, small milestones and test/risk gates.

On approval, record the blueprint version and start M1a. Before setup verify actual available Unity/Android tooling and exact supported patch/package versions. Before performance claims identify the phones. Before SDK/public testing decide audience/countries and privacy/data requirements. Before release finalize package ID/signing, name clearance, asset licenses and current store rules. None of those decisions reopens the approved game concept.

Create only files needed for the current milestone. Do not produce a second GDD, duplicate this blueprint or generate all future stubs. If the runtime cannot execute Unity/Android builds, report that exact limitation and provide reproducible setup instructions; do not call source files a tested APK. Wait for user approval before implementation.

### Additional official references checked 3 November 2026

- T5, Unity 6.3 assemblies: https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/script-compilation/assembly-definition-files/assembly-definitions-intro
- T6, Unity 6.3 ScriptableObject data: https://docs.unity.com/en-us/engine/6000.3/manual/scripting/get-started/fundamental-unity-types/class-scriptable-object
- T7, persistent save path: https://docs.unity.cn/6000.3/Documentation/ScriptReference/Application-persistentDataPath.html
- T8, Unity 6.3 IL2CPP: https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/scripting-backends/il2cpp/il2cpp-introduction
- T9, Unity 6.3 Android Player settings: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/class-player-settings
- T10, Kenney official licensing FAQ: https://kenney.nl/support

Design choices, estimates and performance limits are ours, not quoted platform guarantees. No gameplay code, Unity project, asset import, SDK integration, benchmark or game test has been executed in Phase 2.
