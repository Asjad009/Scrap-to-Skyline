# Scrap to Skyline - prototype status

Primary source: repository root, Unity 6000.6.7f1 with existing packages.
Mode: two-week prototype; phone testing does not block gameplay work.

## What works now
- One-finger movement, cart collision, follow camera, pause and input cancellation.
- Wood/Metal supplies, collection, replenishment, 12-item cargo and pickup pulse.
- Bench, awning and pavilion restoration, shortcut, completion, replay and accents.
- Local saves/recovery, HUD, settings, music and audio/haptics feedback.
- Rigged worker, hand IK, walk/jog blending, rolling cart wheels and integrated art kits.
- Last root checks: 126 EditMode, 67 PlayMode and 4 Python tests passed; one manual capture skipped.

## What is next
- Polish the existing collection/delivery/restoration loop for the two-week prototype.
- Put tunable values in ScriptableObjects when touching gameplay systems.
- Use affected tests per task; full suites only before an Android build.

## Known bugs and limitations
- Legacy DefaultVolumeProfile has four missing-script references in the static checker.
- Minor worker foot sliding remains; hand contact can have a small solver offset.
- Physical-device lifecycle and performance are unmeasured, not gameplay blockers.
