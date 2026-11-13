# CartKit integrated into the playable yard — 12 November 2026

The latest playable source at `.utmp/m4b1-isolated` now uses Antigravity's original CartKit for the live cart. The twelve-piece cargo arrangement fits its bed, worker IK uses its handle sockets, and four modular wheels roll from actual travel. The old cart and wheel proxies are hidden; the previous runtime side/handle geometry is not generated when CartKit is assigned. The original fallback remains available to setups without that assignment.

## Behavior and boundaries

`InventoryStackPresenter` has one serialized prefab reference in the saved yard. It installs the frozen visual prefab, retains the existing cargo mesh/material and placement behavior, and connects the existing worker grip component. A new `CartWheelVisual` performs presentation only in LateUpdate. It preserves mirrored wheel rest rotations, rolls around parent X, accounts for wheel travel through turns, and ignores teleport discontinuities and paused motion. It never moves the CharacterController or changes inventory/save state.

A focused regression reproduced wheel motion in the exact frame that timeScale was set to zero. Checking timeScale immediately, alongside deltaTime, fixes that pause-frame issue. The first cargo test also exposed an incorrect test assumption that the collector was attached to WorkerCart; the fixture now uses the actual scene-owned collector. Initial failed runs remain in the evidence folder.

Original CartKit import bytes, worker assets, YardKit, RestorationKit, movement/input, camera, HUD, save transactions, recipes, audio/haptics, packages and project settings are preserved. Source changes are confined to the presenter, the single saved-scene prefab reference, new wheel presentation and its regression fixture, updated worker expectations, and dedicated screenshot paths in two existing fixtures.

## Verification

- Imported asset tests: **10/10** passed.
- Focused cart pause/cargo regressions after fixes: **2/2** passed.
- Complete final sequential suites: **112/112 EditMode**, then **65/65 PlayMode**, zero failed/skipped; both processes exited 0.
- Existing graphics-enabled worker contact/locomotion, yard routes, all three durable restoration jobs, reload and replay checks pass in the final suite.
- In the final worker fixture, reported maximum hand-bone/socket error rounds to 0.0000 m for idle, full walk and turns. This is Editor skeleton/IK evidence, not physical-device touch or animation-quality acceptance.
- Live cart: **1,588 triangles, five renderers, one shared material**. Measured initial radial extent is **1.11496 m**, inside the unchanged **1.15 m** controller radius. Full mixed cargo is bounded within the measured bed and clears its floor; unloading removes cargo while retaining the cart.
- Static checker retains only the same four documented DefaultVolumeProfile missing-script records, with zero new errors/warnings. The preserved legacy profile was not edited.

All **419** final source-file hashes are recorded in [the integration receipt](Verification/cart-integration-20261112.json). Of the 390 pre-cart files, **385 remain byte-identical**; five existing paths change intentionally. No source file is removed. Historical screenshots overwritten by older regression fixtures were archived and six original paths restored byte-for-byte.

## Visual evidence

[Gameplay contact sheet](Screenshots/cart-integration/cart-gameplay-contact-sheet.png) shows the actual yard, a full mixed cart and completed restoration. Individual captures:

- [Start](Screenshots/cart-integration/01-start.png)
- [Full mixed cargo](Screenshots/cart-integration/00-full-cargo.png)
- [Bench delivered](Screenshots/cart-integration/02-bench-delivered.png)
- [Awning restored](Screenshots/cart-integration/02b-awning-restored.png)
- [All jobs restored](Screenshots/cart-integration/03-restored-explore.png)
- [Replay damaged state](Screenshots/cart-integration/04-replay-damaged.png)

Portrait and tall-portrait captures were rendered and inspected. The attempted close-up made through the older screenshot helper is excluded: that helper intentionally enforces gameplay zoom. Antigravity's studio render is retained as asset evidence; it is not treated as proof of live hand contact.

## Review patches and delivery corrections

[Combined patch](Patches/cart-combined.patch) applies to the exact 390-file pre-cart source. [Integration patch](Patches/cart-integration.patch) applies to that source plus the frozen CartKit **Assets** import. Use either path, not both. Both include the six dedicated CartKit preview screenshots required by the imported tests. Each was apply-checked, actually applied in a clean copy, and all 419 resulting source hashes verified. Patch hashes and baseline contracts are in the receipt.

Antigravity's frozen delivery commit is `22f401994358fc9aa74ac74fc501781a501aa1d3`; its original patch is archived unchanged. Inspection corrects several handoff claims: the actual palette import uses sRGB=true; left wheels have mirrored 180-degree Y rest rotations; one shared material does not prove SRP batching or draw-call counts. Actual frozen-patch size/hash are recorded rather than copied from the prose report.

The root PROJECT_STATUS.md had been reverted to a historical M2a snapshot during the art task. Its current restoration closeout/history was recovered from the preserved isolated copy before this iteration's status update. The reverted root copy remains archived in the evidence folder.

## Android packaging and next work

Fresh verified local candidate: `Builds/Cart_Playable_20261112/ScrapToSkyline.apk`, **26,548,214 bytes**. SHA-256: `b3aa90979e39424bb4bcd9fa62468c02d8d0e6e5b00298c96982eeb09e5740cb`.

Pinned Unity 6000.6.7f1, original packages, release-like ARM64 IL2CPP/ETC2; development, profiler connection and script debugging are disabled. Build exit 0; APK v2 signature, ZIP CRC/unique entries, ARM64-only native libraries, packaged native/metadata input hashes, wheel/grip/cargo/save generated code and all 16 retained save metadata fields verified. All 419 authored source hashes still match the tested source after packaging; the build required no restoration of authored files. These are build/static checks, not phone serialization proof. The [build receipt](Verification/cart-build-20261112.json) records the details. The earlier Restoration_Playable APK and evidence remain preserved.

No phone is connected at the device check. This iteration does not establish phone install/launch, lifecycle/serialization, audio/vibration, warmed FPS, memory or thermals. Earlier owner-reported manual acceptance and continuation approval remain valid without inventing a new phone/build identity.

Antigravity's independent next assignment is the original two-resource wood/metal visual family in [GEMINI_RESOURCE_KIT_NEXT.md](GEMINI_RESOURCE_KIT_NEXT.md), also copied to the canonical next-prompt file. It is prepared for the owner to send manually; dispatch/running status is not claimed. No push, merge, publication, purchase, new service or package upgrade.
