# YardKit Asset Report & Verification (11 November 2026)

## Overview & Scope
- **Author:** Gemini (Antigravity)
- **Assignment:** Stylized visible low-poly yard environment kit (`Docs/GEMINI_YARD_ART_NEXT.md`, `Docs/SHARED_VISUAL_DIRECTION.md`).
- **Visual Style:** *Bridge Race*-like bright, toy-like 3D presentation; chunky silhouettes, bright colour blocking, clean readable forms from the portrait orthographic camera (`orthographicSize: 7.5`, pitch ~46°).
- **Ownership Boundaries Respected:**
  - Authored **only** `Assets/Games/ScrapToSkyline/Content/Art/YardKit/**`, `Assets/Games/ScrapToSkyline/Editor/YardKitBuilder.cs`, and `Assets/Tests/EditMode/YardKitTests.cs`.
  - Zero modifications to `Yard_001.unity`, `Bootstrap.unity`, `ProjectSettings`, `Packages`, `BenchSave.cs`, `BenchObjective.cs`, collection/cargo/UI/audio/haptics files, or signature bench/awning/pavilion geometry.
  - Zero collider or player footprint alterations.

---

## Asset Inventory & Metrics

All 10 prefabs use **1 single shared material** (`MAT_YardKit_Shared.mat`) referencing a unified 256x256 16-color palette atlas (`T_YardKit_Palette.png`).
- Unique Materials across kit: **1** (Zero runtime material-per-object allocations, 100% SRP batching friendly)
- Realtime shadows / custom shaders: **None** (URP Lit standard shader with solid vertex-mapped UV swatches)
- Total Kit Triangles: **1,788** (budget < 2,500; individual pieces all < 400 tris)

| # | Prefab Name | Mesh Asset | Triangles | Vertices | Collider | Visual Role & Swatches |
|---|---|---|---|---|---|---|
| 1 | `Prefab_YardKit_TimberBin` | `Mesh_YardKit_TimberBin.asset` | 336 | 1,008 | `BoxCollider` | Workshop timber bin, stacked cylindrical cut logs with ring ends, steel corner brackets, Skyline Teal inspection tag. |
| 2 | `Prefab_YardKit_MetalBin` | `Mesh_YardKit_MetalBin.asset` | 152 | 456 | `BoxCollider` | Welded steel scrap hopper with forklift skid channels, sloped walls, angled scrap I-beams/plates, Skyline Teal top rim. |
| 3 | `Prefab_YardKit_FenceModule` | `Mesh_YardKit_FenceModule.asset` | 174 | 522 | `BoxCollider` | 2.4m perimeter fence, stone footing pads, dark timber posts with teal pyramid tips, alternating wood pickets. |
| 4 | `Prefab_YardKit_GateDressing` | `Mesh_YardKit_GateDressing.asset` | 174 | 522 | `BoxCollider` | 2.8m entrance portal with dual ashlar stone pillars, timber lintel beam, hanging steel bracket, glowing teal lantern. |
| 5 | `Prefab_YardKit_Planter` | `Mesh_YardKit_Planter.asset` | 188 | 564 | `BoxCollider` | Low-poly raised stone planter box, coping rim, dark soil bed, 3 succulent clumps with bright teal flower buds. |
| 6 | `Prefab_YardKit_Shrub` | `Mesh_YardKit_Shrub.asset` | 148 | 444 | `BoxCollider` | Faceted geometric garden bush, cobblestone border ring, multi-tier foliage clusters, teal berry accents. |
| 7 | `Prefab_YardKit_SmallTree` | `Mesh_YardKit_SmallTree.asset` | 154 | 462 | `BoxCollider` | 3.2m stylized sapling, slate mulch collar, tapered trunk with root buttresses, 3 chunky tiered foliage canopies. |
| 8 | `Prefab_YardKit_ToolRack` | `Mesh_YardKit_ToolRack.asset` | 264 | 792 | `BoxCollider` | Workshop A-frame stand with shelf planks, storage crate, hanging claw hammer, open wrench, shovel, teal-handled saw. |
| 9 | `Prefab_YardKit_PavingSlab` | `Mesh_YardKit_PavingSlab.asset` | 72 | 216 | `BoxCollider` | 1.6m modular walkway flagstone slab, 4 interlocking pavers in varied limestone/slate tones, dark mortar grooves. |
| 10 | `Prefab_YardKit_WallModule` | `Mesh_YardKit_WallModule.asset` | 126 | 378 | `BoxCollider` | Boundary wall with ashlar stone foundation, 3-tier horizontal timber siding, pilaster column with teal crest stone. |
| **Total** | **10 Prefabs** | **10 Meshes** | **1,788** | **5,364** | **10 Colliders** | **1 Shared Material** |

---

## Palette Atlas (`T_YardKit_Palette.png`)
Grid: 4x4 (16 solid swatches, 64x64 px each, Point filtered, uncompressed):
- **Row 0 (Timber):** Warm Base (`#8E562A`), Light Blonde (`#B87333`), Dark Walnut (`#5A3314`), Cut End Ring (`#D4A373`).
- **Row 1 (Stone & Mortar):** Ashlar Grey (`#968C83`), Pale Limestone (`#BCB2A8`), Dark Mortar/Soil (`#635B54`), Slate (`#7D756C`).
- **Row 2 (Metal & Industrial):** Steel (`#788796`), Highlight Metal (`#A0B0C0`), Dark Cast Iron (`#46525E`), Industrial Rust (`#8C5542`).
- **Row 3 (Accents & Foliage):** Brand Skyline Teal (`#1E8E8E`), Bright Lantern Teal (`#38B2B2`), Hedge Green (`#52854A`), Fresh Lime (`#74A360`).

---

## Preview Scene & Visual Assets
- **Preview Scene:** `Assets/Games/ScrapToSkyline/Content/Art/YardKit/YardKitPreview.unity`
- **Portrait Camera Screenshot:** `Docs/Screenshots/yard-kit-preview.png` (1080x1920 PNG, RGB, rendered with directional and fill lights matching the game's orthographic perspective).
- **Editor Builder Script:** `Assets/Games/ScrapToSkyline/Editor/YardKitBuilder.cs` (available via Unity menu `ScrapToSkyline -> Yard Kit -> Build All`).

---

## Verification & Test Results
- **YardKit EditMode Suite:** 8 / 8 passed (0 failed).
  - `YardKit_PaletteTexture_ExistsAndConfigured`: PASS
  - `YardKit_SharedMaterial_ExistsAndUsesPalette`: PASS
  - `YardKit_AllTenPrefabs_ExistAndLoad`: PASS
  - `YardKit_AllPrefabs_UseSingleSharedMaterial`: PASS (exactly 1 unique material)
  - `YardKit_AllPrefabs_HaveCollidersAndMeshFilters`: PASS
  - `YardKit_AllMeshes_AreLowPolyAndBounded`: PASS (1,788 tris total < 2,500 limit)
  - `YardKit_PreviewScene_Exists`: PASS
  - `YardKit_PreviewScreenshot_Exists`: PASS (1080x1920 PNG, 49 KB)
- **Full Project EditMode Suite:** 92 / 92 passed (0 failed).
- **Full Project PlayMode Suite:** 59 / 59 passed (0 failed). Zero regressions across all prior milestones.

---

## Patch & Integration for Codex
- **Isolated Workspace:** `C:\Users\adf11\Downloads\game\.utmp\gemini-yard-art`
- **Git Branch:** `candidate/gemini-yard-art` at commit `8f403e9`
- **Patch Location:** `C:\Users\adf11\Downloads\game\Docs\Patches\gemini-yard-art.patch`
- **Check Status:** `git -C "C:\Users\adf11\Downloads\game\.utmp\m4b1-isolated" apply --check "C:\Users\adf11\Downloads\game\Docs\Patches\gemini-yard-art.patch"` exits 0 cleanly.
- **Hookup Note for Codex:**
  - All 10 prefabs are standalone editable assets with their own `BoxCollider`, `MeshFilter`, and `MeshRenderer`.
  - When decorating `Yard_001.unity`, place prefabs along perimeter boundaries, supply zones, or walkway routes. Because all prefabs share `MAT_YardKit_Shared.mat`, adding any combination of these 10 assets will not introduce new material draw call passes.
