# Scrap to Skyline — Asset and production plan

Version 0.1 · 3 November 2026 · Phase 5 complete for review; approval pending

## 1. Scope and document ownership

The owner's “ok” following the Phase 4 delivery approves the roadmap and permits Phase 5 planning. This document expands the production detail behind `TECHNICAL_ARCHITECTURE.md` v0.2, **Required asset inventory and source decisions**. That section remains the technical baseline; this file is the detailed production backlog, not a replacement architecture, GDD, folder blueprint or roadmap. No standalone production plan previously existed.

References: root `DEVELOPMENT_ROADMAP.md` v0.2 and `PROJECT_SETUP_BLUEPRINT.md` v0.1; archived `GAME_DESIGN_DOCUMENT.md` and `GAME_THEME_CONFIGURATION.md`. Original documents and ZIP remain unchanged. All asset entries below are **planned/not created or acquired**. No package, asset, Unity project, Blender file or implementation was installed, downloaded or generated in this phase. Public source/license pages were researched only.

Coverage is complete for the approved first yard and its limited production slice. Later economy/UI and store media are identified for scheduling; their detailed monetization, testing and publishing plans remain Phases 7, 6 and 8 respectively. New districts, mechanics, upgrades, crowds, animals, weather, combat and additional characters are outside this inventory.

## 2. Art direction and production priorities

Preserve one friendly low-poly worker, compact cart, teal clothing, orange rectangular wood, blue angular metal and warm neutral ground. Use chunky silhouettes and clear part changes at the fixed angled camera. Shape/icon cues accompany colour. Buildings remain low enough to preserve visibility. Prefer shared palette materials and restrained lighting over detailed surfaces.

The missing historical concept board is not needed to block out the game and must not be regenerated automatically. Approve a small original worker/cart/bench style sample before polished production. Source material may supply generic support pieces; signature restoration models stay visually coherent and game-owned.

| Production priority | First functional need | Finish target | Rule |
|---|---|---|---|
| A — loop-critical | M1b–M2b Prototype | Greybox first; refine at M6 | Worker/cart footprint, two scraps, bench, supply/return cues, minimum UI |
| B — full-yard critical | M3a–M4b MVP/P0 | Functional/readable at P0; polish at M6 | Awning/pavilion/gate, milestone accent, full UI, basic sound/effects |
| C — presentation polish | M6 Alpha, after M5 evidence | Limited accepted slice | Final rig/models, cohesive surfaces, refined icons/audio; optional cheap dressing |
| D — later validation/release | M7 Beta / M9 Release | Only after applicable planning and authorization | Coin/shop/optional-ad visuals, consent-provider resources and honest store media |

“Needed at P0” means its gameplay representation and feedback exist; it does not require a polished Blender model before testing. Original primitives and simple authored UI are valid temporary assets. Quantity means unique authored assets/kits, not spawned instances. Reuse one mesh for many pieces, wheels, pads or signs.

## 3. Required 3D models and environment inventory

Paths below are relative to `Assets/Games/ScrapToSkyline/Content/` unless explicitly marked otherwise. Exact ownership and naming follow setup blueprint §§2–3. Blender sources belong in root `ArtSource/Blender/`; Unity-ready FBX exports go to `Art/Models/`; assembled gameplay objects go to the stated `Prefabs/` category.

| ID | Model / unique quantity | Required contents and constraints | Production choice | Priority / first use | Prefab category |
|---|---|---|---|---|---|
| MOD-01 | Worker: 1 mesh and 1 rig | Friendly worker; readable teal clothing; hands align with cart; one skin/material where practical; aim ≤4k triangles | Custom Blender; licensed base only after one compatibility/style sample | A / M1b proxy; M6 final | WorkerCart/ |
| MOD-02 | Cart: 1 kit | Body, handle, visual wheel set; wheel mesh may be instanced; controlled-root pivot; 12 stack anchors are transforms, not 12 new models; aim ≤2k triangles | Custom Blender | A / M1b | WorkerCart/ |
| MOD-03 | Wood scrap: 1 mesh | Orange rectangular plank, distinct outline; aim ≤300 triangles | Primitive first; Blender refinement only if useful | A / M2a | Pickups/ |
| MOD-04 | Metal scrap: 1 mesh | Blue angular ingot; shape distinct from wood; aim ≤300 triangles | Primitive first; Blender refinement if useful | A / M2a | Pickups/ |
| MOD-05 | Bench: 1 assembly kit | About 3–5 independently revealable groups: supports, seat, back where used; parts are not tied one-for-one to recipe units; aim ≤2k triangles finished | Custom Blender | A / M2b | Builds/ |
| MOD-06 | Awning: 1 assembly kit | About 4–6 groups: posts, frame, braces and static fabric; no cloth simulation; aim ≤3k triangles | Custom Blender | B / M3a | Builds/ |
| MOD-07 | Garden pavilion: 1 assembly kit | About 5–8 groups: supports, beams, roof, planters and greenery; aim ≤8k triangles including its planting | Custom Blender shelter; selected licensed plants possible | B / M3a | Builds/ |
| MOD-08 | Shortcut gate: 1 kit | Frame, hinged gate and explicit open/closed pivots; opening does not obscure route; simple separate collider | Custom Blender | B / M3a | Gate/ |
| MOD-09 | Yard ground: 1 base surface | Flat authored yard, approximately 18×22 starting blockout; no terrain system or detailed displacement | Unity primitive first; simple Blender ground if necessary | A / M1b | Environment/ |
| MOD-10 | Boundary wall/fence straight modules: 2–3 | Repeatable modules with consistent height/grid; low enough for camera visibility | Primitives first; Blender or compatible licensed kit at M6 | A / M1b | Environment/ |
| MOD-11 | Boundary finishing pieces: 1 corner and 1 end-cap | Reuse straight modules where possible; no extra building interiors | Blender or same licensed kit as MOD-10 | B / M3a; finish M6 | Environment/ |
| MOD-12 | Supply bins: 2 visual variants | Wood and metal bins may share one base mesh; contents/readable material cue differ; no simulated piles | Blender or licensed prop, game-owned wrapper | A / M2a | Environment/ |
| MOD-13 | Return station: 1 | Clearly different from supply/build pads; obvious place to return unwanted cargo; no shop/cash appearance | Primitive first; Blender refinement | A / M2a | Environment/ |
| MOD-14 | Material sign stand: 1 shared mesh | Two wood/metal sign faces using the same stand; icon/text plane is a graphic, not a unique model per label | Blender or simple primitives; original sign graphics | A / M2a | Environment/ |
| MOD-15 | Ground/pad marker: 1 reusable plane/disc if needed | Shared surface for supplies, return and three build-pad views; visual variations via material/UI, not duplicate geometry | Primitive; no Blender requirement | A / M2a; B build variants M3a | Pads/ |
| MOD-16 | Pavilion planting: 2–3 planter/plant variants | Small combined variants drawn from a tiny repeated planter/leaf kit; included in MOD-07 triangle cap, not additional scenery budget | Blender planters; original or licensed low-poly plants | B / M3a proxy; M6 finish | Builds/ |
| MOD-17 | Optional dressing: select up to 6–10 modules | Candidate set: small/large crate, barrel, short pipe, pipe elbow, vent, low planter, roof trim, utility box, fence detail; choose only what fits the scene budget | Coherent licensed support preferred; no bulk pack import | C / M6; optional | Environment/ |

Only MOD-01 adds a skinned character. Supply stock visuals, carried stacks and deposited pieces reuse MOD-03/04. Planters/greenery are counted within the pavilion kit, not a second complete garden. Signs/markers provide visual clarity, not new gameplay. Optional dressing never obstructs supplies, return access, cart turns or the shortcut.

Production excludes interiors, NPC crowds, individual screws/bolts, physical scrap collisions, dynamic trailers and ambient animals. Simple collision proxies are authored in Unity; detailed moving mesh colliders are unnecessary. Collision and reachability acceptance remain in the architecture/Phase 6 plan.

## 4. Animation and assembly inventory

| ID | Motion / quantity | Authoring location | Requirements / dependencies | Priority |
|---|---|---|---|---|
| ANIM-01 | Push-idle loop: 1 | Blender rig clip → Art/Animations/ | Worker relaxed with hands at handle; no root motion; can be a simple held pose initially | A / M1b proxy, M6 final |
| ANIM-02 | Push-walk loop: 1 | Blender or licensed rig-compatible clip → Art/Animations/ | Speed-driven blend from idle; feet/hand alignment checked against actual cart; no root translation | A / M1b proxy, M6 final |
| ANIM-03 | Worker animator controller: 1 | Unity-authored, Art/Animations/ | Only required idle/walk states; movement state drives visuals | A / M1b; refine M6 |
| ANIM-04 | Bench, awning, pavilion assembly sequences: 3 | Unity-authored part transforms/configurations | Derived from committed per-material progress and authored part thresholds; explicit final poses on reload | A bench M2b; B others M3a |
| ANIM-05 | Gate opening sequence: 1 | Unity-authored, gate prefab | Pivot verified; collider clears when view is open; interrupted sequence recovers final pose | B / M3a |
| ANIM-06 | Pickup and deposit travel motions: 2 reusable patterns | Unity transform presentation/effects | Shared arcs, pooled; inventory/commit state is authority; no animation reward events | A collection M2a/M2b; refine M4a |
| ANIM-07 | Completion/control transitions: 1 reusable UI family | Unity UI presentation | Short readable fade/scale/selection; job celebration about 1–2s, skippable after first view; reduced-effects alternative | B / M3b–M4a |
| ANIM-08 | Celebrate clip: at most 1, optional | Blender or compatible source | Only if justified at M6; does not delay P0 or determine completion | C / optional |

No purchase of an animation controller/framework is required. The character has no combat/jump/emote library. A rig mismatch is resolved on one sample before producing more clips. Retargeting/import is future work; compatibility has not been tested in this phase.

## 5. Materials, textures, lighting and configuration assets

| ID | Planned assets | Initial quantity / approach | Location / milestone |
|---|---|---|---|
| SURF-01 | Shared palette/rendering materials | Worker, cart/accent, orange wood, blue metal, ground, boundary, fabric and planting roles; reuse colours/materials instead of one material per prop | Art/Materials/; functional M1b–M3a, polish M6 |
| SURF-02 | Optional base-colour atlases | Aim 1–2 where useful; most textures 512–1024px; no routine 4K/complex surface map stack | Art/Textures/; only if M6 sample demonstrates benefit |
| SURF-03 | Pad/sign/route markings | Small shared graphics/atlas; readable active/inactive/return states; use symbol plus colour | Art/Textures/ or UI/Theme/ according to actual asset use; M2a–M3a |
| SURF-04 | Accent options and swatches | Reuse existing cart mesh; base plus a minimal choice of unlocked colours; exact swatch count is a production choice for Phase 5 approval, not a new entitlement design | Art/Materials/ and Configs/Palettes/; M3b proxy, M6 finish |
| SURF-05 | Simple lighting setup | One constrained directional/ambient treatment; baked-looking palette, optional cheap shadow; no baseline post-processing/HDRI requirement | Yard scene plus approved Assets/Settings/ assets; M1a/M6 |
| SURF-06 | Assembly stage definitions | Three build definitions mapping progress thresholds to part groups/final poses | Configs/AssemblyStages/; M2b/M3a |
| SURF-07 | Theme/content definition instances | Existing materials, recipes, jobs, yard, tuning and palette definitions; no new schema | Existing Configs/{Materials,Recipes,Jobs,Yards,Tuning,Palettes}/; relevant M2–M3 task |

`Configs/Materials/` means wood/metal item definitions; `Art/Materials/` means render materials. Keep those separate. Immutable definitions are not save files. Stable IDs remain `mat_wood`, `mat_metal`, `yard_001`, `job_001_bench`, `job_002_awning`, `job_003_pavilion`, `gate_shortcut_001` and `palette_yard001`; filenames never generate or replace persistent IDs.

## 6. UI screens, controls and icons

UI is authored with the approved uGUI/TMP approach, not Blender. Generic controls/presenters may live under `Assets/Studio/UI/Prefabs/`; themed sprites, fonts and screens stay game-owned. No asset may introduce progression logic into a button or shared Studio component.

| ID | UI asset / quantity | Required states/content | First milestone |
|---|---|---|---|
| UI-01 | Gameplay HUD: 1 | Active job label; remaining wood/metal; held total/12; pause; readable overflow/text sizing | M2b minimal; M3b complete |
| UI-02 | Floating joystick: 1 | Base/thumb, active/inactive states; lower gameplay region; no UI touch leakage | M1b |
| UI-03 | Build-pad label: 1 reusable view, 3 job bindings | Material icons and remaining counts; active/inactive/complete | M2b/M3a |
| UI-04 | Capacity/return hint: 1 reusable view | Brief full-cart cue, unusable-load/return direction, optional inactivity waypoint | M2a–M3b |
| UI-05 | Job-complete panel: 1 | Finished-object name, yard progress and single Continue; no monetization button in P0 | M2b minimal; M3b complete |
| UI-06 | Yard-complete/accent picker: 1 | Saved unlock, swatch choice/owned/selected states, finish/replay | M3b |
| UI-07 | Pause/settings panel family: 1 | Resume, independent sound/music/haptics/reduced-effects settings, back closes top overlay | M3b |
| UI-08 | Confirmation dialog: 1 reusable component | Confirm/cancel yard replay; separate explicit destructive reset wording where offered | M3b |
| UI-09 | Save-recovery/error panel: 1 | Retry, valid backup/recovery choices, explicit confirmed reset; cannot imply an uncommitted save succeeded | M2b minimal; M3b complete |
| UI-10 | Shared control/theme kit: 1 | Button normal/pressed/disabled/selected/focus, panel, toggle, slider if needed, capacity bar, swatch frame and loading indicator | M1b–M3b; polish M6 |
| UI-11 | Font family: 1 | Readable licensed regular/emphasis faces; numerals/punctuation; TMP atlas/fallback for actual supported text | M2b/M3b; final M6 |
| UI-12 | P1 cosmetic shop/wallet view: 1 family | Coin balance, exact price, preview, owned/equip/insufficient states; two existing priced pack offers, no new purchase mechanic | D / M7 only |
| UI-13 | Optional reward-offer view: 1 | Existing +20 coins offer and equally visible Continue; unavailable/pending/failure states | D / M7 if approved |
| UI-14 | Consent/privacy entry resources | Provider-supplied interface plus required privacy-options entry as applicable; do not redraw a misleading consent form | D / M7 after Phase 7 decisions |
| UI-15 | Required attribution text/credits entry | Only if selected licenses require it; use a simple settings entry or approved external location according to exact terms | M6–M9 as required |

**P0 icon master list (16 glyphs):** `Wood`, `Metal`, `CartCapacity`, `Pause`, `Play`, `Close`, `Back`, `Sound`, `Music`, `Haptics`, `ReducedEffects`, `Replay`, `Return`, `Accent`, `Check`, `Arrow`. Reuse Play/Arrow for Continue/waypoint as appropriate; use crossed overlays for mute rather than a second full icon set. Settings may be text-labelled rather than needing an extra cog. Glyph count excludes button backgrounds and font characters.

Icon examples: `ICO_Wood.png`, `ICO_Metal.png`, `ICO_Return.png`. Start with a consistent original set or one coherent CC0 source; no mix of unrelated visual styles. Keep vector masters if authored; raster exports should remain readable at their actual phone size. Proposed 64–128px icon exports are a starting production choice, not a reason to force every atlas to the same size. UI readability, safe-area/text-scale and the architecture's 48dp initial touch-target aim require later device verification.

P1 adds only a coin glyph and optional reward/provider-approved symbols if needed. Cosmetic swatches/previews reuse real assets. There is no P0 banner slot, premium-gem icon, energy meter or intrusive ad overlay.

## 7. Visual effects inventory

| ID | Effect | Authoring / assets | Behaviour and reduced-effects version | First use |
|---|---|---|---|---|
| VFX-01 | Pickup attraction | Reused scrap mesh plus one shared arc pattern; optional tiny sparkle | Pooled; visual follows accepted pickup; reduced effects uses short/direct movement without hiding count change | M2a; polish M4a/M6 |
| VFX-02 | Deposit feedback | Reused scrap plus short streak/flash or pad pulse | Bounded one-transfer cue after committed delivery; reduced effects keeps count/part change and removes trail | M2b; polish M4a/M6 |
| VFX-03 | Job/milestone completion burst | One reusable capped Particle System/transform effect and small shared particle texture if needed | Recolour/reuse for milestone; short/skippable celebration, no shake requirement; reduced effects uses brief highlight | M3b/M4a; polish M6 |

Use one shared simple particle sprite where possible; do not import a VFX package to obtain three effects. Assembly and gate motion are already listed in §4, not extra particle systems. Pools and quality variants remain within the approved scene budget; no per-stack-piece physics or reward logic.

## 8. Sound and music inventory

Audio files go to game `Audio/SFX/` or `Audio/Music/`; mixer asset goes to `Audio/Mixer/`. Source recordings/design sessions belong in root `ArtSource/Audio/`. Source clips can be original recordings/synthesis or selected licensed clips; sound selection has not occurred.

| ID | Cue / initial quantity | Purpose / production requirement | Example stem | First use |
|---|---|---|---|---|
| AUD-01 | Wood pickup: 1 | Soft woody tick, clearly distinct from metal; rate-limit frequent collection | SFX_WoodPickup_01 | M4a |
| AUD-02 | Metal pickup: 1 | Light metallic tick without harsh ringing | SFX_MetalPickup_01 | M4a |
| AUD-03 | Deposit: 1 | Quiet committed-transfer cue; pitch variation can reuse clip | SFX_Deposit_01 | M4a |
| AUD-04 | Cart full: 1 | Mild cue with cooldown; never repeats every scan/frame | SFX_CapacityFull_01 | M4a |
| AUD-05 | Return: 1 | Confirms cargo release without implying money/reward | SFX_Return_01 | M4a |
| AUD-06 | Gate: 1 | Short hinge/open cue; not a long mechanical sequence | SFX_GateOpen_01 | M4a |
| AUD-07 | Job complete: 1 | Short chord; no extra reward granted by clip end | SFX_JobComplete_01 | M4a |
| AUD-08 | Milestone/unlock: 1 | Distinct brief accent chord; does not replay when loading owned content | SFX_AccentUnlock_01 | M4a |
| AUD-09 | Movement loop: 1 | Quiet wheel/footstep treatment, smooth start/stop; avoid unpleasant repetition | SFX_CartMoveLoop_01 | M4a, refine M6 |
| AUD-10 | UI click: 1 | Shared low-volume control feedback | SFX_UIClick_01 | M4a |
| AUD-11 | UI confirm: 1 | Shared confirmation, separate from gameplay completion chord | SFX_UIConfirm_01 | M4a |
| AUD-12 | UI error: 1 | Gentle rejection/recovery cue; visual explanation remains essential | SFX_UIError_01 | M4a |
| AUD-13 | Calm music loop: 0–1, optional | Original or licensed instrumental, gentle non-distracting loop; music can remain absent in earliest playable | MUS_YardLoop_01 | Optional M6 |

Baseline is 12 SFX cues and at most one music loop; alternate takes are optional polish, not additional required systems. A cue can reuse a licensed/original source with documented edits. Keep editable/lossless masters; short mono SFX where suitable; trim silence, avoid clipping and make loops seamless. Runtime compression/loading settings are selected against the eventual editor/device memory profile, not guessed now. Do not add long streamed ambience, voiceover or localization recordings for this slice.

Use separate Music/SFX/UI mixer groups and independent persisted settings. Sound follows accepted/committed state, pauses or stops appropriately with app state, and never supplies information absent visually. Haptics are device feedback patterns, not downloadable audio assets. Optional music must not delay M4b or M5.

## 9. Licensed source shortlist

Checked official public pages on 3 November 2026. These are **candidates**, not selected/downloaded assets or confirmed Unity imports. Specific files, rights, provenance, dependencies and compatibility still need review at acquisition. No purchase or new account is authorized by this plan.

| Candidate / official evidence | Suitable role | License finding and production decision |
|---|---|---|
| [Kenney support](https://kenney.nl/support) | Coherent support props, UI/icons and simple audio | Kenney states assets on its asset pages use CC0 and allow commercial use. Retain each chosen pack's license. Preferred support source; keep its logo out of our branding. |
| [Kenney UI Pack](https://kenney.nl/assets/ui-pack) | Optional base panels/buttons for UI-10 | Official page lists CC0. Candidate for a consistent control skin, not a complete game UI or gameplay code dependency. |
| [Kenney Impact Sounds](https://kenney.nl/assets/impact-sounds) and [Interface Sounds](https://kenney.nl/assets/interface-sounds) | Material/return/gate ticks and UI cues | Official pages list CC0. Audition only relevant files later; names alone do not prove a suitable sound. Original short chords/movement recordings may fill gaps. |
| [Quaternius FAQ](https://quaternius.com/faq.html), [Ultimate Nature Pack](https://quaternius.com/packs/ultimatenature.html) | Small low-poly foliage; possible compatible character base | FAQ permits commercial model use/modification under CC0; nature pack page lists CC0 and FBX/OBJ/Blend. Select 2–3 coherent plant variants, not a full environment. Worker/cart fit still needs a sample. |
| [Poly Haven asset license](https://polyhaven.com/license) | Occasional ground/material reference or downscaled texture if needed | Its assets use CC0. Photorealistic/high-resolution assets may require substantial simplification; optional fallback, not a reason to add HDRI/PBR complexity. |
| [Google Fonts official overview](https://developers.google.com/fonts/) | One readable UI font family | Official overview permits commercial projects; retain the exact chosen family's license and comply with its terms. Font/fallback selection remains unmade. Bundle required font assets for offline play. |
| [Unity Asset Store EULA FAQ](https://assetstore.unity.com/browse/eula-faq), [terms](https://unity.com/legal/as-terms) | Optional gap-filling low-poly props or compatible clips after free/custom options | Store assets are licensed, not transferred as unrestricted raw content. Check exact standard/non-standard/restricted terms and seat/entity requirements. No paid pack is required or selected; any purchase needs separate authorization. |

The suitability judgments above are production recommendations based on the approved style, not measured import/performance results. Prefer original work and clearly documented CC0 support to reduce attribution/integration overhead. Other licenses can be considered case by case; do not treat “free,” a store thumbnail or a search result as a commercial-use grant. Do not use competitor assets, scraped images or unknown-author audio. Generated concept images, if later authorized, would remain references until actual 3D/UI production and rights review; none are requested here.

## 10. Naming, folders and reusable ownership

Apply existing setup conventions; the examples below map this inventory to them rather than introducing a new system.

| Asset type | Example name | Planned location |
|---|---|---|
| Editable original mesh/rig | Worker.blend, Cart.blend, Bench.blend | ArtSource/Blender/ |
| FBX export | MD_Worker.fbx, MD_BuildPavilion_001.fbx | Game Content/Art/Models/ |
| Worker/cart gameplay wrapper | PF_WorkerCart.prefab | Game Content/Prefabs/WorkerCart/ |
| Pickups/builds/gate | PF_PickupWood.prefab, PF_BuildBench_001.prefab, PF_ShortcutGate.prefab | Game Content/Prefabs/{Pickups,Builds,Gate}/ respectively |
| Props/pads | PF_SupplyWood.prefab, PF_ReturnPad.prefab | Game Content/Prefabs/{Environment,Pads}/ respectively |
| Rendering material/texture | MAT_WoodOrange.mat, TEX_Worker_BaseColor.png | Game Content/Art/{Materials,Textures}/ respectively |
| Clip/controller | AN_Worker_PushWalk.anim, AC_Worker.controller | Game Content/Art/Animations/; imported FBX clips may remain subassets of their model |
| VFX prefab/texture | PF_VFX_CompletionBurst.prefab, TEX_ParticleSoft.png | Game Content/Art/VFX/; shared texture may be in Art/Textures/ |
| Icons/font/theme | ICO_Metal.png, original font filename, FONT_Family TMP asset, UI_PanelBackground.png | Game Content/UI/{Icons,Fonts,Theme}/ respectively |
| Themed screen prefab | PF_HUD.prefab, PF_SaveRecovery.prefab | Game Content/UI/Screens/ |
| Shared neutral control | PF_Button.prefab | Assets/Studio/UI/Prefabs/; game skin referenced separately |
| Definition instance | SO_Recipe_Bench_001.asset, SO_Assembly_Bench_001.asset | Game Content/Configs/{Recipes,AssemblyStages}/ respectively |
| Sound/music/mixer | SFX_WoodPickup_01.wav, MUS_YardLoop_01.ogg, MIX_Main.mixer | Game Content/Audio/{SFX,Music,Mixer}/ respectively |
| Licensed source pack | Vendor/PackName with original names/notices | Assets/ThirdParty/; game-owned wrappers reference it |

“Game Content/” in this table means `Assets/Games/ScrapToSkyline/Content/`, not a new folder named GameContent. Names are ASCII/PascalCase with established prefixes and stable variant indices; do not use Final/New/Copy suffixes. Keep third-party internal names and essential package resource locations intact. Never duplicate a source mesh into Studio just to claim reuse. Preserve .meta GUIDs on later moves and do not create empty folders/.gitkeep files now.

Third-party source modifications remain in a clearly attributable location with notes; a derived game-owned wrapper does not erase the source license. Blender sources stay outside Assets so building the game does not require Blender. Original art belongs to the game's identity; shared technology may be reused without importing restoration-specific models or art rights.

## 11. Production sequence and handoff gates

| Batch | Depends on | Work / accepted handoff | Roadmap alignment |
|---|---|---|---|
| 1 — footprint blockout | Later implementation authorization and M1a | Worker/cart proxies, yard shell, joystick; validate cart silhouette, scale, corners and camera | M1b; no polished art prerequisite |
| 2 — interaction vocabulary | Batch 1 and inventory/pad systems | Wood/metal, bins, return, signs, bench groups and minimum labels; readable without sound/colour-only cues | M2a–M2b |
| 3 — complete greybox yard | Durable bench accepted | Awning/pavilion/gate groups, route markings, HUD/completion/accent/settings/recovery; all required materials reachable | M3a–M3b |
| 4 — minimum feedback | Batch 3 plus relevant committed-state bindings | Basic cues, three bounded effects, reduced-effects/mute, local-event observations; validate real-device budgets | M4a–M4b; M5 observes this build |
| 5 — style/import sample | Positive M5 or revised retest; approved production scope | One worker rig plus one bench kit, cart hand/handle fit, shared palette and one UI example; record rights and Android appearance before bulk production | M6.1 |
| 6 — finish accepted slice | Sample accepted | Prioritized final models, animation loops, polished UI/audio and only useful low-cost dressing; variations reuse existing kit | M6.2–M6.4 |
| 7 — later UI/media | Applicable approved Phases 7/8 and authorization | Shop/reward/provider resources at M7; icon/listing screenshots from accepted gameplay at M9 | D; not P0 production |

For original Blender exports: metre-based scale, applied transforms, named parts, sensible ground/cart/hinge pivots, consistent normals, no unintended cameras/lights and no negative-scale rig assumptions. Verify one FBX, material slots, loop and build final pose in the selected editor before repeating the workflow. A model's visible bounds must fit the approved controller/path footprint; an artist may not silently narrow gameplay routes.

Per-asset handoff requires: inventory ID; source/export/prefab paths; author/license evidence; scale/pivot/part names; material/texture usage; animation/root-motion notes if applicable; approximate triangle/texture counts; status and known issues. At integration, verify static/animated silhouettes from the actual camera, missing materials/references, correct save-derived final pose and device cost. Phase 6 will define the full test matrix rather than duplicating it here.

The roadmap's **M6 24–60h** remains its existing limited-slice allocation, not a guarantee that a beginner can create every final asset from scratch within it. Time spent on P0 proxies/feedback is already part of M1–M4; do not add it twice. Log sample-production effort at M6.1, compare custom versus licensed support, and re-estimate the remaining batch before bulk work. Custom worker rigging, hand alignment, assembly kits and audio polish are likely sources of extra time. Any expansion beyond the approved slice or purchases requires an explicit decision.

## 12. Provenance and production tracking

Use this inventory's IDs for future task/asset cross-references. Do not create dozens of empty asset documents. When acquisition/import starts, maintain **one asset-register table** associated with this plan with:

`Inventory ID | Asset path | Creator/source URL | Pack/version | Acquisition date | Exact license/proof location | Modifications | Attribution text/location | Permitted project/team use | Dependencies | Reviewer | Status`

Track assets as **Planned → Approved to produce/source → In progress → Imported → Reviewed → Accepted**, or Blocked with a reason. “Source checked” is not Imported/Accepted. Keep license text and required notices with each pack, and evidence of purchase/permission privately where appropriate. Before later source sharing or reuse in another game, check that actual license's raw-file/team/distribution rights; code reuse does not grant art redistribution rights.

No asset has passed import, style, license-per-file or device acceptance yet. No exact font, music track, purchased pack or outsource arrangement is selected. These are future sourcing tasks within the authorized production budget.

## 13. Phase 5 completion and stop point

Delivered: required character/environment/prop models; animation, UI/icon, material, VFX, SFX/music inventories; Blender/source decisions; official licensed-source shortlist; existing naming/path mappings; milestone priorities and production handoffs. The game concept, recipes, architecture and approved roadmap are preserved.

**Await owner approval of Phase 5.** After approval, continue with **Phase 6: Testing & Optimization Plan**, using the existing testing guide as its starting point. Do not begin Phase 6, monetization/release planning, coding, project creation, package installation or asset acquisition automatically.
