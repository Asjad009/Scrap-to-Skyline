# Scrap to Skyline — Game Design Document

Version 0.1 · 3 November 2026 · Concept approved; detailed design proposed

## Product

An Android-first, portrait, single-player 3D casual restoration game. Push a small magnetic cart, collect wood and metal, deliver the right mix, and watch an abandoned yard become a miniature community space. The core fantasy is making something useful from discarded materials. The working title is not trademark-cleared.

The initial audience hypothesis is casual collection, makeover and light optimization players who prefer short sessions. Readable shapes and minimal text support broad accessibility. This is not a declared store age rating or a decision to target children. Audience, launch markets and privacy requirements must be resolved before public testing with service SDKs.

Business aim: learn whether a low-cost, replayable loop can sustain retention and positive unit economics. No revenue or physiological response is guaranteed. Reward timing below is an untested design hypothesis.

## Design pillars

1. Every delivery visibly improves the scene.
2. Movement and collecting feel good before progression systems are added.
3. Capacity and route choices create small decisions; ordinary play is always sufficient.
4. A completed job provides a natural stopping point.
5. Shared technology stays independent of the restoration theme.

## Gameplay loop

See the next repair → choose a material route → collect a limited load → deliver exactly what is needed → watch parts snap into place → use a newly opened route → choose another job or stop.

Movement begins in the gameplay scene; no account or onboarding questionnaire. An optional hint points to the first wood pile. The first delivery builds a bench in front of the player. The game does not require waiting, paying, or watching an ad to finish a job.

## Controls and camera

One finger operates a floating virtual joystick in the lower gameplay region. Touching a UI button never starts movement. Finger release stops the cart with a short ease-out; loss of focus cancels input. Mouse dragging supplies an editor equivalent. No jumping or combat.

Use a fixed-angle orthographic camera with gentle position follow, fixed rotation, safe-area-aware framing and no automatic zoom during collecting. Screen-relative input maps to the ground plane, so pushing up moves visually upward. Soft boundaries and simple obstacle collision keep the cart inside the yard. The player should never be hidden by tall buildings; use low props first.

Delivery starts after the cart remains within a build pad for 0.3 seconds. Only matching outstanding recipe items transfer, initially at one item every 0.12 seconds. Leaving pauses the transfer. Input remains available. These tuning values require device testing, not fixed product promises.

## Materials, cart and recovery

Wood is orange rectangular planks; metal is blue angular ingots. Both also have distinct icons and outlines. Each piece consumes one capacity unit. Initial capacity is 12; carrying does not slow movement in the prototype.

Pickup radius begins at 0.8 world units. Pieces follow a short curved animation into a rendered stack; inventory changes exactly once when collected. Visual stack height is capped independently of inventory. A full cart shows a brief capacity cue rather than repeatedly rejecting input with noise.

A return pad lets the player release unnecessary materials, with no monetary penalty. Job boundaries also return unused pieces to their supplies. Build pads cannot consume excess materials or accept the wrong type. Replenishing supplies maintain enough reachable material to complete every outstanding recipe. The prototype has no irreversible resource depletion or soft currency cost for materials.

Use authored respawn points and short respawn delays, initially two seconds where needed. Pickup counts do not award currency: farming an endless supply cannot generate money. Prioritize interaction reliability over physically simulating loose scraps.

## First yard and jobs

One compact yard, approximately 18 × 22 world units, with two supply zones, a return pad, three repair sites and clear walking routes. Dimensions are an initial blockout, not an asset-production commitment.

| Job | Recipe | Minimum loads at capacity 12 | Visible outcome | New decision |
|---|---|---:|---|---|
| 01 Bench | 6 wood | 1 | Planks assemble into a bench | Learn collecting and depositing |
| 02 Awning | 8 wood + 4 metal | 1 | Frame and fabric assemble | Choose an efficient mixed load |
| 03 Garden pavilion | 8 wood + 12 metal | 2 | Roof garden and shelter assemble | Plan two deliveries and use a shortcut |

Completing the awning opens its side gate, shortening travel between metal supply and the pavilion. The gate opens immediately and its collider changes only when the visual is clear. No job needs a tool unlocked after that same job. The pavilion recipe totals 20 items and intentionally requires at least two loads.

Jobs run sequentially so the goal is always legible. Their construction objects occupy known footprints; players do not freely place buildings. Job 1 targets 20–40 seconds for a new player; jobs 2–3 target roughly 45–90 seconds each. These are playtest goals. Travel distances and pickup density, rather than large recipe numbers, are the first balancing controls.

Prototype replay resets the current yard's job layout and gives a fresh run ID; it preserves settings and milestone flags. The visible finish state must be confirmed before starting a reset. Later replays can offer alternate supply layouts and optional efficiency objectives; none are implemented yet.

## Progression and difficulty

P0 progression is three completed jobs and one neighbourhood milestone. Completing the first yard unlocks a choice of cart accent colour. It is a real saved cosmetic, not a fake reward. All jobs are replayable without losing the first-completion record.

P1 adds authored yard variations, coins, cosmetic shop and optional efficiency challenges. Functional upgrades are postponed until routing remains enjoyable at the base capacity. An upgrade must introduce a useful route decision without making earlier capacity artificially painful. No compulsory daily rewards, streak penalties, energy system or push notifications.

Difficulty changes one dimension at a time: single material → mixed recipe → two trips and shortcut. Future progression may introduce alternate recipes or a conveyor tool. Increasing every recipe indefinitely is not the content plan. Timed challenges, if added, are optional and never block the ordinary route.

## Rewards and economy

P0 has no currency shop, ads or paid purchases. Its reward is the physical build and the first-yard cosmetic choice. The framework exposes reward transactions without requiring a currency economy in the prototype.

Proposed P1 economy, subject to approval after the core test:

| Job | First-completion coins | Replay coins |
|---|---:|---:|
| Bench | 40 | 20 |
| Awning | 60 | 30 |
| Pavilion | 80 | 40 |

Cart palette packs cost 60 and 120 coins; their appearance has no gameplay advantage. First-clear rewards replace replay rewards on that clear; they do not stack. The first yard yields 180 coins before optional ads, enough to buy both initial palette packs. There is one soft currency and no premium gems. Replays may legitimately earn coins once per completed run; repeated callbacks for the same run cannot.

An optional future rewarded offer grants +20 coins, with the amount shown before viewing. Base completion and progression remain available through a separate, equally visible Continue button. Coins, prices and optional ad bonuses live in configuration and are versioned for testing. No loot boxes, cash-out or real-money earnings for players.

## Reward pacing and first session

| Moment | Feedback | Purpose |
|---|---|---|
| Each pickup | Short attraction arc, stack increment, soft sound | Confirm that input worked |
| Roughly every 8–15 seconds of productive play | Partial delivery; visible recipe decrement | Make material use tangible |
| First 30 seconds goal | Bench assembly begins or finishes | Teach the complete loop |
| By about 2 minutes | Mixed recipe completed, gate opens | Show a choice changes the space |
| By about 5 minutes | First yard completed for many players | Deliver a meaningful milestone |
| If the player chooses to continue | Replay with an efficiency goal; P1 later adds another layout | Offer mastery rather than pressure |

The three-job prototype is not expected to sustain a 15-minute session. A future 15-minute design introduces a new interaction in a second yard; this requires a later content milestone. End-of-job celebration lasts about 1–2 seconds and can be skipped after the first viewing. Repeated pickup sounds are rate-limited.

## Characters, environment and art

One friendly worker, one compact cart, simple low-poly geometry, teal clothing, orange wood, blue metal, warm neutral ground. Use a small set of modular walls, bins and repair parts. Decorative townspeople and ambient animals are optional later content, not P0 requirements. The previous generated concept board is visual direction only; it is not a 3D asset set or an implemented screen.

Three assembly sequences use authored transforms and short scale/position tweens. No rigidbody construction, cloth simulation, ragdolls, dynamic crowds or weather in the first yard. Use baked-looking lighting and restrained shadows. An asset register records creator, license and usage permission for every imported model, texture and sound.

## UI and accessibility

Gameplay HUD: job label, remaining wood/metal counts, capacity meter and pause button. Counts are remaining requirements, never an unlabeled mixture of required and collected values. The active build pad repeats the two material icons. A subtle waypoint appears after inactivity; it does not cover the route.

Completion panel: finished-object name, progress toward yard milestone, Continue/Finish and optional replay. No monetization button in P0. Settings: sound, music, haptics and reduced effects. Settings persist independently of a yard reset. Respect safe areas, readable text scaling and distinct shapes as well as colours. No screen shake by default.

Android back opens pause during play, closes the top menu if one is open, and never silently destroys progress. Resume must not retain a stuck movement touch. Include a clear Reset yard confirmation, separate from a destructive full-save reset.

## Sound and animation

Separate wood and metal pickup tones; quiet deposit ticks; a short completion chord; a mild wheel/footstep loop while moving. Use original or properly licensed audio. Rate-limit stacking sound; prioritize input and objective cues. Optional music has independent volume/mute. Walking and pushing may share a simple loop until the core test justifies more animation work.

## Monetization and analytics

No revenue SDK in the first playable. Use a disabled/no-op ad adapter and local analytics output. After gameplay validation, integrate one ad provider with test units, consent handling, failure recovery and exactly-once rewards. See MONETIZATION_PLAN.md for placements, economics and gating. Do not add a shop or ad obligation to cure weak replay.

Observe first-job comprehension, capacity blocks, returned material, delivery cadence, voluntary replay and abandonment by job. Then measure cohort retention and net LTV in larger testing. See TECHNICAL_ARCHITECTURE.md for events and saves. No account, backend or cloud save in P0. Local progress can be lost on uninstall; this limitation must be understood before public release.

## Feature priorities

| Priority | Features | Completion evidence |
|---|---|---|
| P0 first playable | Movement, collision, fixed camera, collection/capacity, return pad, three recipes, deposits, gate, assembly feedback, pause/settings, local save, local events, replay, milestone colour | Real Android loop playable; reward/save recovery tests pass |
| P1 validation/release work | Polished models/audio/UI, alternate layouts, measured performance, coin economy, cosmetic shop, optional test-ad integration, consent/privacy review, closed cohort analytics | Retention and monetization measurements; release QA |
| P2 future | Additional districts, new material transformations, carefully justified functional upgrades, iOS port, optional cloud save | Separate design and cost review |

## Success and limits

First observed playtest: at least 8/10 complete the bench without spoken help, and 6/10 choose another job when stopping is easy. These are internal decisions, not market benchmarks. Record why people stop as well as their counts. A tiny group does not establish retention, profit or broad appeal.

Main risks: collecting feels like chores; shortcut has no meaningful effect; camera/input friction; excessive content workload; save inconsistencies; low ad LTV relative to acquisition cost. Revise the smallest affected system first. The design is complete enough for architecture review; none of its gameplay is implemented or tested.
