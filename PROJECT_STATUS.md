# Scrap to Skyline - prototype status

Primary source: repository root, Unity 6000.6.7f1 with existing packages.
Mode: two-week prototype; phone testing does not block gameplay work.

## What works now
- One-finger movement, cart collision, follow camera, pause and input cancellation.
- Wood/Metal supplies, collection, replenishment, 12-24 item upgradable cargo and pickup pulse.
- Bench, awning and pavilion restoration, shortcut, completion, replay and accents.
- Local saves/recovery, HUD, settings, music and audio/haptics feedback.
- Gold upgrade pad: five capacity/move/collect levels, saved coins from restorations, one CartUpgradeBalance asset.
- Rigged worker, hand IK, walk/jog blending, rolling cart wheels and integrated art kits.
- Upgrade checks: 49 affected EditMode and 35 affected PlayMode tests passed; rendered pad/panel inspected.
- Mobile UI Kit: HUD, UpgradePanel, ZoneUnlockPopup, OfflineEarningsPopup, DailyGiftPopup, MainMenu, Settings.
- Portrait uGUI + TextMeshPro prefabs with safe-area anchoring, touch-target sizing and placeholder hooks.
- 8 EditMode tests verify hierarchy, components, scalers and button hooks.

## What is next
- Polish the existing collection/delivery/restoration loop for the two-week prototype.
- Put tunable values in ScriptableObjects when touching gameplay systems.
- Use affected tests per task; full suites only before an Android build.

## Known bugs and limitations
- Legacy DefaultVolumeProfile has four missing-script references in the static checker.
- Minor worker foot sliding remains; hand contact can have a small solver offset.
- Physical-device lifecycle and performance are unmeasured, not gameplay blockers.
