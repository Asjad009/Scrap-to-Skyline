# Worker model and pushing polish — 12 November 2026



Latest playable source: `.utmp/m4b1-isolated`. This bounded pass improves the existing worker's teal workwear and animated posture while retaining the cart, yard and gameplay systems.



## Visible result



- Clean, continuous teal jacket coverage and orange/silver safety band replace the ragged skin-colored shoulder/waist texture breakup. Subtle jacket/sleeve volume and broader boots strengthen the toy-like silhouette. Head geometry and character identity remain intact.

- A balanced breathing idle replaces the frozen staggered push-stride pose. Elbow hints bring the bend below the shoulders while retaining the existing hand goals, weights and root-motion policy.

- Existing library forward walk/jog leg motion blends by actual travel speed beneath the pushing upper body. Cadence uses measured reference stance speeds, without the former minimum stepping rate. Stops, cancellation and a genuine collision block settle to idle. A copied-curve duration defect found during review was corrected so the gait has no frozen tail.



## Editable source and measurements



Blender **5.2.3 LTS** was run from a local extraction of the owner's already-downloaded MSI; no download, system installation, Unity upgrade or package change. Windows' former Blender association pointed to a missing executable. The delivered `.blend` was reopened and its rig deformation tested: posing an elbow moved 155 vertices. It contains the working mesh, 65-bone rig, normalized vertex groups, packed texture and hidden baseline comparison.



| Measurement | Final result |

|---|---:|

| Worker triangles | 3,797 |

| Editable / runtime vertices | 1,881 / 1,997 (UV seams) |

| Changed original vertices | 804 |

| Maximum source-space geometry displacement | 0.011918 m |

| Skinned renderers / materials | 1 / 1 |

| Bone influences | At most 2, normalized |

| Rest height | 1.407332 m |

| Rest sole / head top | -0.007355 / 1.399976 m |

| Texture | 512×512, sRGB, mipmapped |

| Avatar / root motion | Original valid Humanoid / disabled |

| Maximum recorded hand-bone/socket error | 7.46 mm |



The exported FBX imports as one complete skinned renderer with the same triangle count and bone-name set. Runtime integration deliberately updates the existing mesh asset from the Blender mesh payload, preserving its GUID, bone ordering, bindposes, prefab and original Avatar. The original `Superhero_Male_FullBody.fbx`, `UAL1_Standard.fbx`, their meta files, original texture and provenance note remain byte-identical. Source provenance remains the project's Quaternius CC0 derivatives.



[Editable Blender source](../ArtSource/WorkerPolish_20261112/WorkerPolished.blend) · [Source README](../ArtSource/WorkerPolish_20261112/README.md) · [Editable source ZIP](Patches/worker-polish-editable-source.zip). The same package is inside the playable source's `ArtSource/WorkerPolish_20261112` folder and included in the binary patch. The compatible FBX is in the playable source's `Assets/Games/ScrapToSkyline/Content/Art/Worker/Source/WorkerPolished.fbx`.



## Rendered and motion proof



[Before/after states](Screenshots/worker-polish/worker-before-after.png) · [Gameplay-scale after](Screenshots/worker-polish/after-final-gameplay.png) · [Full-speed temporal review](Screenshots/worker-polish/full-motion-sequence.png) · [Slow temporal review](Screenshots/worker-polish/slow-motion-sequence.png).



[Before/after recording](Recordings/worker-polish/worker-before-after.mp4) and [gameplay plus close-up recording](Recordings/worker-polish/worker-in-engine.mp4) each contain **336 frames at 24 fps / 14 seconds**, rendered from real PlayerLoop animation and actual pointer-driven movement. States: idle, slow push, full speed, turns, stop and blocked input. The review repositions between segments and uses a temporary obstacle on the existing WorldObstacle layer. It does not pose bones for the recording. Screenshots are direct rendered captures. Camera targets, overlays, input settings and capture timing are restored; the saved yard/camera is byte-identical.



The recordings were inspected as rendered temporal frame sequences, including shoulders, elbows, wrists, torso and feet. Continuous desktop playback opening was blocked by automatic review's exhausted usage allowance; no continuous playback or physical-device viewing is claimed. Bone metrics supplement this visual review. Small residual sliding/retargeting remains possible; there is no new foot-lock system. Standing-idle contact has up to 7.46 mm solver error, inside the retained 15 mm acceptance tolerance; exact zero error is not claimed.



## Fresh verification



- Affected assets: **3/3** pass. Existing worker gameplay integration: **4/4** pass. New blocked/cadence check: **1/1** pass after correcting its temporary fixture's collision layer. An earlier failing fixture and license/launch attempts remain in Logs.

- Complete suites, run sequentially: **115/115 EditMode pass**, then **66 PlayMode pass / 0 fail / 1 explicit manual-capture skip**. That capture fixture passed separately on the final source. Every original regression remains included.

- All **435** Unity source/package/settings hashes match both final-suite inputs. Five unchanged editable-source files bring the verified packaged source manifest to **440** files. Of the prior 419 files, **412 are byte-identical**; seven intentional worker presentation paths change, 21 files are added, none removed. Movement speed/collision code, cancellation rules, collection, capacity, recipes, saves, HUD, audio and restoration progression retain their existing behavior. ResourceKit implementation and delivery remained separate; no kit edits were made and its completion was not awaited.

- Static checker: only the same four existing DefaultVolumeProfile missing-script records, zero new errors/warnings. The unrelated legacy profile remains preserved.

- Historical screenshots/fixtures regenerated by regression tests were archived and restored byte-for-byte. Earlier APKs and shared history remain preserved.



## Android and patch delivery



New APK: `Builds/Worker_Polish_20261112/ScrapToSkyline.apk`, **26,588,734 bytes**, SHA-256 `5ac66edb6d72d6d272d89d9596b121166ad965b7227c9ca5f6c4ba0344ebf9f0`.



Unity **6000.6.7f1**, unchanged packages; release-like **ARM64 IL2CPP / ETC2**, development/profiler/debugging disabled. Build exit 0; APK v2 signature, ZIP CRC and unique entries, ARM64-only native libraries, native/metadata hashes matched to build inputs, worker/wheel/grip/cargo/save generated symbols and all 16 retained save-field names verified. [Build receipt](Verification/worker-polish-build-20261112.json).



Incremental review patch: [worker-polish.patch](Patches/worker-polish.patch). Target: the exact 419-file pre-polish Cart playable source identified by the baseline manifest in [the integration receipt](Verification/worker-polish-20261112.json). It includes all changed/new assets and meta files, the editable `.blend`, exchange FBX, deterministic mesh payload, reproduction recipe and tests. It was binary-safe checked, actually applied in a clean baseline copy, and all 440 resulting authored hashes verified. It makes no commit, push, merge or publication.



Android packaging/static verification does not establish phone install/launch, physical touch, audio/vibration, lifecycle behavior, FPS, memory or thermals. See the build receipt for the actual ADB result; no new physical-device result is invented.

