# RestorationKit playable integration — 11 November 2026

Antigravity's delivered six-prefab RestorationKit is now part of the latest playable three-job yard at `.utmp/m4b1-isolated`. The bench, awning and pavilion start damaged, become restored after successful durable completion, survive reload and return to damaged form on replay. The previous YardKit environment, HUD, controls, save safeguards and audio remain integrated. This completes this local playable integration; physical phone validation and final-release production remain separate.

## What changed

- Reviewed and imported only 41 new Assets files from `gemini-restoration-art.patch`, SHA-256 `76b278cff76e84d4e74a7a4c3e750de2cd5073a301d555b43e9ae5ff82b96443`, using an explicit disposable repository for patch proof. The older snapshot's reported suites were not substituted for tests of the latest source.
- Added a small RestorationPresentation view and a resource prefab referencing all six assets. It replaces legacy rendering while keeping the original named structures, collision objects, delivery pads and progression authority. Completion reveals include the restored asset through the existing feedback presenter; Reduced Effects remains supported.
- Damaged models explicitly cancel the flattened ReturnPad parent scale, keeping authored metre-scale footprints and height. Actual gameplay bounds are tested, including replay.
- Damaged/restored visibility follows published state, with no save/inventory mutation in the new view. A failed save and a completed-but-unpublished write keep damaged art visible. Successful publication reveals repaired art. Replay and durable reload are tested.
- Pavilion Classic/Milestone accents use two fixed shared material/palette variants derived from AccentRegistry colours. Only the roof/finial palette cells change. No per-instance materials or new shader/package dependency.
- Corrected the delivered preview's visible palette-grid floor. Actual rerenders still showed the problem after binding a white texture in the material; explicitly binding the neutral texture/colour on preview renderers fixed it. Before images remain in the frozen delivery/root previews; corrected images are separate.
- Disabled restoration prop shadow casting/receiving, palette mips/readability, fixed preview output to stay inside the current project, removed parent-folder screenshot-test fallback, and made render-target/texture cleanup exception-safe. The original Gemini project and patch are untouched.

## Evidence

Final affected Editor checks **18/18** and graphics-enabled gameplay checks **18/18** pass. Complete final suites then ran sequentially: **102/102 EditMode**, followed by **63/63 PlayMode**, zero failed/skipped, exit 0.

An earlier complete pass still missed a flattened damaged-model scale; final visual review caught it, and final checks now assert live world scale and mesh bounds. Pre-correction captures/source receipt/patches are retained under Logs/restoration-integration-20261111/pre-scale-*.

The new failure/publication regression verifies actual retry and disk save before revealing completion. The route walkthrough verifies live wood/metal collection, the existing divider bypass, all three delivery jobs, the open shortcut, completed-yard reload and replay with Reduced Effects. Later recipe stock is injected off-pad while no save is pending; this isolates route/progression proof from replenishment timing. Existing pause/input, accents, recovery/reset/retry, cargo and audio tests also pass.

Actual gameplay captures (540x960 and 540x1200):

- [Damaged yard](Screenshots/restoration-integration/01-start.png)
- [Bench restored after delivery](Screenshots/restoration-integration/02-bench-delivered.png)
- [Awning restored](Screenshots/restoration-integration/02b-awning-restored.png)
- [All jobs restored](Screenshots/restoration-integration/03-restored-explore.png)
- [Tall portrait restored](Screenshots/restoration-integration/03-restored-tall.png)
- [Replay returns to damaged](Screenshots/restoration-integration/04-replay-damaged.png)
- [Corrected neutral kit preview](Screenshots/restoration-integration/fixed-restoration-kit-contact-sheet.png)
- [Scripted gameplay walkthrough](Screenshots/restoration-integration/restoration-gameplay-walkthrough.mp4): live route samples at 4 fps; not a physical touch session or performance capture.

The six visual assets total 2,299 triangles and six mesh renderers, with three states active at a time. The original kit uses one shared material, plus the two fixed Pavilion accent variants. These are geometry/material counts, not measured draw calls, FPS or memory. No batching claim is made. The prior 45-renderer YardKit dressing is unchanged.

## Preservation and review

The entire 333-file prior playable source and its Docs were archived before edits. **330/333 existing source files remain byte-identical**. Existing changes are confined to BenchObjective's owned visual hooks and the two gameplay fixtures. YardHud, save/audio components, authored scenes, settings, packages and existing meta bytes are unchanged. Test-generated legacy capture replacements were archived, then **six pre-existing paths were restored byte-for-byte** from the pre-iteration Docs archive. This avoids a new loss like the previous iteration's already-documented historical HUD capture loss.

Current final source: **390 files**. New assets include required binary textures and all meta GUIDs. Static checker retains only the same four documented DefaultVolumeProfile records, zero warnings; the original profile is preserved.

Reviewable `Docs/Patches/restoration-combined.patch` applies to the exact previous 333-file playable-yard baseline. `Docs/Patches/restoration-integration.patch` applies to that baseline plus the frozen RestorationKit Assets import. Use either path, not both. Both pass apply-check and actual application in clean copies with `core.autocrlf=false`; all final source hashes match. Corrected self-contained kit previews are included. Previous root screenshots, source receipts, APKs and frozen delivery remain preserved.

## Fresh APK

`Builds/Restoration_Playable_20261111/ScrapToSkyline.apk` — **26,517,670 bytes**.

SHA-256: `d7dbb83f740c6918f27a1e1a07be719068332e406343f10da0b3aee274a6ec40`.

Pinned Unity 6000.6.7f1; original packages; release-like ARM64 IL2CPP/ETC2 with development/profiler/script-debugging disabled. Build exit 0, APK v2 signature, ZIP CRC/unique names, only ARM64, matching packaged native/metadata inputs, restoration/HUD/save/audio symbols and all 16 save-field names verified. Static metadata retention does not establish phone serialization.

[Source/tests/import/patch/capture receipt](Verification/restoration-integration-20261111.json), [build receipt](Verification/restoration-build-20261111.json). No connected phone: performance, thermals, lifecycle/process-kill/serialization and physical audio/vibration remain unmeasured. Owner-reported manual acceptance/continuation remains approved. No push, merge, publication, paid asset, service or dependency upgrade.
