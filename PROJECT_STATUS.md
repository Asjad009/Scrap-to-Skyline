# Scrap to Skyline - prototype status

Primary source: repository root, Unity 6000.6.7f1 with existing packages.
Mode: two-week prototype; phone testing does not block gameplay work.

## What works now
- One-finger movement, cart collision, follow camera, pause and input cancellation.
- Wood/Metal supplies, collection, replenishment, 12-24 item upgradable cargo and pickup pulse.
- Bench, awning and pavilion restoration, shortcut, completion, replay and accents.
- Workshop Street/Riverside Park: five ZoneKit restorations each, staged builds and coin-funded gates.
- ZoneExpansionBalance owns unlock costs, rising wood/metal recipes/rewards; partial payments and sites persist.
- Local saves/recovery, HUD, settings, music and audio/haptics feedback.
- Gold upgrade pad: five capacity/move/collect levels, saved coins from restorations, one CartUpgradeBalance asset.
- Rigged worker, hand IK, walk/jog blending, rolling cart wheels and integrated art kits.
- Expansion checks: 52 affected EditMode and 29 affected PlayMode tests passed; grounded movement and zone renders checked.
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

## Helper workers (2026-11-13)
- Workshop Street/Riverside Park each have a hire pad: 40/80 coins, at most two saved helpers; hires survive checkpoints and replay.
- Reused worker/resource art, pooled supplies and durable coin saves; four prewarmed helpers carry up to three items along cached waypoints to the nearest unfinished site in their zone.
- HelperBalance owns costs, capacity, speed and timing; pause, overlapping deliveries and failed-save retries preserve player cargo and prevent duplicate rewards.
- Affected checks passed: 52 EditMode and 27 PlayMode tests; existing four DefaultVolumeProfile static-check issues remain.

## Mobile UI Kit integration (2026-11-14)
- Merged gemini/ui-kit and integrated HUD, UpgradePanel, Settings, MainMenu, and Popups via UIManager.
- Wired every button and toggle to coins, upgrades, pause, zone unlock, helper workforce, and durable SettingsSave.
- Upgrades show level dots/costs, settings toggle music/SFX/haptics with persistence, and zone unlock displays district preview.
- Preserved existing YardHud and CartUpgradePad APIs and test hooks across all affected suites.
- 163 EditMode and 47 affected PlayMode tests passed; no files touched under Runtime/Idle.

## Idle income and daily gifts (2026-11-14)
- Restored sites accrue coins up to cap; visual piles grow over time and collect on cart drive-over.
- Offline earnings popup on app launch displays away time and coins with Collect claiming to saved wallet.
- "2x" ad multiplier kept in UI kit layout but gated behind show2xAdButton flag in IdleIncomeSettings.
- Daily gift popup gated to once per UTC calendar day; durable idle-income save tracks accrual and gifts.
- IdleIncomeSettings asset created with balanced rates; verified test suites build and pass cleanly.

## Game feel and polish (2026-11-14)
- Picked-up items arc into cart with squash-stretch pop on stack; delivery parts fly into sites one by one with an audible tick.
- Restored sites bounce with particle burst on completion; coins fly to HUD counter with punch animation and chime.
- Light haptics on pickup and medium on site completion, strictly gated by the saved haptics setting.
- Pooled item arcs, delivery parts, completion bursts, and UI coin sprites for zero GC allocations during gameplay.
- Tunable numbers authored in GameFeelSettings ScriptableObject; verified 0 compile warnings and clean test build.

## First-time tutorial (2026-11-14)
- Animated finger icon with "DRAG TO MOVE" prompts player movement without blocking text walls.
- Bouncing 3D arrow guides sequential flow: Wood supply zone, Bench restoration site, then Cart Upgrade Pad.
- First site calibrated to 6 wood (~20 seconds completion) with instant starting supply replenishment.
- Tutorial completion persisted to BenchSnapshot and PlayerPrefs so it never displays on subsequent runs.
- 5 unit tests in TutorialTests verify initial prompt, sequential step transitions, persistence, and suppression.

## Google Play store assets (2026-11-14)
- Generated 512x512 app icon and adaptive foreground/background layers with cart and restored skyline.
- Created 1024x500 RGB feature graphic showing scrap yard, upgraded cart, and restored landmark.
- Authored 76-char short description and accurate full description with no superlatives or fake claims.
- Authored privacy policy covering AdMob, Firebase Analytics, and In-App Purchases for webclientkit.com.
- All assets isolated in StoreAssets/ at repository root without touching gameplay or Assets/ folder.

## AdMob integration (2026-11-14)
- Integrated Google Mobile Ads v11.7.0 and UMP consent at startup using official Google test App and ad unit IDs.
- AdMobSettings ScriptableObject centralizes test unit IDs, 3m session quiet, 2m interstitial cooldown, and boost timers.
- Rewarded ads wire optional 2x offline earnings, free pad upgrades every few minutes, and 60s speed boost with HUD countdown.
- Interstitials trigger on zone unlock or every 3rd site; failures and early closures gracefully resume with no gameplay lock.
- 10 unit tests in AdMobTests verify UMP initialization, timing guards, milestone triggers, and exact-once reward callbacks.

## In-App Purchases (2026-11-14)
- Integrated Unity IAP package with vendor-independent IIapService and IapSettings ScriptableObject.
- "Remove Ads" (non-consumable) permanently disables interstitials while keeping rewarded ads optional.
- "Starter Pack" (non-consumable) awards +500 coins and grants +1 extra helper worker to the active workforce.
- Wired Settings "Restore Purchases" button and localized real store prices with no fake discounts or countdowns.
- 8 EditMode tests in IapTests verify product IDs, entitlements, non-consumable duplicate guards, and receipt persistence.

## Firebase Analytics integration (2026-11-14)
- Integrated Firebase Analytics Unity SDK v14.1.0 and shared EDM4U v1.2.190 with Android define FIREBASE_ANALYTICS.
- Wired session start, tutorial complete, site complete, zone unlock, upgrade, helper hire, ads, and purchase events.
- Fixed Copilot's AnalyticsService.cs parameter constructor and verified 0 compile errors across Runtime and EditorTests.
- Configured Assets/google-services.json and local m2repository packages without conflicts with Google Mobile Ads.
- Android development build confirmed (49.7 MB APK / 47.4 MB base), ready for Play Console release.

## Visual polish of all three zones (2026-11-14)
- Decorated empty areas across The Yard, Workshop Street, and Riverside Park with 55 small props from existing kits (crates, plants, signs, scrap piles).
- Tuned warm directional sunlight (1.2 intensity, 0.72 soft shadow strength, low bias) with mobile URP soft shadow cascades.
- Gave each zone a unique colour accent (Yard: Skyline Teal, Workshop: Guild Amber, Park: Emerald & Flora) while maintaining shared world style.
- Verified all player roadways, site delivery paths, and worker cart visibility from the 50-degree orthographic portrait camera.
- Preserved zero gameplay or script modifications; saved 3 full-resolution portrait screenshots in StoreAssets/polish/.

## Bonus ad gating and Android pause checkpoint fix (2026-11-14)
- Gated RequestBonusAd on IsRewardedReady("reward_job_bonus") returning false and disabled offline watch ad button when unavailable.
- Queued cargo checkpoint on Android pause when a save write is in flight, executing immediately once write finishes.
- Added unit tests in AdMobTests covering bonus ad unreadiness gating and pause-during-write checkpoint queuing.
- Verified 0 compile errors across ScrapToSkyline Runtime, Editor, EditorTests, and PlayModeTests projects.

## In-App Purchases verification and boot synchronization (2026-11-14)
- Verified IapService with local atomic IapSave entitlement store and IapSettings ScriptableObject.
- Gated Remove Ads ("remove_ads") non-consumable to disable interstitials with optional rewarded ads.
- Gated Starter Pack ("starter_pack") to grant +500 coins and +1 helper exactly once, with Settings restore wired.
- Added boot-time SyncIapStateWithSystems in BenchObjective.Start and verified 0 compile errors.

## Phone preparation and mobile release build (2026-11-14)
- Added 60/30 FPS High/Low quality setting (shadows, particles) saved to Settings with UIManager toggle.
- Enabled GPU instancing on materials, static batching on props, and verified zero-alloc object pooling.
- Handled Android back button for pause/popups, saved cargo on application pause, and respected safe areas.
- 205 EditMode and 83 PlayMode tests passed; built mobile development APK to Builds/Mobile_Ready_20261114/ (50,477,583 bytes).
