# Bright playable yard delivered - 11 November 2026

The YardKit is integrated into the actual latest HUD/save/audio playable source at `.utmp/m4b1-isolated`. All three original restoration jobs remain playable. This local prototype iteration is complete; separate RestorationKit art and physical phone evidence remain open.

## Visible result

Resource bins mark the existing wood/metal supplies. Fence modules, walls, entrance gate, planters, shrubs, trees, tools and paving dress the perimeter. Grass, a pale workshop strip, central walking path and restoration court replace the grey ground. One existing sun and flat ambient light provide clean lighting without additional lights or realtime prop shadows. Portrait framing keeps a minimum 13-unit width at both 540x960 and 540x1200. It follows the existing worker/cart; this is not an all-yard overview at every position.

All decorative colliders are disabled in the authored environment prefab. Existing boundary, shortcut and pickup volumes remain authoritative. No recipes, quantities, capacity, footprint, dwell, durable progression, save fields, recovery, reset/retry, audio components or packages were changed. All 261 existing source files except the owned BenchObjective hookup and MovementTests fixture are byte-identical to the preserved 263-file HUD baseline. YardHud and audio component bytes are unchanged. Existing authored scenes, settings, packages and meta files are unchanged. No original sibling project or Gemini project was edited.

## Asset acceptance fixes

The frozen Gemini patch was SHA-256 verified, checked and applied in an explicit disposable repository. Only its 55 Assets files were imported into the latest source. The old snapshot's reported tests were not reused as current proof. The corrected preview has all ten props inside portrait edges and one solid pedestal swatch. Builder reruns update existing mesh objects without replacing GUIDs; temporary palette texture and render targets are cleaned up, including render failure paths. Palette mips/readability are disabled; Point filtering is retained. Prop shadows are explicitly off. Preview output and its test now use the current project's own Docs directory.

The kit uses one material, but this does not establish one draw call or measured batching. Actual placed environment: **45 renderers, 2 materials, 6,946 triangles**; the existing ground uses one additional shared material. Whole-scene counts, batching, FPS and memory are not inferred from these numbers.

## Actual proof

- Affected asset tests: **9/9**. Final graphics-enabled movement/UI plus decorated route/progression checks: **4/4**.
- Final complete suites executed sequentially on final source: **93/93 EditMode**, then **62/62 PlayMode**, zero failed/skipped, exit 0.
- The new walkthrough uses the unchanged CharacterController through actual wood/metal collection, the existing divider bypass, all three delivery pads, the unlocked shortcut and durable completed-yard reload. Later recipe stock is injected before entering pads to isolate route/progression proof from replenishment timing. Existing full-suite synthetic pointer/touch/focus/pause/replay/recovery tests also pass.
- Actual Unity gameplay captures: [start](Screenshots/playable-yard/01-start.png), [bench delivered](Screenshots/playable-yard/02-bench-delivered.png), [restored exploration](Screenshots/playable-yard/03-restored-explore.png), [tall start](Screenshots/playable-yard/01-start-tall.png), [tall restored](Screenshots/playable-yard/03-restored-tall.png). [Corrected kit preview](Screenshots/playable-yard/kit-preview-fixed.png).
- [Scripted gameplay walkthrough](Screenshots/playable-yard/scripted-gameplay-walkthrough.mp4): sampled live graphics at 4 fps, not a phone/touch session or performance capture. Later jobs use injected recipe stock as above.
- HUD source bytes are preserved while the world adds the delivered kit, coloured ground and paths. Exact before/after image comparison is unavailable: the legacy suite overwrote the three old isolated mobile-hud BMP paths before they were archived. Their original hashes remain in the historical receipt, but those paths no longer match. Current iteration captures are archived separately; this evidence loss is not presented as preservation. Original worker/cart and block restoration visuals remain prototype quality; a full reference-art match is not claimed.

Earlier failed runs remain in Logs/playable-yard-20261111: tests initially missed pickup rows and live pad offsets; a route attempted to cross the closed divider; a UI fixture selected the display-only HUD canvas; stock injection raced a pending save. Test fixtures now traverse the real bypass/shortcut, target the interactive MovementUI and respect IsSaving before stock injection. The tall capture also exposed clipping, corrected with minimum-width framing and rendered bin-bound checks. Final test results supersede these retained failures.

Static GUID checker: the same four known DefaultVolumeProfile records, zero warnings, no new findings. Original profile preserved. Builder was run repeatedly; asset references and existing meta GUIDs remain intact. No performance/batching or phone-serialization claim is made from Editor or metadata evidence.

## APK and review

Fresh release-like ARM64 IL2CPP/ETC2 APK: `Builds/Bright_Playable_Yard_20261111/ScrapToSkyline.apk` (**26,449,330 bytes**).

SHA-256: `fdc16b4913b727da5860d8f63f8199b66e811576430b170d9eb6e0d923fc82bc`.

Unity 6000.6.7f1 and original packages preserved. Build exit 0, v2 signature, ZIP CRC/unique names, only ARM64, matching packaged libil2cpp/global metadata inputs, current environment/HUD/save/audio symbols and all 16 save field names verified. Development/profiler/script-debugging remain disabled. Prior APKs remain preserved.

Review patches: `Docs/Patches/playable-yard-combined.patch` applies to the exact 263-file HUD source and contains the complete integration plus binary assets/meta and kit preview. `Docs/Patches/playable-yard-integration.patch` contains owned fixes/hookup relative to that source plus the frozen kit Assets. Both pass apply-check and actual application in separate clean copies with Git core.autocrlf=false; applied source hashes match all 333 final project files. The frozen `gemini-yard-art-8f403e9.patch` remains unchanged. Do not apply the combined and incremental patch together. No commit, push, merge or publication was performed in the original repository.

Exact final source, import, patch, test/log and screenshot hashes: [iteration receipt](Verification/playable-yard-20261111.json). APK/signature/packaged-input hashes: [build receipt](Verification/playable-yard-build-20261111.json).

## Remaining work

Gemini separately owns RestorationKit; it was not delivered during this chat and was neither implemented nor edited here. Its future damaged/restored visual hookup remains separate. No connected phone was available: installation, physical audio/vibration, process-kill/lifecycle/serialization, FPS, frame time, memory, thermals and startup/save latency remain NOT MEASURED. Owner-reported manual acceptance and continuation approval persist without invented device/build identity. No dependency change, paid asset, service, push, merge or publication.
