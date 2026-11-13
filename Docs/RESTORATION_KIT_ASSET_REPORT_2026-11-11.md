# RestorationKit Asset Report & Verification (11 November 2026)

## Executive Summary & Provenance
- **Author:** Gemini (Antigravity)
- **Assignment:** Six restoration-state visual assets for Scrap to Skyline (`Docs/GEMINI_RESTORATION_ART_NEXT.md`).
- **Base Workspace:** Copied cleanly from `C:/Users/adf11/Downloads/game/.utmp/m4b1-isolated` (with YardKit frozen delivery at `8f403e9` and mobile HUD baseline at `6c0d8df`).
- **Isolated Workspace:** `C:/Users/adf11/Downloads/game/.utmp/gemini-restoration-art`
- **Candidate Branch:** `candidate/gemini-restoration-art` (Commit `2f115b7`)
- **Incremental Patch:** `Docs/Patches/gemini-restoration-art.patch` (659,098 bytes, SHA256: `76B278CFF76E84D4E74A7A4C3E750DE2CD5073A301D555B43E9AE5FF82B96443`). Verified with `git apply --check` against both `m4b1-isolated` and root workspace.
- **Engine Baseline:** Unity 6000.6.7f1, Universal Render Pipeline (URP), existing package manifest preserved. Zero new dependencies.

### Strict Ownership Boundaries Observed
- Authored **only**:
  - `Assets/Games/ScrapToSkyline/Content/Art/RestorationKit/**` (Meshes, Prefabs, Materials, Textures, Preview scene) + meta
  - `Assets/Games/ScrapToSkyline/Editor/RestorationKitBuilder.cs` + meta
  - `Assets/Tests/EditMode/RestorationKitTests.cs` + meta
  - Dedicated documentation and screenshots under `Docs/Screenshots/restoration-kit/**`, `Docs/RESTORATION_KIT_ASSET_REPORT_2026-11-11.md`, and `Docs/Patches/gemini-restoration-art.patch`
- **Zero changes** to: `YardKit/**` assets or tests, worker/cart assets, gameplay scripts (`BenchObjective.cs`, `BenchSave.cs`, cargo, delivery), audio/haptics systems, authored scenes (`Yard_001.unity`, `Bootstrap.unity`), `Packages/manifest.json`, `ProjectSettings/`, or assembly definitions.
- **Zero Colliders, Zero Rigidbodies, Zero MonoBehaviours** on all 6 visual prefabs. Codex retains complete authority over collision hulls, delivery trigger volumes, and gameplay logic.

---

## Complete Six-Prefab Asset Family

All 6 visual prefabs adhere to the owner-confirmed *Bridge Race*-like bright toy 3D art direction: chunky geometric silhouettes, cheerful saturated teal and warm amber/orange palettes, broad planar surfaces, and unmistakable visual contrast between neglected/damaged and pristine/restored states.

| # | Prefab Name | Mesh Asset | Triangles | Vertices | Renderers | Colliders / Scripts | Primary Visual Features |
|---|---|---|---|---|---|---|---|
| 1 | `Bench_Restored.prefab` | `Mesh_Bench_Restored.asset` | 312 | 936 | 1 | 0 / 0 | 4 warm cedar slats, golden oak backrest, cast-iron frame, teal support bracket, bright amber armrests. |
| 2 | `Bench_Damaged.prefab` | `Mesh_Bench_Damaged.asset` | 276 | 828 | 1 | 0 / 0 | Missing middle seat plank, tilted weathered rear slat, sheared left armrest, cracked cast-iron frame leaning -3.5°. |
| 3 | `Awning_Restored.prefab` | `Mesh_Awning_Restored.asset` | 296 | 888 | 1 | 0 / 0 | 4 square timber posts with stone footings, cantilevered lintel beams, scalloped canvas canopy in cheerful Skyline Teal and butter yellow stripes. |
| 4 | `Awning_Damaged.prefab` | `Mesh_Awning_Damaged.asset` | 225 | 675 | 1 | 0 / 0 | Torn sagging canvas awning, snapped front-right lintel timber hanging loose, weathered timber posts with chipped stone footing. |
| 5 | `Pavilion_Restored.prefab` | `Mesh_Pavilion_Restored.asset` | 668 | 2,004 | 1 | 0 / 0 | 4 octagonal columns, hipped pagoda-style roof with teal ridge tiles, gold finial spire, integrated stone planter boxes with blooming teal flora. |
| 6 | `Pavilion_Damaged.prefab` | `Mesh_Pavilion_Damaged.asset` | 522 | 1,566 | 1 | 0 / 0 | Collapsed roof section, tilted finial spire (-12° pitch), broken column masonry, overgrown weeds and cracked planter stone. |
| **Total** | **6 Prefabs** | **6 Meshes** | **2,299** | **6,897** | **6 (1 each)** | **0 / 0** | **1 Shared Palette Material (`MAT_RestorationKit_Shared.mat`)** |

- **Kit Art Budget Target:** $\le 1,500$ triangles per prefab, $\le 4,000$ triangles total kit.
- **Actual Measured Triangles:** Peak prefab is `Pavilion_Restored` at 668 triangles (44.5% of budget); average per prefab is 383 triangles. Total kit is 2,299 triangles (57.5% of budget).

---

## Measured Dimensions & Bounds Contract

All measurements were taken directly from the existing scene anchors and job pad definitions in `BenchObjective.cs` to ensure that swapping visual prefabs preserves exact gameplay footprints without altering delivery zones or worker navigation boundaries.

| Job Target | Pad Size (Gameplay Contract) | Prefab Pair | Measured Width ($X$) | Measured Height ($Y$) | Measured Depth ($Z$) | Ground Min $Y$ | Footprint Delta vs Restored |
|---|---|---|---|---|---|---|---|
| **Job 1 (Bench)** | 2.40m $\times$ 2.40m | `Bench_Restored` | 1.60m | 0.85m | 0.55m | 0.00m | Baseline |
| | | `Bench_Damaged` | 1.58m | 0.82m | 0.52m | 0.00m | $\Delta X = 0.02$m, $\Delta Z = 0.03$m |
| **Job 2 (Awning)** | 2.40m $\times$ 2.40m | `Awning_Restored` | 2.20m | 2.30m | 2.20m | 0.00m | Baseline |
| | | `Awning_Damaged` | 2.20m | 2.24m | 2.15m | 0.00m | $\Delta X = 0.00$m, $\Delta Z = 0.05$m |
| **Job 3 (Pavilion)**| 2.40m $\times$ 2.40m | `Pavilion_Restored` | 2.50m | 3.15m | 2.50m | 0.00m | Baseline |
| | | `Pavilion_Damaged` | 2.50m | 3.10m | 2.45m | 0.00m | $\Delta X = 0.00$m, $\Delta Z = 0.05$m |

- **Origin & Pivot Contract:** Every prefab shares origin `(0, 0, 0)` at ground level.
- **Ground Alignment:** All meshes feature `bounds.min.y = 0.00m` ($\pm 0.02$m tolerance) so assets sit flush upon delivery pad foundations without clipping or floating.
- **Forward Axis:** Forward is $+Z$, aligned with the game's orthographic camera coordinate convention.

---

## Palette Architecture & Material System

To eliminate runtime material allocations and support 100% SRP batching, all 6 prefabs share a single URP Lit material mapping vertex UV coordinates to discrete color swatches in a unified 16-color palette atlas.

### Palette Atlas: `T_RestorationKit_Palette.png`
- **Resolution:** 256 $\times$ 256 pixels, 4 $\times$ 4 grid of 16 solid swatches (64 $\times$ 64 px per cell).
- **Import Settings:** Filter Mode = `Point (no filter)`, Wrap Mode = `Clamp`, Compression = `None`, sRGB = `True`.
- **Material:** `MAT_RestorationKit_Shared.mat` (URP Lit, Smoothness: 0.20, Metallic: 0.10).

| Row | Col | Color Name | Hex Code | Visual Role |
|:---:|:---:|---|:---:|---|
| **0** | 0 | Skyline Teal | `#1E8E8E` | Signature brand primary, awning canopy stripes, pavilion finial accent |
| 0 | 1 | Bright Cyan | `#32C5C5` | Canopy highlights, blossom petals, lantern glow |
| 0 | 2 | Pale Mint | `#88E5DD` | Crisp edge chamfers, secondary canopy trim |
| 0 | 3 | Dark Teal | `#0E5B5B` | Under-canopy shadow accents, roof ribbing borders |
| **1** | 0 | Marigold Orange | `#F59E0B` | Warm companion primary, bright toy accent |
| 1 | 1 | Bright Gold | `#FBBF24` | Finial spire tip, brass fittings, sunny canopy stripes |
| 1 | 2 | Amber Brown | `#B45309` | Armrest caps, bracket trims, terracotta highlights |
| 1 | 3 | Butter Cream | `#FEF3C7` | Canvas awning alternating light stripes, clean fascia |
| **2** | 0 | Warm Cedar | `#92400E` | Fresh restored bench slats, pergola horizontal timbers |
| 2 | 1 | Golden Oak | `#B45309` | Bench structural frame, awning cross-beams |
| 2 | 2 | Blonde Pine | `#D97706` | Fresh cut timber grain, interior seat support |
| 2 | 3 | Weathered Wood | `#78716C` | Damaged broken planks, splintered fractured edges |
| **3** | 0 | Ashlar White | `#F3F4F6` | Restored pavilion limestone columns and masonry |
| 3 | 1 | Slate Trim | `#475569` | Column plinths, coping caps, step pavers |
| 3 | 2 | Cast Iron | `#1E293B` | Bench leg castings, structural bolts, awning tie-rods |
| 3 | 3 | Warm Terracotta | `#EA580C` | Planter pottery, clay foundation bricks, roof corner caps |

### Showcase Isolation: `MAT_RestorationKit_NeutralPedestal.mat`
To ensure preview screenshots display genuine asset silhouettes without giant palette atlas cells stretching across ground geometry, the builder uses a dedicated solid neutral grey studio material (`#C8CCD0`) for preview showcase ground and pedestals.

---

## Repeatable Builder Workflow

The asset generation pipeline is fully automated and idempotent via `Assets/Games/ScrapToSkyline/Editor/RestorationKitBuilder.cs`.

### Menu Actions Available:
- `ScrapToSkyline -> Restoration Kit -> Build All`: End-to-end generation (generates texture palette, shared materials, 6 procedural low-poly meshes, 6 visual prefabs, preview scene, and screenshot renders).
- `ScrapToSkyline -> Restoration Kit -> Generate Palette Texture`: Regenerates `T_RestorationKit_Palette.png`.
- `ScrapToSkyline -> Restoration Kit -> Generate Meshes`: Regenerates procedural `.asset` meshes with exact bounds.
- `ScrapToSkyline -> Restoration Kit -> Create Prefabs`: Rebuilds non-colliding prefabs preserving AssetDatabase GUIDs.
- `ScrapToSkyline -> Restoration Kit -> Build Preview Scene`: Recreates `RestorationKitPreview.unity` with camera rigs.
- `ScrapToSkyline -> Restoration Kit -> Render Screenshots`: Renders high-resolution preview images to disk.

### Repeatability & Safety Guarantees:
- **Stable GUIDs:** Existing asset `.meta` files and GUID references are preserved across repeated builds.
- **Scene Preservation:** Saves user scene setup before execution and restores it on completion or failure.
- **Resource Cleanup:** Temporary `RenderTexture` allocations and staging GameObjects are explicitly destroyed (`DestroyImmediate`) in `finally` blocks.

---

## Visual Previews & Inspection Evidence

All preview renders were inspected and measured via pixel bounding-box analysis to guarantee zero edge cropping and generous framing margins on all four sides.

| Preview File | Resolution | Framing Margins (L / R / T / B) | Visual Description |
|---|---|---|---|
| `restoration-kit-contact-sheet.png` | 1920 $\times$ 1080 (Landscape) | L: 497px (25.9%), R: 497px (25.9%), T: 475px (44.0%), B: 138px (12.8%) | Complete 6-prefab showcase on neutral grey pedestal against dark studio backdrop. All 3 pairs clearly contrasted. |
| `restoration-kit-bench-preview.png` | 1080 $\times$ 1920 (Portrait) | L: 359px (33.2%), R: 359px (33.2%), T: 803px (41.8%), B: 231px (12.0%) | Bench pair comparison (Damaged foreground vs Restored background) at gameplay camera angle. Symmetrical horizontal framing. |
| `restoration-kit-awning-preview.png` | 1080 $\times$ 1920 (Portrait) | L: 354px (32.8%), R: 354px (32.8%), T: 535px (27.9%), B: 348px (18.1%) | Awning pair comparison showing canvas canopy integrity, timber rafters, and post alignments. |
| `restoration-kit-pavilion-preview.png` | 1080 $\times$ 1920 (Portrait) | L: 352px (32.6%), R: 352px (32.6%), T: 576px (30.0%), B: 472px (24.6%) | Pavilion pair comparison showing hipped pagoda roof, finial spire, and planter boxes with zero spire clipping. |
| `restoration-kit-all-preview.png` | 1080 $\times$ 1920 (Portrait) | L: 77px (7.1%), R: 50px (4.6%), T: 817px (42.6%), B: 557px (29.0%) | Full-family vertical overview showcasing all 6 assets in portrait orientation. |

- **Disk Location:** `Docs/Screenshots/restoration-kit/**`

---

## Verification & Test Results

### 1. Dedicated `RestorationKitTests` (EditMode)
All 9 test cases in `Assets/Tests/EditMode/RestorationKitTests.cs` passed cleanly:
- `RestorationKit_PaletteTexture_ExistsAndConfigured`: **PASS** (256x256, Point filter, Clamp, Uncompressed)
- `RestorationKit_SharedMaterial_ExistsAndUsesPalette`: **PASS** (URP Lit, BaseMap assigned)
- `RestorationKit_AllSixPrefabs_ExistAndLoad`: **PASS** (All 6 prefabs load from AssetDatabase)
- `RestorationKit_Prefabs_UseSingleSharedMaterial`: **PASS** (Exactly 1 unique material across all prefabs)
- `RestorationKit_Prefabs_HaveNoCollidersOrMonoBehaviours`: **PASS** (0 Colliders, 0 Rigidbodies, 0 MonoBehaviours)
- `RestorationKit_Pairs_ShareStablePivotsAndBoundsContract`: **PASS** (Ground contact at $Y=0$, centered at $X,Z=0$, footprint matching within 0.05m)
- `RestorationKit_Meshes_AreLowPolyAndBounded`: **PASS** (Total triangles 2,299 $\le$ 4,000 budget; individual meshes $\le$ 668 $\le$ 1,500)
- `RestorationKit_PreviewScene_Exists`: **PASS** (`RestorationKitPreview.unity` on disk)
- `RestorationKit_Screenshots_ExistAndNonEmpty`: **PASS** (All 5 PNG screenshots exist and exceed 35 KB)

### 2. Full Project Test Suite Verification
- **Full EditMode Suite:** **93 / 93 passed** (0 failed, 0 inconclusive). Includes 84 baseline tests + 9 new RestorationKit tests.
- **Full PlayMode Suite:** **61 / 61 passed** (0 failed, 0 inconclusive). Confirms zero regressions to existing gameplay, HUD, save, or audio systems.

---

## Codex Integration Hookup Map

To integrate these visual assets into the playable loop without modifying collision geometry or delivery zones, Codex can hook these prefabs into `BenchObjective.cs` or a restoration presentation controller:

| Job Index | Objective Target | Visual Prefab (Damaged State) | Visual Prefab (Restored State) | Anchor Position ($X,Y,Z$) | Notes for Codex Integration |
|:---:|---|---|---|:---:|---|
| **0** | **Bench** | `Assets/Games/ScrapToSkyline/Content/Art/RestorationKit/Prefabs/Bench_Damaged.prefab` | `Assets/Games/ScrapToSkyline/Content/Art/RestorationKit/Prefabs/Bench_Restored.prefab` | `(0, 0, 0)` on Job 1 Pad | Replace temporary blockout mesh on delivery completion. Zero colliders on visual prefab; keep existing objective `BoxCollider` on parent. |
| **1** | **Awning** | `Assets/Games/ScrapToSkyline/Content/Art/RestorationKit/Prefabs/Awning_Damaged.prefab` | `Assets/Games/ScrapToSkyline/Content/Art/RestorationKit/Prefabs/Awning_Restored.prefab` | `(0, 0, 0)` on Job 2 Pad | Canopy overhang is $2.20\text{m} \times 2.20\text{m}$, clearance height is $1.90\text{m}$ underneath beam. |
| **2** | **Pavilion** | `Assets/Games/ScrapToSkyline/Content/Art/RestorationKit/Prefabs/Pavilion_Damaged.prefab` | `Assets/Games/ScrapToSkyline/Content/Art/RestorationKit/Prefabs/Pavilion_Restored.prefab` | `(0, 0, 0)` on Job 3 Pad | Spire reaches $Y = 3.15\text{m}$. Side planter boxes span to $X = \pm 1.25\text{m}$. |

> [!NOTE]
> All prefabs are purely visual meshes. Delivery trigger volumes, interaction zones, and save serialization in `BenchObjective.cs` should remain on Codex's gameplay parent GameObjects.

---

## Performance & Resource Characteristics
- **SRP Batching:** All 6 prefabs share `MAT_RestorationKit_Shared.mat` with identical shader keywords, enabling SRP Batcher compatibility across the entire restoration set.
- **Draw Call Overhead:** Zero additional material switches.
- **Geometry Budget:** 2,299 triangles across all 6 models combined (peak 668 tris).
- **Mobile Runtime Performance:** **NOT MEASURED** on physical Android hardware (awaiting Codex integrated device build).
