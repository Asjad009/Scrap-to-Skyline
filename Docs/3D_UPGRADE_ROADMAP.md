# Scrap to Skyline: 3D asset and movement upgrade roadmap

Planning audit dated **4 November 2026 (IST)**. Target: `m2a-inventory-collection`, accepted source **29eddfb68a81609ac2dbcbab85386620e5b3a7a2**.

**Recommendation:** use an optimized Regular-proportion **Quaternius Universal Base Characters** derivative with **Universal Animation Library** in-place animations and Unity Mecanim. Keep the compact cart and restoration structures game-owned. Select a small **Downtown City MegaKit** dressing subset and at most three **Ultimate Nature Pack** plant variants. Unify them with the existing teal/orange/blue, warm-neutral art direction.

This is a proposal, not asset or implementation acceptance. No asset archive was downloaded, viewer model fetched, purchase made, Unity import performed, gameplay code changed, scene regenerated, or M2b work started. Main, the accepted implementation, existing assets and existing verification files were left untouched. This new planning document is the only requested deliverable added to the workspace.

## 1. Audit of the accepted implementation

### Worker, cart and scene

The saved scene is `Assets/Games/ScrapToSkyline/Content/Scenes/Yard_001.unity`. Its hierarchy is:

```text
M1bBlockout
  WorkerCart                 CharacterController, MovementMotor,
                             PickupScanner, InventoryStackPresenter
    WorkerProxy              built-in capsule
    CartProxy                built-in cube
    WheelProxy (four)        built-in spheres
    HeldMaterialStack        empty transform; runtime cargo children
```

There is no imported character mesh, skeleton, Animator, SkinnedMeshRenderer, animation controller or animation clip in the project. Retargeting therefore concerns future assets, not the existing capsule.

| Current element | Verified configuration | Consequence |
|---|---|---|
| WorkerProxy | Local position `(0,0.7,-0.55)`, scale `(0.4,0.7,0.4)`; approximately 1.4-unit visible height | A new model needs a deliberate scale/ground-pivot fit, not its default export size. |
| CartProxy | Position `(0,0.45,0.25)`, dimensions `1.1 x 0.6 x 1.3` | Preserve this footprint while refining the silhouette and adding a handle. |
| Wheels | Four 0.3-diameter spheres; x +/-0.57, y 0.18, z -0.25/+0.75 | Present wheels have no independent rotation or suspension. |
| Combined collision | One controller: radius 1.15, height 2.4, center `(0,1.2,0)`, skin 0.08, step 0.15 | Keep a kinematic combined footprint; no trailer physics or extra cart colliders. |
| Cargo anchor | Direct child `HeldMaterialStack` at `(0,2.2,0)` | Existing cargo floats above the group rather than occupying a modeled cart bed. Repositioning is a later presentation change requiring regression checks. |
| Yard | 18 x 22; low perimeter walls; supplies at `(-5,0,6)` and `(5,0,6)`; return at `(0,0.08,-7.5)` | Art must preserve routes, corner clearance and fixed-camera visibility. |

Source: `MovementSetup.cs:27`, `M2aSetup.cs:51`, saved scene `Yard_001.unity:3120`. These generators explain construction; the saved scene is the actual authored baseline. Do not run setup during this audit: setup and its integration test write the scene.

### Movement and camera

`Assets/Studio/UnityRuntime/Movement/MovementMotor.cs:11` already provides analog, camera-relative movement, maximum speed **4 units/s**, and `Vector3.MoveTowards` acceleration **24 units/s^2** for both starting and ordinary stopping. At full speed, ideal unobstructed ramp/stop time is about **0.167 s**, and stopping distance about **0.33 units**. These are calculations from tuning, not measured touch feel.

`CharacterController.Move` owns displacement, including downward grounding motion. Rotation currently snaps to `Quaternion.LookRotation(_velocity)`. There is no animation-speed output; `_velocity` is desired smoothed movement, not a reliable measure of travel when blocked by walls. Focus loss, suspension and fresh-press requirements cancel movement immediately. Preserve those paths.

`Assets/Studio/UnityRuntime/Camera/FollowCameraRig.cs:8` already follows in `LateUpdate` using `Vector3.SmoothDamp`, **0.18 s** smoothing, offset `(0,16,-11)` and clamped center x +/-5, z +/-4. The saved orthographic camera has size **10**, fixed rotation and near/far **0.1/80**. Existing tests protect rotation, zoom and tall-portrait corner framing. Camera smoothing is present; improving it means careful tuning, not adding a new camera package.

### Inventory and collection

| System | Current behavior that must remain authoritative |
|---|---|
| `InventoryModel.cs:7` | Capacity 12; Wood and Metal counts; validated add/remove; oversized-add guard; ReturnAll clears held material. |
| `CollectService.cs:25` | Reserve pickup -> add one item -> consume/deactivate. Rejection releases the reservation and reports full. The inventory changes immediately. |
| `PickupScanner.cs:8` | Radius 0.8, interval 0.05 s, 32-hit nonalloc query buffer, PickupQuery layer. Several overlapping pickups can be accepted in one scan. |
| `SupplyZone.cs:11` | Six items per supply, 2 s scaled-time refill, bounded reusable pickup pool. Saved compensated PickupAnchors preserve world scale and clearance. |
| `InventoryStackPresenter.cs:24` | Observes total only; creates/destroys up to 12 primitive cubes. No wood/metal distinction or persistent acquisition order. |
| `FullCartFeedback.cs:7` | Reused banner; 0.75 s cooldown, 2 s unscaled visibility; clears after unloading. |
| `ReturnPad.cs:19` | Radius 1.4; on entering, clears inventory without charge. Re-entry is required for a later return. |

Animation must observe accepted outcomes. It must never grant inventory, reserve a pickup until a hand arrives, delay a return, change refill timing or mutate counts through Animation Events. A total-count delta alone cannot identify material or every accepted pickup; any later pickup-effect adapter needs the accepted outcome/material supplied at the existing successful collection seam, without changing transaction order.

Construction, recipes, deposits and persistence are absent from M2a. A construction-animation requirement below is a future art specification only; this plan does not start M2b.

### Materials, rendering and Android

- Four authored greybox materials: ground, boundary, worker and cart. They use opaque **URP Lit**, base colors and no texture maps. Worker is teal; cart blue-gray. Runtime pickup/stack cubes currently retain their default primitive material. No custom shaders or imported textures exist.
- Unity **6000.6.7f1**; URP **17.6.0**, Input System **1.20.0**, uGUI **2.6.0**. Do not change these versions for an art trial.
- Global pipeline and both quality overrides use `RP_Mobile`. Android selects **Mobile/index 0**, including **two bone weights per vertex**; the PC tier allows four. Two-weight elbow/shoulder/hand deformation is an important new asset gate.
- Mobile uses Forward rendering, render scale 1, HDR off, MSAA 1, depth/opaque textures off, realtime/soft shadows off and camera postprocessing off. SRP Batcher is on; dynamic batching is off. Materials have GPU instancing disabled; Android player static/dynamic batching are disabled. Renderer count is not draw-call count.
- Android is IL2CPP/ARM64, portrait, minimum API 26/target API 36, OpenGLES3 selection, optimized frame pacing, ETC2 build subtarget, multithreaded rendering. The packaged engine requires **GLES 3.1**. Runtime target is 30 fps.
- Saved yard has 14 MeshRenderers. Replenished supplies add 12 and full cargo another 12, giving up to **38 source-derived 3D renderers**. Triangles, batches and device costs have not been measured.

Evidence: `ProjectSettings/ProjectVersion.txt:1`, `Packages/manifest.json:2`, `ProjectSettings/QualitySettings.asset:21`, `ProjectSettings/GraphicsSettings.asset:49`, `Assets/Settings/RP_Mobile.asset:22`, `RD_Mobile.asset:27`, `ProjectSetup.cs:31`, `GameBootstrap.cs:33`.

The final local packaging receipt, `Docs/Verification/m2a-android-apk-final.json`, records the accepted-source development APK at **49,719,100 bytes (47.42 MiB)** and retained **14 EditMode/13 PlayMode passes**, including M1 regressions. These are existing results, not tests rerun for this audit. Phone install, rendered appearance, FPS, PSS and thermal behavior remain unmeasured. Older device-checklist APK pointers are historical; use the final receipt to identify the current artifact.

## 2. Proposed asset register and licensing

All following external candidates are by **Quaternius**. Links are legitimate acquisition landing pages, not downloaded files. Prices are storefront minimums observed on 4 November 2026, before taxes/conversion, and may change.

| Priority / exact published name | Selection and source | License / commercial permission | Compatibility and acquisition notes |
|---|---|---|---|
| P1 **Universal Base Characters** | One **Regular** male or female body, one hairstyle; [original page](https://quaternius.com/packs/universalbasecharacters.html), [official download storefront](https://quaternius.itch.io/universal-base-characters) | **CC0 1.0**; publisher explicitly permits commercial use and modification | Humanoid, expressly compatible with UAL. Six bodies across Regular/Teen/Superhero proportions. Average **13k triangles**, exceeding the project's 4k aim. Require a <=4k clothed derivative with tested skinning. Standard free; Source **$19.99** supplies editable Blender sources. Exact Standard body allocation is unverified. Source URP project targets Unity 2022.3.4; inspect assets rather than replacing project settings. |
| P1 **Universal Animation Library** | Non-root-motion **Unity FBX** subset; [original page](https://quaternius.com/packs/universalanimationlibrary.html), [official download storefront](https://quaternius.itch.io/universal-animation-library) | **CC0 1.0**; commercial permission explicit for offered assets | Universal humanoid rig; complete library advertises 120+ animations. Standard free, Pro **$9.99**, Source **$14.99**. Full count is not the free count. Source is preferable if push/contact clips need editing. Public latest changelog v3.0, 16 June 2026, addresses foot-phase and Unity scale issues. Pin actual archive version after approved acquisition. |
| P2 **Downtown City MegaKit** | Only 6–10 compatible low perimeter/street/utility modules; [original page](https://quaternius.com/packs/downtowncitymegakit.html), [official download storefront](https://quaternius.itch.io/downtown-city-megakit) | **CC0 1.0**; commercial use explicit | Static urban dressing, not a replacement city scene or restoration system. Standard free; Source **$14.99** adds Blender/URP project and specialty shaders. Source project lists Unity 2022.3.62f3. Per-module triangles, material counts and texture sizes are unknown. Use a simplified shared mobile material treatment; do not assume old custom shaders work in URP 17.6. |
| P2 optional **Ultimate Nature Pack** | Two or three small shrub/tree variants if needed; [original page and Download source](https://quaternius.com/packs/ultimatenature.html) | Page links **CC0 1.0**; publisher's FAQ confirms commercial use/modification | Static FBX subset, recolored to match. Select exact variants only after approved inspection. No wind shader, full forest or extra vegetation budget. Plant costs belong inside the existing planting allocation. |
| P3 deferred **Universal Animation Library 2** | Action-reference candidate only; [original page](https://quaternius.com/packs/universalanimationlibrary2.html), [official download storefront](https://quaternius.itch.io/universal-animation-library-2) | **CC0 1.0**; commercial permission explicit | Humanoid; 130+ total advertised, including farming. Standard free/Source **$14.99**. Farming coverage does not prove a construction, carry or pickup clip. Not necessary for the first slice. |
| Reserve alternative **Ultimate Animated Character Pack** | [Original page and Download source](https://quaternius.com/packs/ultimatedanimatedcharacter.html) | **CC0 1.0**; personal/commercial use explicit | Animated stylized character alternative, but public page does not establish Humanoid mapping, worker filename or polygon count. Do not call it a certified lower-cost or UAL-compatible replacement without inspection. |

**Exact-name limit:** pack titles and the Regular body category are verified publisher names. Public textual pages do not establish the current archives' internal FBX/module/clip filenames or edition-by-edition inventories. No such filenames are invented here. A final per-file bill of materials is a mandatory post-approval acquisition gate. Merely sharing the Quaternius author does not establish identical skeletons.

The [publisher FAQ](https://quaternius.com/faq.html) permits commercial use, modification and use without attribution. [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) permits commercial copying, modification and distribution; trademark/publicity rights are separate and no endorsement is implied. Paid tiers buy access to additional files/source, rather than making free-tier files noncommercial. Included licenses/dependencies still need per-file inspection after acquisition. Keep an optional credit to Quaternius.

For each selected file, record pack/version, author, original URL, acquisition date, tier/receipt, archive SHA-256, original relative filename, included license, derivative changes, import settings, project GUID/path and measured mesh/texture/animation statistics. Keep originals separate from game-owned derivatives and wrappers. The existing `Docs/ASSET_REGISTER.md` should receive actual acquisitions only after approval.

**Cost proposal:** Base Characters Source + UAL Source totals **$34.98** before tax. Try Standard environment subsets first; Downtown Source would bring this to **$49.97** if its editable content proves necessary. UAL2 would be a separate optional **$14.99**. No purchase is authorized by this report. A $0 Standard-only evaluation is possible, but suitable Regular bodies and required contact clips are not yet verified in that tier.

Cart, teal workwear/hardhat derivatives, resource meshes, bench/awning/pavilion and their assembly presentation remain project-authored production work. They have no external download source or preexisting external license; maintain owner-controlled source/provenance. Do not substitute a static catalog bench for an assembly-ready signature kit.

## 3. Rig choice, Mecanim and animation coverage

**Humanoid retargeting is appropriate** for the recommended human worker and UAL. Both need validated Avatars; there is no guarantee of correct scale, elbows, grip or foot placement until imported. Use FBX first to avoid adding a glTF importer dependency. Mecanim is already part of Unity, not a separately purchased animation library or a CC0 asset.

Follow Unity 6000.6 [Humanoid import](https://docs.unity.com/en-us/engine/6000.6/manual/assets-and-media/asset-types/models/importing/configuringthe-avatar) and [retargeting](https://docs.unity.com/en-us/engine/6000.6/manual/animation-section/animation-mecanim/avatar-creationand-setup/retargeting): create an Avatar from each different model, check bone mappings/T-pose and validate +Z forward, ground pivot and scale. Copy an Avatar only between files with matching skeleton structure. Reducing the mesh must preserve useful deformation, not just meet a triangle number.

| Gameplay presentation | Required animation coverage | Candidate and gap |
|---|---|---|
| Stationary with cart | Relaxed push-idle, hands on handle | Custom contact pose/loop using the worker rig; UAL idle may be a starting reference. Exact idle clip unverified. |
| Walking with cart | Phase-aligned push-walk loop | UAL publicly lists **push** and locomotion; exact push speeds/contact quality remain unverified. Budget pose editing/hand IK. |
| Faster movement | Push-jog/run loop; no speed upgrade | UAL lists **jog/sprint**. Adapt arm pose for handle; avoid an implausible all-out sprint with a loaded cart. |
| Auto collection | Short reach/scoop or glance; a pooled scrap-to-cargo arc | Exact suitable UAL pickup clip is unverified. Keep reach optional and interruptible; rapid collection cannot queue full-body bends for every item. |
| Carrying | Main M2a state is cargo in the cart with push pose | No new hand-carry mechanic. A future carry-idle/walk pose is a custom/inspection gap, not a promised library feature. |
| Unloading/return | Brief release/unload gesture if useful | Inventory clears immediately as today; any effect completes cosmetically and can be canceled. Custom pose may be required. |
| Construction, future only | Hammer/work loop, enter/exit work pose and part-assembly sequences | Neither library page proves an appropriate hammering clip. UAL2 farming is only a candidate reference. Author contact-appropriate clips if absent. Bind assembly to future committed progress, never animation rewards. No M2b implementation here. |

The first cart-focused slice needs roughly **4–6 distinct pose/clip assets**; reserve **8–12** only when action variants justify them. Do not ship hundreds of unused clips. Generic action descriptions above are requirements, not verified library identifiers.

## 4. Movement, cart and camera technical plan

1. **Preserve movement authority.** Keep `WorkerCart`, controller dimensions, scanner origin/mask, inventory references, ReturnPad references and input/focus/pause behavior. Keep `Animator.applyRootMotion = false` fixed at setup and use in-place clips. No Animator displacement handler, root transform animation or Rigidbody trailer. Unity documents that changing applyRootMotion at runtime reinitializes the Animator and that OnAnimatorMove changes its behavior: [API](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/animator/applyrootmotion).

2. **Acceleration/deceleration.** Retain speed 4 and acceleration/deceleration 24 as initial baseline. Separate acceleration and deceleration tuning only in an explicitly approved later motor patch, initially with identical values. Visual polish alone should not silently increase speed, stopping distance or route timing. Focus cancellation remains immediate; ordinary release keeps its existing ease-out.

3. **Smooth facing.** Prefer a shared visual pivot at the gameplay-root origin, containing worker and cart, whose world yaw smoothly follows the motor heading. A starting turn rate of **540–720 degrees/s** is proposed tuning. Keep the single controller unchanged. Cart and worker must share the same yaw; dampening only the worker would detach hands from the handle. Use [Quaternion.RotateTowards](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/quaternion/rotatetowards), degrees/s times deltaTime. Test full reversals, no-input heading retention and visual footprint sweep at corners before considering motor-root rotation changes.

4. **Speed-driven locomotion.** Sample planar displacement after controller movement (exclude gravity and discontinuities), not input magnitude or desired `_velocity`. A blocked cart must settle to idle. Use one 1D speed tree: idle near 0, walk around 1.5–2, jog/run near 4 units/s, calibrated against actual clip strides. Apply short **0.08–0.12 s** parameter damping as a starting point, avoiding a second long lag after motor acceleration. Use hysteresis around near-zero movement; preserve idle facing. [1D blending](https://docs.unity.com/en-us/engine/6000.6/manual/animation-section/animation-mecanim/animation-animator-controller/animation-state-machines/animation-blend-trees/blend-tree-1dblending) computes thresholds from root-motion data, which may be absent in in-place clips; calibrate thresholds manually.

5. **Feet.** Align matching foot contacts at normalized phase 0/0.5 across walk/run loops and inspect loop seams, as described in [Blend Trees](https://docs.unity.com/en-us/engine/6000.6/manual/animation-section/animation-mecanim/animation-animator-controller/animation-state-machines/animation-blend-trees/class-blend-tree). Match playback rate to measured travel and the chosen stride; do not globally speed up the Animator, which would accelerate collection gestures too. Enable/validate inexpensive Humanoid foot IK only if it improves the flat yard. Retargeting/IK alone does not eliminate sliding during abrupt speed changes or turns. No runtime terrain-raycast system is needed initially.

6. **Hands/carry layers.** Use base locomotion plus at most one upper-body Override layer for push/reach poses. Put hand targets on the cart handle; use built-in Humanoid IK and smoothly fade contact weights during a reach. Unity's [layers](https://docs.unity.com/en-us/engine/6000.6/manual/animation-section/animation-mecanim/animation-animator-controller/animation-state-machines/animation-layers) and [IK example](https://docs.unity.com/en-us/engine/6000.6/manual/animation-section/animation-mecanim/avatar-creationand-setup/inverse-kinematics) supply the supported pattern. No Animation Rigging package is required for the first trial. An idle-to-walk blend must preserve handle contact.

7. **Cart synchronization.** Refine the original cart into body/handle/four visual wheels with correct axle pivots. Wheel angle is signed traveled distance / wheel radius in radians, converted to degrees; use actual displacement, not requested speed or elapsed time. Initial 0.15-unit proxy radius is only a reference. No wheel spin when blocked/paused; reverse appropriately and reset distance sampling after teleports. Optional tiny bob/sway is visual only, with no unbounded lag or changes to collision. No realistic steering/suspension simulation.

8. **Cargo synchronization.** Preserve `HeldMaterialStack` as the same direct child and empty anchor, with no extra socket children counted as cargo. A later presenter can align its world pose to a cart-bed socket while retaining its identity and at most 12 material children. Display wood/metal from actual counts, grouping if necessary because acquisition order is not stored. Pool replacement visuals rather than introducing per-pickup Instantiate/Destroy work. Inventory remains authority; cosmetic in-flight pieces are neither collectable nor inventory. Bound concurrent arcs and cancel them on unload/reload.

9. **Camera.** Begin with current 0.18 s LateUpdate follow. Evaluate **0.15–0.22 s** only after turn smoothing is visible. Keep offset, orthographic size/rotation and follow bounds fixed initially; no camera orbit, shake or zoom. Camera follows the gameplay root, not bobbing bones or a delayed cart mesh. Reset damping velocity on genuine scene/teleport changes to prevent sweeps. Test 320x568, 360x800, 1080x2400 and the existing 0.45-aspect corner route. Any larger art bounds need a framing decision, not a hidden collider/route change.

Allowed API references for later implementation: `Animator.SetFloat(int id, float value, float dampTime, float deltaTime)` ([reference](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/animator/setfloat)); `Animator.SetIKPosition(AvatarIKGoal goal, Vector3 goalPosition)` and `SetIKPositionWeight(AvatarIKGoal goal, float value)` in `OnAnimatorIK(int layerIndex)` with IK Pass enabled. Use documented APIs, hashed parameters and small adapters rather than a new animation framework.

## 5. One visual direction

**A warm, matte, low-poly urban restoration diorama.** Preserve the existing friendly worker, teal workwear, compact blue-gray cart, orange rectangular planks, blue angular metal and warm sand/concrete ground. Use slightly exaggerated boots/gloves/tool shapes, readable bevels and restrained surface detail. Shapes and signs must distinguish wood, metal and return functions without relying on color.

Use a shared palette or 1–2 small base-color atlases, soft authored shading and sparse worn edges. Start with the existing directional/ambient setup; consider baked-looking AO and at most a few cheap contact-blob quads before realtime shadows. Avoid PBR map stacks, reflective windows, full interiors, wind foliage and postprocessing in the baseline. Downtown pieces must be recolored/simplified to the same finish; the kit's default Boston/NYC appearance is not itself the game art direction.

Keep foreground boundaries low and the cart route clear. Choose up to 6–10 useful dressing modules only after inspecting the actual pack: low wall/cap, pavement/curb, utility/vent/crate/planter categories are selection criteria, not claims about exact archive filenames. Use small greenery accents. Preserve the signature bench, awning and pavilion as original, independently revealable parts; no unrelated fantasy/medieval kit mixture.

This extends `ASSET_PRODUCTION_PLAN.md:15` rather than replacing it. No concept image or style sample was generated in this task.

## 6. Mobile cost estimates and acceptance budgets

Existing project targets remain: **30 fps**, active-play **p95 frame interval <=33.3 ms**, Android app **PSS <300 MB**, **<=100 draw calls**, **<=100k visible triangles**, **<=80 active scrap entities**, **12 cargo visuals**, mostly **512–1024 px textures**, and prototype compressed **APK <100 MB** (`TESTING_GUIDE.md:130`). These are targets, not achieved benchmarks.

| Asset/workload | Proposed budget / estimate | Status and interpretation |
|---|---|---|
| Worker including workwear/hair/gear | <=4k visible triangles; one SkinnedMeshRenderer; preferably one material; roughly 30–60 useful deform bones | A target derivative, not the downloaded 13k-average body. Validate the current two-weight tier; prefer better skinning/weights before considering a measured per-character four-weight exception. |
| Cart including wheels/handle | <=2k triangles, shared material; static meshes with visual wheel pivots | Five independently rendered pieces can still mean several draws. Combine only where useful; do not assume shared material equals one draw. |
| Wood/metal | <=300 triangles each reused mesh | Present M2a can show 12 replenished pickups +12 cargo = <=7.2k triangles at that cap. An 80+12 stress budget would be <=27.6k, not today's spawn count. |
| Perimeter/dressing | Allocate <=20k visible triangles across the curated subset | Selection cap, not a published Downtown statistic. Use simple colliders only where existing collision is actually needed. |
| Small plants | <=3k visible triangles total in first dressing slice | Count future pavilion plants within its existing <=8k assembly cap, not twice. |
| First polished M2a view | Aim roughly <=40k visible triangles, leaving headroom inside 100k | Working allocation, not a captured render count. Future structures/effects consume remaining headroom. |
| Character deformation | At 4k–8k imported vertices and 2 influences, roughly 8k–16k weighted vertex contributions per deformation evaluation | Simple arithmetic workload indicator, not CPU/GPU time. Imported vertex count, skinning path and passes determine actual cost. |
| Selected mesh buffers | Budget approximately 2–6 MiB resident for this small art slice | Planning allowance for vertex/index/skin data; actual imported vertices/submeshes, CPU-readable copies and duplicates must be measured. Disable Read/Write where not needed after validation. |
| Base-color textures | A 1024-square ETC2 RGB texture is approximately 0.67 MiB with full mips; RGBA8 approximately 1.33 MiB | Calculated 4/8 bits per pixel plus ~1/3 mip overhead, assuming those actual GPU formats. Uncompressed RGBA32 is ~5.33 MiB. Verify imported/device formats; file/ZIP sizes are different. A small 2–4-atlas set suggests roughly 1.3–5.3 MiB of these texture payloads. |
| Animation content | Start with 4–6 assets; reserve 8–12 compressed clips; provisional 1–4 MiB content allowance | No library runtime sizes are published/verified. A raw check for 60 bones x30Hz x2s x7 float channels x4 bytes is ~98 KiB/clip, excluding tangents, extra tracks, Humanoid conversion and overhead. This is not a Unity-size prediction. |
| Incremental art memory | Reserve roughly 8–24 MiB as an early planning envelope | Includes buffer/texture/clip headroom, not an additive PSS measurement or guarantee. Engine allocations, render targets, driver and load peaks remain outside simple asset arithmetic. |

Use Unity [character modeling guidance](https://docs.unity.com/en-us/engine/6000.6/manual/assets-and-media/asset-types/models/creating-dccassets/modeling-optimized-characters), [Mecanim optimization](https://docs.unity.com/en-us/engine/6000.6/manual/animation-section/animation-mecanim/mecanim-peformanceand-optimization), and [animation import settings](https://docs.unity.com/en-us/engine/6000.6/manual/assets-and-media/asset-types/models/importing/class-animation-clip). Reduce unused scale/finger tracks where safe; try Optimal compression, then inspect hands/feet. Compression can damage precise grip/contact poses.

There is no defensible millisecond performance estimate or final APK delta without importing the selected subset and profiling a named device. Source-pack archive sizes do not predict shipped size. One player Animator with a locomotion layer and one interaction layer is the initial scope; crowds, all library clips, physics scrap, runtime wind and heavy shaders are excluded.

## 7. Prioritized implementation stages — all future work requires approval

Effort assumes an experienced Unity developer/3D generalist and available tools. Estimates include integration and iteration, not waiting for phones, revisions, purchasing or learning a new DCC tool. This is a separate presentation proposal; it does not reorder/start M2b or silently authorize production previously scheduled for M6.

| Stage | Work and reference patterns | Verification / exit gate | Effort |
|---|---|---|---|
| **0 — Audit/documentation discovery** | Current source/config audit; official pack/license/tier research; Unity 6000.6 Avatar, blend-tree, root-motion and IK references above | Complete as planning evidence. Asset files, actual rig fit and device costs remain unverified. | Completed |
| **1 — Approved acquisition and compatibility sample** | After approval, isolate art evaluation from accepted source; obtain only approved packs/tiers. Inventory exact filenames, rights and hashes before any project import. Follow Unity Humanoid import/Avatar setup for one model and a few in-place clips. | Valid source/target Avatars; no root drift/scale warning; correct T-pose and non-pink materials. Produce an exact per-file bill of materials. Stop and revise selection if the selected tier lacks required files. Never import an entire vendor project/settings. | **4–6 h** |
| **2 — Worker/cart style sample** | Build <=4k worker derivative with teal workwear and a <=2k cart. Copy the visual-only child separation in `MovementSetup.cs:74`; keep the accepted wrappers and original art intact. | Inspect actual fixed-camera silhouette, handle grip, elbows/knees, two-weight skinning, visual bounds and corner clearance. Owner reviews a concrete worker/cart/style sample before bulk production. No blind decimation or global quality increase. | **16–32 h** |
| **3 — Mecanim presentation** | Follow documented Avatar + 1D Blend Tree + masked layer + IK Pass patterns. Add idle/push-walk/jog and minimal interruptible interaction poses. | No drift; feet phase-aligned; hands remain at handle; no running against wall; pause/focus safe; animations cannot change inventory. Pin actual clip names/settings. | **8–14 h** |
| **4 — Movement/cart/camera polish** | Add actual-displacement presentation sampling, shared visual turn smoothing, distance-based wheels and minimal camera tuning. Preserve `MovementMotor.cs:20` cancellation and `FollowCameraRig.cs:13` LateUpdate/clamps. | Compare start/stop/reversal feel; preserve speed/stop baseline and all M1 input/collision/camera regressions. No trailer or input rewrite. Test extremes of low/high frame rate. | **4–8 h** |
| **5 — Collection visuals and curated environment** | Preserve `CollectService.cs:25` transaction order and `M2aSetup.cs:51` anchor references; use bounded cosmetic outcomes and material-specific pooled cargo. Import only selected environment modules and shared materials. | Capacity 12, rejection releases reservation, refill/pool count, return/re-entry and banner behavior unchanged. Pickups still clear supply bases; no route/visibility regressions. Preserve empty anchor semantics and all 12 cargo children being actual material visuals. | **6–10 h** |
| **6 — Android verification and stop** | Run retained relevant suites on the approved implementation branch, rebuild Development and ReleaseLike artifacts with provenance, then profile named lower-end/mid-range phones using existing test guide | Verify assets/shaders in player; 10-minute warmed route and 20-minute thermal repeat; frame intervals, draw/triangle captures, PSS checkpoints, pause/resume and full-cargo cycling. Reuse applicable tests; add only coverage needed for new synchronization. No phone means device acceptance remains pending. | **4–8 h** |
| **Deferred — construction/carry expansion** | Reference-only specification for later separately approved gameplay milestones; prepare custom contact/hammer and assembly poses only when the future committed-state contract exists | No construction/deposit/save system, reward event or new hand-carry mechanic is implemented by this roadmap. Re-estimate once actual clips/contracts are known. | **Not included** |

**First polished M2a presentation slice: approximately 42–78 working hours**, with worker retopology/workwear/skin/contact quality the largest uncertainty. This can exceed the existing M6 24–60 h allocation; it is a re-estimate for review, not approval to expand that budget. Optional bespoke carry/construction clips require a separate estimate.

Regression references: `Assets/Tests/PlayMode/MovementTests.cs:50`, `M2aCollectionTests.cs:29`, `M2aYardTests.cs:16`, `Assets/Tests/EditMode/M2aSceneIntegrationTests.cs:96`, and `Core/InventoryModelTests.cs:67`. The scene setup test writes assets; run it only in the later authorized implementation checkout. Preserve identifiers/references rather than weakening assertions to accommodate visual changes.

Approve Stage 1 only when ready to acquire/evaluate assets; that approval should identify permitted tiers/spend. Review the concrete Stage 2 style sample before scaling production. No download, import, implementation, main change, push, merge or M2b action has been performed or implied by this report.

## 8. Evidence limits

High confidence: local source/hierarchy/configuration, original pack names/links, published CC0/commercial statements, declared Humanoid pairing and the 13k character average. Conditional: exact edition contents, archive/file versions and licenses, per-mesh counts, rig contact quality, shader compatibility, clip names/compression and all real-device results. Those uncertainties are preserved explicitly because the requested no-download/no-import boundary prevents resolving them now.
