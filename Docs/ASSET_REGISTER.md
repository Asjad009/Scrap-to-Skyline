# Assets actually used by the M1a smoke project

3 November 2026. Production inventory and budgets remain in ASSET_PRODUCTION_PLAN.md. These entries record actual prototype content; no final model, texture, font, sound or licensed art pack has been produced/imported.

| Plan ID / name | Purpose and path | Source / format / license record | Budget / textures / import | Dependencies / status |
|---|---|---|---|---|
| MOD-09 / GreyboxYardGround | Visible smoke-build ground; object in `Assets/Games/ScrapToSkyline/Content/Scenes/Yard_001.unity` | Unity built-in Cube mesh instantiated by project setup; native scene reference. Engine-provided primitive, not an independently authored/exported Blender mesh. | Scale 18 × 0.5 × 22, top at y=0; triangles not measured; no textures or model importer. Simple BoxCollider, WorldObstacle layer. | MAT_GreyboxGround; **prototype**, not final yard art. |
| SURF-01 / MAT_GreyboxGround | Readable warm ground; `Assets/Games/ScrapToSkyline/Content/Art/Materials/MAT_GreyboxGround.mat` | Project-authored native Unity material via ProjectSetup.cs; no third-party art source. Project code/art licensing is owner-controlled; no public license assigned. | One shared URP Lit material, base colour only; no texture files or texture import settings. | URP 17.6.0 Lit shader; **prototype**, not approved final material. |
| SURF-05 / mobile renderer and lighting configuration | `Assets/Settings/RP_Mobile.asset`, `RD_Mobile.asset`, `UniversalRenderPipelineGlobalSettings.asset`, `DefaultVolumeProfile.asset`; camera/sun in Yard_001 | Settings seeded from this installed Editor's shipped `com.unity.template.urp-blank-17.2.6.tgz`, retaining source GUIDs. Native Unity assets under the installed Unity license; no separate external art acquisition or license clearance claimed. | HDR off, render scale 1, MSAA 1, shadows off, camera post-processing off. No custom texture import. Rendering workload not profiled. | URP 17.6.0/core dependencies; **prototype configuration**. Other shipped PC/sample settings are retained template defaults and are not assigned to active quality levels or scenes. |

No paid source, downloaded art, AI-generated bitmap or Blender production asset is represented as complete. Add future assets to this one register when they actually exist, recording exact provenance/rights and measured import/device results at their production gate.

## 4 November — Editor M1b prototypes

- Worker/cart/wheels: Unity capsule, cube and sphere primitives under `M1bBlockout/WorkerCart` in Yard_001; original project arrangement with one conservative CharacterController enclosing the combined footprint. No independently simulated trailer, imported mesh, rig or final animation. Native primitive meshes, no custom texture/model importer; polygon/device cost not measured.
- Perimeter: four native cube walls in the same authored 18×22 yard, WorldObstacle layer and simple BoxColliders. These are footprint-test proxies, not final environment art or job/supply routes.
- Materials: project-authored `MAT_GreyboxWorker`, `MAT_GreyboxCart`, `MAT_GreyboxBoundary` under game Content/Art/Materials; URP Lit/base colour, no textures or external acquisition.
- Controls: native uGUI Images/Buttons plus Unity's bundled LegacyRuntime font for temporary Pause/Resume labels; no font download or final font choice. This minimal M1b overlay is a prototype; the approved themed uGUI/TMP production UI remains later scope. Joystick images are non-raycasting and the pause overlay owns UI input.

All new content is **prototype**. Physical footprint traversal, touch readability, safe areas and device render/memory costs remain unverified.

## 16 November 2026 — Visual overhaul: third-party CC0 packs

Raw downloads stay in `ArtImports/` (git-ignored). Only the files the WorldKit builder actually uses are copied to `Assets/ThirdParty/<Pack>/` (each folder keeps the pack's own `License.txt`). Pack models are never referenced at runtime: `WorldKitBuilder` bakes them into single-material meshes whose UVs point into one shared 1024x1024 atlas (`Content/Art/WorldKit/Textures/T_World_Atlas.png`, built from the pack colormaps by `Tools/art/build_world_textures.py`).

| Pack | Author / source | License | Used for |
|---|---|---|---|
| Fantasy Town Kit 2.0 | Kenney — https://kenney.nl/assets/fantasy-town-kit | CC0 1.0 | Stalls, lantern, pillars, roofs, hedges, trees, banners, planks, wall; `cart`/`wheel` kept for the cart pass |
| Survival Kit 2.0 | Kenney — https://kenney.nl/assets/survival-kit | CC0 1.0 | Resource planks, crates, workbench/anvil, frame structure, tools, rocks, grass tufts, autumn trees, barrels |
| City Kit (Roads) | Kenney — https://kenney.nl/assets/city-kit-roads | CC0 1.0 | Construction barrier, cones and warning light on locked gates |
| City Kit (Industrial) 2.0 | Kenney — https://kenney.nl/assets/city-kit-industrial | CC0 1.0 | Shipping containers, tank and water tower in the west scrap yard |
| City Kit (Suburban) 2.0 | Kenney — https://kenney.nl/assets/city-kit-suburban | CC0 1.0 | Planter |
| City Builder Bits 1.0 (free) | Kay Lousberg (KayKit) — https://kaylousberg.com | CC0 1.0 | Background buildings, cars, street lights, benches, bushes |
| Fantasy Props MegaKit (Standard, free) | Quaternius — https://quaternius.com | CC0 1.0 | Coin pile (idle income piles) |
| Particle Pack | Kenney — https://kenney.nl/assets/particle-pack | CC0 1.0 | `smoke_07` (cart dust), `star_06` (sparkles, coin twinkle), `circle_01` (completion ring) |

Project-generated (no third-party source): `T_Grass`, `T_Path`, `T_Decal_Dirt`, `T_Decal_Cracks`, flat atlas swatches, pad meshes, all swatch-box parts made by `WorldKitBuilder`, the redrawn UI kit sprites, confetti/shine textures (`Tools/art/build_ui_textures.py`), `T_Worker_Helper`, and the 3D-rendered UI icons (`FxUiBuilder`, rendered from the game's own meshes).
