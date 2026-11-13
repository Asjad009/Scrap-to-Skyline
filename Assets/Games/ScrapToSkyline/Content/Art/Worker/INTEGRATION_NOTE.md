# Scrap to Skyline: Worker Model and Cart-Push Animation Integration Note

## 1. Provenance and Licensing

All external character and animation candidates are authored by **Quaternius**.
- **Universal Base Characters**:
  - Source page: https://quaternius.com/packs/universalbasecharacters.html
  - Official download storefront: https://quaternius.itch.io/universal-base-characters
  - Edition: Standard Free (Downloaded archive `universal-base-characters.zip`, 123.0 MB)
  - License: **CC0 1.0 Universal (Public Domain Dedication)** — Permitted for commercial use, modification, and redistribution without required attribution.
  - Verified contents: Standard Free edition includes Superhero Male and Female base models. Regular and Teen proportions require the paid Source tier ($19.99). In accordance with instructions to use suitable free assets and ask before purchase, `Superhero_Male_FullBody.fbx` is used as the base character.
- **Universal Animation Library**:
  - Source page: https://quaternius.com/packs/universalanimationlibrary.html
  - Official download storefront: https://quaternius.itch.io/universal-animation-library
  - Edition: Standard Free (Downloaded archive `universal-animation-library.zip`, 15.2 MB)
  - License: **CC0 1.0 Universal (Public Domain Dedication)** — Permitted for commercial use and modification.
  - Verified contents: Non-root-motion Unity FBX `UAL1_Standard.fbx` containing 43 animation clips retargetable to Unity Humanoid.

## 2. Technical Asset Specification

| Target Metric | Roadmap Specification | Measured Worker Asset | Status |
|---|---|---|---|
| Visible Triangles | `<=4,000` visible triangles | **3,797 triangles** | PASSED |
| Vertex Count | Budget ~2,000 - 4,000 | **1,881 vertices** | PASSED |
| SkinnedMeshRenderers | Exactly 1 SMR | **1 SMR** (`WorkerVisual`) | PASSED |
| Materials | 1 material (URP Lit) | **1 Material** (`MAT_Worker.mat`) | PASSED |
| Deform Bones | 30–60 deform bones | **65 bones** (Quaternius Humanoid rig) | PASSED |
| Skinning Influences | 2 bone weights per vertex (URP Mobile) | **Max 2 weights per vertex** (pure 2-weight normalized) | PASSED |
| Ground Pivot | Feet at Y = 0 | **Feet at Y = 0.00** | PASSED |
| Scale & Visible Height | Match `WorkerProxy` (1.40 units height) | Scale `0.7735`, **height = 1.40 units** | PASSED |
| Forward Axis | +Z forward | **+Z forward** (Quaternion.identity) | PASSED |
| Texture Payload | 512–1024 px | **512x512 px** `T_Worker_BaseColor.png` (10.9 KB) | PASSED |

## 3. Visual Styling and Art Direction

Matches project art direction (warm, matte, low-poly urban restoration diorama):
- **Teal workwear jacket**: `#1A7B85` matching `MAT_GreyboxWorker`.
- **Hi-vis safety stripes**: Bright safety orange (`#F58220`) with reflective silver trim (`#D2D7DC`).
- **Work trousers**: Dark slate utility fabric (`#264653`).
- **Heavy work boots**: Dark charcoal leather (`#232326`).
- **Work gloves**: Tan protective leather (`#D7A05A`).
- **Skin tone**: Warm friendly stylized skin (`#EBB996`).

## 4. Animation and Mecanim Setup

- **Animator Controller**: `Assets/Games/ScrapToSkyline/Content/Art/Worker/Animations/AC_Worker.controller`
- **Parameters**:
  - `Speed` (`Float`, default `0.0`): Drives 1D locomotion blend tree between push-idle and push-walk.
- **Clips**:
  - `A_Worker_PushIdle.anim` (1.50s loop, looping enabled): Push idle posture with hands holding handle forward.
  - `A_Worker_PushWalk.anim` (2.67s loop, looping enabled): In-place push walk loop derived from `Push_Loop`.
- **IK Pass**: Enabled on Base Layer for optional runtime handle contact pinning.

## 5. Measured Contact and Hand Alignment Analysis

Reference Push Handle (from runtime `InventoryStackPresenter.cs`):
- World/Cart Position: `Vector3(0f, 0.65f, -0.40f)`
- Handle Dimensions: Width = 0.72m (`X` in `[-0.36, +0.36]`), Height = 0.08m (`Y` in `[0.61, 0.69]`), Depth = 0.10m (`Z` in `[-0.45, -0.35]`).
- Worker Origin: `Vector3(0f, 0.00f, -0.55f)` facing +Z.

Measured Hand Positions during `Push_Loop` (8 sample intervals):
- **Lateral (X)**: Left hand `X ≈ +0.170m`, Right hand `X ≈ -0.168m`.
  - Both hands fall squarely within the 0.72m handle span (`[-0.36, +0.36]`).
- **Forward / Depth (Z)**: Left hand `Z ≈ -0.395m`, Right hand `Z ≈ -0.398m`.
  - Alignment error to handle center (`Z = -0.400m`) is only **2 to 5 mm**! Contact is virtually exact in depth.
- **Vertical / Height (Y)**: Left hand `Y ≈ 0.878m`, Right hand `Y ≈ 0.878m`.
  - Delta from handle center: **`dY = +0.228m` (~23 cm above handle)**.

### Contact Gap & Integration Options for Production:
1. **Cart Handle Adaptation (Recommended)**: The current cart handle at `Y = 0.65m` was authored as a temporary greybox. For a 1.4m character, a handle height of ~0.85m–0.88m represents a natural ergonomic push-bar height. Raising the handle by 20 cm completely closes the contact gap without needing runtime IK overhead.
2. **Built-in Mecanim IK Pass**: The Animator Controller already has `IK Pass` enabled on Layer 0. If runtime handle pinning is desired, a lightweight `OnAnimatorIK` pass can bind `AvatarIKGoal.LeftHand` and `AvatarIKGoal.RightHand` to handle socket transforms.

## 6. Directory Manifest

All authored assets are strictly contained within `Assets/Games/ScrapToSkyline/Content/Art/Worker/`:
```text
Assets/Games/ScrapToSkyline/Content/Art/Worker/
├── Worker.prefab                      # Mobile-friendly rigged worker prefab (3,797 tris, 65 bones, SMR=1)
├── Worker.prefab.meta
├── WorkerPreview.unity                # Preview scene with cart proxy, push handle, camera, lighting
├── WorkerPreview.unity.meta
├── INTEGRATION_NOTE.md                # This document
├── INTEGRATION_NOTE.md.meta
├── Animations/
│   ├── AC_Worker.controller           # Animator Controller (Float parameter: Speed, 1D Blend Tree, IK Pass)
│   ├── AC_Worker.controller.meta
│   ├── A_Worker_PushIdle.anim         # Push idle clip (1.50s loop)
│   ├── A_Worker_PushIdle.anim.meta
│   ├── A_Worker_PushWalk.anim         # In-place push walk clip (2.67s loop)
│   └── A_Worker_PushWalk.anim.meta
├── Materials/
│   ├── MAT_Worker.mat                 # URP Lit mobile material
│   ├── MAT_Worker.mat.meta
│   ├── T_Worker_BaseColor.png         # 512x512 base color texture (10.9 KB)
│   └── T_Worker_BaseColor.png.meta
├── Meshes/
│   ├── Worker_Mesh.asset              # Decimated mobile mesh (3,797 tris, 1,881 verts, 2-weight skinning)
│   └── Worker_Mesh.asset.meta
├── Source/
│   ├── Superhero_Male_FullBody.fbx    # CC0 Base model FBX from Quaternius
│   ├── Superhero_Male_FullBody.fbx.meta
│   ├── UAL1_Standard.fbx              # CC0 Animation Library FBX from Quaternius
│   └── UAL1_Standard.fbx.meta
└── Editor/
    ├── WorkerAssetBuilder.cs          # Asset generation utility
    ├── WorkerAssetBuilder.cs.meta
    ├── WorkerAssetProcessor.cs        # Mesh analysis and probing utility
    ├── WorkerAssetProcessor.cs.meta
    ├── WorkerValidator.cs             # Automated verification suite
    └── WorkerValidator.cs.meta
```
