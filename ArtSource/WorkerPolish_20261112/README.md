# Worker polish editable source — 12 November 2026

Open `WorkerPolished.blend` in Blender. It contains the working mesh, a 65-bone editable rest rig with an Armature modifier, normalized two-influence vertex groups, packed workwear texture, and a hidden baseline comparison mesh. Runtime scale remains 0.77345, approximately 1.4 m tall. The .blend uses source Z-up coordinates; the existing Unity prefab/Avatar remains the runtime skeleton.

Controlled edits: 804 original vertices changed (maximum source displacement 0.011918 m) for fuller jacket waist/torso, sleeve volume and broader boots. New continuous teal workwear atlas with orange/silver band replaces ragged shoulder UV coverage. Smooth normals were recalculated. Head geometry, skeleton, joint locations and source FBXs were preserved. Mesh remains 3,797 triangles; 1,881 editable vertices become 1,997 runtime vertices after UV seam splitting.

`WorkerPolished.mesh.json` is the deterministic Unity mesh payload consumed by WorkerPolishTools.ApplyPolish. It retains original bone ordering and bindposes, avoiding Avatar/bone reimport changes. `Assets/Games/ScrapToSkyline/Content/Art/Worker/Source/WorkerPolished.fbx` is the compatible one-skinned-mesh FBX exchange export. The shipped prefab uses the existing Worker_Mesh asset with the edited payload and original GUID.

Reproduction from the applied project root: run Blender with `--background --factory-startup --python ArtSource/WorkerPolish_20261112/polish-worker-blender.py`, then run Unity's WorkerPolishTools.ApplyPolish and PolishLocomotion. Original T_Worker_BaseColor.png and worker-baseline.json are inputs. Save/open the .blend normally for manual edits.

Provenance: derivative of the project's existing Quaternius Universal Base Characters and Universal Animation Library (CC0), as recorded in Assets/Games/ScrapToSkyline/Content/Art/Worker/INTEGRATION_NOTE.md. No external assets were downloaded. Blender 5.2.3 LTS was extracted locally from the owner's existing MSI; no system installation or Unity/package upgrade was made.
