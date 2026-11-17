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
- IAP receipt validation is scaffolded but off: generate GooglePlayTangle (IAP Receipt Validation Obfuscator, needs the Play license key) and add define STS_IAP_RECEIPT_VALIDATION.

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

## Polish pass - Phase 1: solid (2026-11-15)
- Reward race fixed: AwardCoins, free upgrade, tutorial and Starter Pack now queue into the next durable save (never overlap an in-flight write, re-queued on failure); pad saves/replay clone the full snapshot so tutorial/progress fields survive.
- Bonus, free-upgrade and speed ads check IsRewardedReady first; ad callbacks run on the main thread; pause waits briefly for an in-flight write, then saves queued rewards and cargo; quit saves too.
- Upgrade panel shows 6 compact tracks; coin piles/market sign no longer allocate per frame; save size cap raised to 32 KB.
- 209 EditMode and 83 PlayMode tests pass.

## Polish pass - Phase 2: security (2026-11-15)
- IAP was simulated (free grants, hard-coded $ prices): now real Unity IAP 4.12; grants only from ProcessPurchase/restore, persisted, prices from store metadata ("..." until loaded).
- Starter Pack granted once via a save flag; offline earnings capped at 120 min and a clock rollback credits nothing; saves stay dual-slot SHA-256 with fallback.
- Repo has no keystores, secrets or real ad IDs (Google test IDs only); no cheat/debug menus exist in runtime code.

## Polish pass - Phase 3: progression and economy (2026-11-15)
- 6 curve tracks x 30 levels (CartUpgradeBalance), XP/levels + daily tasks + Skyline Tower landmark + scrap markets (ProgressionBalance), all authored by Editor/EconomySetup.
- EconomySimulatorTests plays an average player against the real assets and asserts the pacing targets below.

| Metric (simulated average player) | Target | Result |
|---|---|---|
| First coins / restoration / upgrade affordable | 10 s / 30 s / 60 s | 6 s / 6 s / 6 s |
| Workshop Street / Riverside Park unlock | 8-12 / 30-45 min | 8.0 / 34.3 min |
| Skyline Tower complete | 2-3 h | 2.2 h |
| All upgrade tracks maxed | 3-4 h | 3.2 h |
| Max gap between purchases (early / mid / late) | 90 s / 5 min / 15 min | 85 s / 3.6 min / 7.7 min |
| Gates / landmark gate / helpers | - | 515, 1400 / 14000 / 120, 300 coins |
| Item coins (yard, WS, RP, tower) / market | - | 1, 2, 3, 4 / 2, 1, 2, 3 per item |
| Offline cap / idle base | 2 h | 2 coins/min/site, x1-x4 via Idle track |

## Polish pass - Phases 4-7: feel, monetization, UX, performance (2026-11-15)
- Feel: cargo stack wobbles on a spring, delivery ticks rise in pitch, HUD coins roll up with punch and "+N", purchases pop the stack with haptic and "UPGRADED!", level-up/district/tower celebrations (1.6 s, tap to skip), camera look-ahead, helper stride matches speed.
- Monetization: interstitials never in the first session's first 5 min, 3 min apart, never with Remove Ads; Starter Pack offered after the first district (localized price only); optional 2x restoration reward ad; ad buttons hidden when no ad is ready; ad_rewarded_offer/offline_claim/tutorial_step/level_up/daily_task_complete events added.
- UX: always-on "NEXT:" goal line with ground arrow, daily tasks panel, Privacy Policy placeholder button, back button closes HUD popups first.
- Performance: coin piles/HUD text rebuild only on change (no per-frame strings), runtime materials use GPU instancing; Android textures ETC2/ASTC unchanged.

## Polish pass - Phase 8: verification (2026-11-15)
- Fixed late finds: welcome-back popup always said "1m" (elapsed read after accrual), boot accrual ignored the Idle upgrade, per-site cap limited offline income to ~30 min (now 2 h); portrait canvases match width so tall phones (1080x2400) never clip.
- FirstSessionTests (real balance): first coins and restoration within seconds, XP granted, upgrade affordable, daily tasks present, rewards durable and exactly-once across a mid-save reward.
- Full suites: 209 EditMode and 85 PlayMode pass (1 skipped); development APK in Builds/Polish_<date>/.
NEXT: phone test (purchases need Play Console products remove_ads/starter_pack), real privacy URL in UIManager.PrivacyPolicyUrl, then receipt validation (Known issues).

## Visual overhaul V1 - look and camera (2026-11-16)
- Perspective gameplay camera (35 deg FOV, 50 deg pitch); FollowCameraRig keeps the old 6.5 m portrait half-width at any aspect, same follow/look-ahead.
- WorldLook/WorldLookSettings: warm sun, soft shadows, trilight ambient, fog; warm post Volume (bloom, grade, vignette) on High only.
- Quality tiers: Low = RP_Mobile (hard 1024 shadows, no post), High = RP_Mobile_High (soft 2-cascade 2048, 4x MSAA, half-res SSAO); enabled colliders unchanged.
NEXT: V2 world art from ArtImports packs (ground, sites, props, skyline), keep footprints.

## Visual overhaul V2 - world art (2026-11-16)
- WorldKitBuilder bakes CC0 Kenney/KayKit/Quaternius models (Assets/ThirdParty, see Docs/ASSET_REGISTER.md) into the existing kit meshes on one 1024 atlas: broken sites are debris, restored ones colourful (flags, flowers, water, lamps).
- WorldDressing (runtime, visual only): textured grass/flagstone grounds, decals, rounded pads, gold coin piles, cones on locked gates, background ring (hedges, trees, street, cars, buildings, scrap yard).
- Restored sites are fitted to their original bounds: enabled colliders identical to before (capture dump + ZoneKit footprint test); kit tests now check the shared atlas.
NEXT: V3 worker/helper life (idle fidget, celebration), helper uniform variant, atlas cart.

## Visual overhaul V3 - characters and animation (2026-11-17)
- Worker was already a rigged CC0 Quaternius humanoid (1.4 m) with UAL push clips and no new character/Mixamo files were in ArtImports, so it was extended: Fidget (Idle_Talking_Loop) after idle, Celebrate (Dance_Loop, grip IK eased off) on site completion/level-up; both yield to movement at once.
- Helpers reuse the rig in a hi-vis yellow uniform (T_Worker_Helper) with the same fidgets; timings live in GameFeelSettings.
- Cart rebuilt on the atlas (teal tray, plank bed, gold rims, flag, spoked Kenney wheels) at the exact grip/bed/axle points; CartWheelVisual still spins wheels.
NEXT: V4 particles (dust, sparkles, confetti, coin shine), restoration drop-in with shine sweep, rounded UI skin and icons.

## Visual overhaul V4 - effects and UI look (2026-11-17)
- WorldFx: cart dust per metre, pickup sparkles (warm wood / cool metal), confetti + star pop + ground ring on site completion and level-up, coin-pile twinkles; Reduced on Low/reduced effects.
- RestorationFx: new build stages and tower floors drop in with bounce/overshoot (transform restored exactly), restored sites get a shine sweep.
- UI: kit sprites redrawn glossy with depth (same sizes/borders), runtime panels/buttons rounded via UiSkin, 3D-rendered coin/wood/metal/glass/cart icons + bolt/magnet in the HUD and upgrade rows; duplicate legacy YardHud card no longer drawn.
NEXT: V5 performance pass (draw calls, ASTC, LOD/shadows on Low), full suites, dev APK, push.

## Visual overhaul V5 - performance and check (2026-11-17)
- Static batching for yard decor and district/landmark grounds, walks, pads, fences and gate dressing (site art stays dynamic for its animations): editor draw calls 234/197/152/85 -> 114/129/91/57 (yard/workshop/park/tower), 105-123k tris.
- Textures: atlas 1024, all others <=512, Android ASTC (6x6 world, 4x4 UI) and build subtarget ASTC; Low tier: no post, hard 1024 single-cascade shadows, 85% render scale. No LODs (fixed camera distance).
- Full suites: EditMode 216 (215 pass, 1 transient Windows file-lock failure passed on rerun), PlayMode 86 pass + 2 opt-in skipped; dev APK Builds/Visual_20261117_1046/ScrapToSkyline.apk (66.5 MB).
NEXT: phone test (FPS on mid/low-end, cost of soft shadows + SSAO on High), then decide on Skyline Tower art and a dedicated worker model.
