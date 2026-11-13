# First mobile game: discovery and decision brief

Prepared for Asjad · 3 November 2026 · Phase 1 only

Status: concept recommendations, not an approved GDD. No Unity project or game code has been created. All names are working titles; name availability and trademarks have not been checked. These are independently proposed combinations, not claims that no similar game exists.

## 1. Decision in plain English

Recommend testing **Scrap to Skyline** first: collect useful scraps with a small cart, choose the required materials, and deliver them to visibly rebuild a miniature neighbourhood. The proposed distinction is that your collection route depends on the next construction recipe, and completed structures change the next route. It must prove enjoyable in one tiny yard before we add a city.

Second choice: **Slice & Serve Circuit**, a compact pizza-routing game. Third: **Parcel Switchyard**, a conveyor-switching puzzle. The five-concept shortlist also includes **Rain Rescue Routes** and **Rooftop Relay**.

“High dopamine” is not a product metric we can promise. We can design responsive controls, satisfying feedback, meaningful choices, visible transformation, and voluntary replay, then measure whether players enjoy them. Income depends on retention, acquisition cost, monetization and production cost together.

## 2. Reference image analysis

All eight uploaded reference images were inspected. They comprise one pizza/cash illustration, two Bridge Race store screenshots, and five squad/shooter screenshots. The exact selected edit source is the final squad image. A proposed concept-art transformation uses that exact source; it is not a playable build.

| Reference | Directly visible | Design interpretation | Limits of the evidence |
|---|---|---|---|
| Pizza/cash illustration | Bright pizza, simple worker, piles of money | Immediately understandable activity; appetizing completion; visible business growth | An illustration cannot establish controls, reward timing, economy or retention |
| Bridge Race: collecting area | Colour-coded floor pieces, tall carried stacks, other characters, bridge entry | Picking up adds physical, readable progress; collection fuels traversal; route competition creates decisions | Movement feel and actual collision rules require playtesting |
| Bridge Race: red bridge | Collected blocks become a traversable path toward a finish | Spend what you collected to accomplish a visible objective; anticipation of reaching the next platform | A still does not prove level duration or fairness |
| Squad: small group and numbered barrels | Small starting squad, different weapon rewards and health numbers | Offer a readable choice and show potential growth early | Advertised presentation may differ from live gameplay |
| Squad: large group and barrels | Many units, firing effects, stronger equipment | Visible increase in power and density; rapid response to input | Lots of units add simulation, animation and rendering cost |
| Squad: repeated +3 gates | Repeating positive gates, alternate multiplier route, distant boss | Frequent progress punctuated by a larger objective; short-term versus long-term choices | Meaningful choice is not proven if one route is always best |
| Squad: -5/+9 and boss scenes | Positive/negative choices, a large distant opponent, numerical targets | Easy-to-read risk, future goal in view, a completion payoff | Difficulty and ad pressure cannot be inferred from screenshots |

Underlying sequence to borrow: **act → immediate feedback → visible accumulation → meaningful use → changed world → new choice**. Do not borrow their characters, exact layouts, branding, weapons or distinctive presentation.

For our prototype: feedback on each pickup; a small collection delivery every roughly 8–15 seconds; a completed object within roughly 45–90 seconds; a new interaction after several stages. These are design hypotheses, not neuroscience or market benchmarks. Use sound, animation and optional haptics without making every pickup a full-screen celebration.

## 3. Current market evidence and competitor lessons

Verified sources were checked on 3 November 2026. Figures below are source estimates, not audited earnings of our future game.

- Sensor Tower's February 2026 release reports about **$82 billion mobile IAP revenue in 2025**, up 1%. That excludes advertising income. It describes a mature market where retention matters. [S1]
- Sensor Tower's July 2026 H1 analysis reports mobile downloads down **12%** year over year to about 24 billion, while hybridcasual IAP rose about **23% to $2.4 billion**. These category totals do not predict an indie game's success. [S2]
- Supersonic's historical Bridge Race case study describes repeated changes to both gameplay and acquisition creatives before scaling. Its 2021 CPI and retention results are historical, publisher-reported and not current targets for us. [S3]

| Competitor | Verified product/progression evidence | Player-review evidence | Opportunity hypothesis |
|---|---|---|---|
| Bridge Race | Collect matching blocks, use them to build paths; Play listing includes ads and IAP [S3, S4] | The displayed review sample includes interruptions by ads and lag, including a September 2026 review [S4] | Keep collection feedback but make resource use a creative restoration decision; finish a stage without interruption |
| My Perfect Hotel | Publisher/store description: serve guests, maintain facilities, hire staff, upgrade properties and unlock locations; ads and IAP [S5] | Displayed reviews mention frequent ads and camera movement discomfort [S5] | A stable camera and small, varied tasks could preserve flow; prove this with tests |
| Real War: Survival Game / Zombie War: Real Survival | App Store description: simple controls, squad/weapon upgrades, enemy waves and bosses; optional purchases [S6] | Displayed reviews describe insufficient time, early difficulty spikes and feeling pushed toward ads [S6] | Make failure legible and every ordinary stage achievable without ad viewing |

Review samples are anecdotal and selected by the storefront. They identify issues worth testing, not their prevalence. None of these sources provides competitor net profit, current acquisition cost for our audience, or evidence that fewer ads alone will create a viable game. Mechanics can be familiar while our combination and presentation must add value.

Commercial inference: test a simple arcade action with light, meaningful persistent progression. Avoid competing initially on huge crowds, live operations or content volume. Short videos showing a real transformation may communicate the proposed game well; creative performance remains untested.

## 4. Fifteen distinct concept candidates

Each entry covers theme, moment-to-moment action, rewards, progression, stages, difficulty, distinction, art, audience, monetization, development effort, reusable systems and risk. Audience descriptions are hypotheses, not an approved age classification. All proposed purchases are optional cosmetics; ads are optional bonuses or carefully tested between-stage placements.

### 1. Scrap to Skyline — collect and construct

- **Play:** steer a magnetic cart around a tiny restoration yard. Every few seconds scoop material, choose a collection lane or deposit a recipe. Correct deliveries snap visible parts onto a building.
- **Progress:** 60–90-second build jobs; unlock a canopy, garden and workshop, then route-changing structures. Difficulty adds mixed materials, limited cart capacity and alternative delivery routes.
- **Difference/art/audience:** recipe-driven restoration changes the arena; chunky low-poly miniature streets; collection, makeover and light management players.
- **Business/build:** optional cart/architecture skins and a clearly offered end-stage bonus; medium relative effort. Strong reuse of movement, collection, deposits, objectives, saves and unlocks. Main risks: repetitive fetching and expensive building content. MVP uses authored snap animations, not physics construction.

### 2. Slice & Serve Circuit — cooking and routing

- **Play:** drag to reroute a pizza base through sauce, topping and oven stations. Every few seconds choose its next station; correct preparation creates a visible ingredient layer and a satisfied customer.
- **Progress:** three orders per 60–90-second shift; new recipes and station arrangements. Difficulty introduces conflicting routes and multiple orders, without waiting timers that require purchases.
- **Difference/art/audience:** route planning determines recipe order in a compact circular kitchen; warm toy-like food art; cooking and casual puzzle players.
- **Business/build:** kitchen/chef skins, optional clearly stated shift bonus. Medium effort; reuse objectives, recipe configurations, economy, UI and saves. Risks: crowded cooking category and unclear routing; avoid a generic restaurant clone.

### 3. Parcel Switchyard — logistics puzzle

- **Play:** tap conveyor junctions to direct shape-and-colour-labelled parcels into delivery carts. Each correct parcel clicks into its slot; every few seconds decide a switch or release a held parcel.
- **Progress:** finite 45–90-second dispatch puzzles; new junction types and depots. Difficulty adds crossing routes, parcel order constraints and optional speed challenges.
- **Difference/art/audience:** dispatch complete mixed-package manifests rather than only match colours; pastel miniature depot; sorting and spatial puzzle players.
- **Business/build:** optional hint ads, depot/cart cosmetics. Low-to-medium effort; strong level/objective/save reuse, little character-controller reuse. Risks: puzzle authoring and limited long-term depth. Symbols must accompany colour cues.

### 4. Rain Rescue Routes — environmental puzzle

- **Play:** rotate channels and open sluices to move rainwater into planters while protecting homes. Every few seconds redirect a stream; wet soil blooms immediately.
- **Progress:** individual rooftop-storm puzzles; unlock roof gardens and new channel tools. Difficulty adds elevation, reservoirs and simultaneous destinations.
- **Difference/art/audience:** water is both a hazard and a resource; stylized rooftop dioramas; relaxed puzzle players.
- **Business/build:** optional hint ads and garden themes; medium effort. Reuse configured levels, goals, rewards and unlocks. Risks: water simulation cost and unclear flow. Use a deterministic channel graph and authored stream visuals, not fluid physics.

### 5. Rooftop Relay — route and delivery race

- **Play:** steer a courier across short rooftops, choose shortcuts and hand off fragile parcels. Every few seconds turn, balance or jump; clean landings preserve an intact-delivery badge.
- **Progress:** 45–75-second authored routes, districts and movement tools. Difficulty adds wind cues, narrower paths and optional risky shortcuts.
- **Difference/art/audience:** parcel fragility changes which route is best; bright architectural playground; casual movement and time-trial players.
- **Business/build:** courier skins, optional retry assistance with ordinary free restart always available. Medium-to-high effort; strong controller/camera/level reuse. Risks: movement polish and touch precision; use forgiving landing zones.

### 6. Nest Weavers — cozy construction

- **Play:** guide a small bird to select twigs and weave a stable nest pattern. Every few seconds collect, place or tighten a strand; a finished ring visibly expands the nest.
- **Progress:** short nest challenges, new habitats and pattern tools. Difficulty adds shape constraints and weather shelter requirements.
- **Difference/art/audience:** weave functional shelters instead of stacking arbitrary points; soft sculpted woodland; cozy craft players.
- **Business/build:** bird/habitat cosmetics and optional pattern hints. Medium effort; collection, recipes, goals and unlock reuse. Risks: weaving input readability and animation workload; author snap points instead of freeform rope simulation.

### 7. Night Market Power — network management

- **Play:** connect safe power lines to stalls and switch circuits between needs. Every few seconds reroute power; lights, grills and music activate visibly.
- **Progress:** compact evening shifts, market layouts and circuit components. Difficulty adds capacity limits and compatible-device constraints.
- **Difference/art/audience:** the same network powers a changing street market; jewel-toned isometric stalls; optimization and light strategy players.
- **Business/build:** stall themes and optional hints; medium effort. Reuse objective, level, economy and progression systems. Risks: visual clutter and becoming an arithmetic exercise; keep the first network tiny.

### 8. Reef Rebuilders — exploration and habitat

- **Play:** guide a drone, collect debris, place coral and connect shelter patches. Every few seconds clean a patch or place habitat; fish return when conditions match.
- **Progress:** small bay-restoration stages, new coral functions and habitat collections. Difficulty adds currents, limited planting spaces and habitat dependencies.
- **Difference/art/audience:** fish behaviour provides feedback on your layout; bright faceted underwater scenes; exploration and restoration players.
- **Business/build:** drone/coral appearance packs and optional completion bonuses. Medium-to-high effort; collection, recipes, objectives and saves reuse. Risks: underwater camera clarity and animal animation costs; no real ecosystem simulation in MVP.

### 9. Echo Foundry — rhythm production

- **Play:** tap presses in an audible sequence to manufacture musical tiles. Every few seconds time an input; accurate presses add a layer to the soundtrack.
- **Progress:** 30–60-second tracks and new instruments; difficulty adds rhythms and alternating machines.
- **Difference/art/audience:** your products assemble a playable musical sculpture; abstract glowing machinery; rhythm and creative players.
- **Business/build:** instrument appearance packs; ads only after tracks. High relative effort; common UI/saves/levels reuse but timing/audio needs its own module. Risks: audio latency, accessibility and music licensing; use original sounds and calibration.

### 10. Liftline Lodge — elevator scheduling

- **Play:** assign a ski lift's small cabins to passengers and cargo, then dispatch. Every few seconds load or prioritize; a completed safe delivery animates the lodge upgrade.
- **Progress:** short transport shifts, mountain stops and cabin attachments. Difficulty adds destination constraints and mixed cargo sizes.
- **Difference/art/audience:** cargo and passengers share a tiny transport network; cozy alpine models; management and scheduling players.
- **Business/build:** cabin/lodge cosmetics and optional shift bonuses. Medium effort; level/objective/economy/save reuse. Risks: queues becoming busywork; no unavoidable paid queue skipping.

### 11. Shadow Garden — light-and-space puzzle

- **Play:** slide sculptural objects so their shadows shelter selected plants and expose others to sunlight. Every few seconds test a placement; correct plants unfold.
- **Progress:** finite garden puzzles, new plant needs and movable light sources. Difficulty adds overlapping shadows and multiple lighting phases.
- **Difference/art/audience:** solve by shaping useful shade, not matching tiles; clean sunlit low-poly gardens; spatial puzzle players.
- **Business/build:** optional hint ads and visual garden sets. Medium effort; level/goal/unlock reuse. Risks: accurate shadow readability and GPU cost; use simplified analytic shadow masks for rules.

### 12. Harbour Tether — tugboat control

- **Play:** steer a small tug, attach a tow line and dock awkward boats. Every few seconds adjust direction or release a tether; a clean docking earns a precision stamp.
- **Progress:** 45–90-second harbour jobs, hull shapes and harbour tools. Difficulty adds current lanes, turning space and fragile cargo.
- **Difference/art/audience:** one-finger steering with a carefully simplified towing model; cheerful chunky harbour; physics and vehicle players.
- **Business/build:** tug skins, optional completion bonus. High relative effort; movement/camera/objectives reuse. Risks: unreliable physics and frustration; constrain the simulation and provide generous docking assist.

### 13. Museum Movers — packing and handling

- **Play:** rotate exhibits to fit a trolley, secure them, then guide the load through a gallery. Every few seconds place or steer; stable deliveries fill a display.
- **Progress:** small move-and-display jobs, new exhibit shapes and museum rooms. Difficulty adds doorways, weight distribution and route choices.
- **Difference/art/audience:** packing decisions change handling on the next route; playful miniature galleries; packing and dexterity players.
- **Business/build:** trolley/gallery cosmetics and optional packing hints. Medium-to-high effort; inventory, controller, objectives and unlock reuse. Risks: combining two mechanics before either feels good; prototype packing first.

### 14. Kite Current — aerial exploration

- **Play:** steer a kite through visible wind ribbons and choose when to reel in. Every few seconds adjust lift or collect a ribbon; a clean arc stitches a sky trail.
- **Progress:** minute-long courses, kite designs and route abilities. Difficulty adds wind changes, altitude gates and safe versus risky paths.
- **Difference/art/audience:** wind-reading and line tension drive route choice; minimal airy landscapes; relaxed racing players.
- **Business/build:** kite/trail cosmetics and optional post-run bonus. Medium-to-high effort; controller/camera/level/reward reuse. Risks: touch feel and ambiguous depth; fixed camera and strong altitude cues.

### 15. Pantry Patchwork — inventory puzzle and crafting

- **Play:** fit differently shaped produce into a small pantry and spend connected groups to complete meal orders. Every few seconds place, rotate or craft; ingredients visibly become plated dishes.
- **Progress:** finite pantry challenges, recipe books and container shapes. Difficulty adds linked ingredients and limited rearrangements.
- **Difference/art/audience:** recipe consumption reshapes the packing puzzle; tactile miniature food; inventory and food-puzzle players.
- **Business/build:** pantry themes, optional hints and transparent extra-challenge access. Low-to-medium effort; recipes, inventory, objectives, economy and saves reuse. Risks: puzzle balance and looking generic; prove the packing/consumption interaction.

## 5. Comparison and shortlist

These are **subjective pre-test scores**, not market predictions. All scores run from 1 (weak) to 5 (strong). “Cost” means affordability, and “Tech” means ease of implementation, so higher is better throughout. No measured retention or monetization exists yet.

| Concept | Commercial | Originality | Satisfaction | Replay | Retention | Monetization | Cost | Tech | Reuse | Total /45 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Scrap to Skyline | 4 | 3 | 5 | 4 | 4 | 4 | 4 | 4 | 5 | 37 |
| Slice & Serve Circuit | 4 | 3 | 5 | 4 | 4 | 4 | 4 | 4 | 4 | 36 |
| Parcel Switchyard | 4 | 3 | 4 | 4 | 4 | 3 | 5 | 5 | 4 | 36 |
| Rain Rescue Routes | 3 | 4 | 5 | 4 | 4 | 3 | 4 | 3 | 4 | 34 |
| Rooftop Relay | 4 | 3 | 5 | 5 | 4 | 4 | 3 | 3 | 4 | 35 |
| Nest Weavers | 3 | 4 | 4 | 3 | 3 | 3 | 3 | 3 | 4 | 30 |
| Night Market Power | 3 | 4 | 4 | 4 | 4 | 3 | 3 | 3 | 4 | 32 |
| Reef Rebuilders | 3 | 3 | 5 | 4 | 4 | 4 | 2 | 3 | 4 | 32 |
| Echo Foundry | 3 | 4 | 5 | 4 | 4 | 3 | 2 | 2 | 3 | 30 |
| Liftline Lodge | 3 | 4 | 4 | 4 | 4 | 3 | 3 | 4 | 4 | 33 |
| Shadow Garden | 3 | 4 | 5 | 4 | 3 | 3 | 4 | 3 | 3 | 32 |
| Harbour Tether | 3 | 3 | 5 | 5 | 4 | 3 | 2 | 2 | 4 | 31 |
| Museum Movers | 3 | 4 | 5 | 4 | 4 | 3 | 3 | 3 | 4 | 33 |
| Kite Current | 3 | 4 | 5 | 5 | 3 | 3 | 3 | 2 | 4 | 32 |
| Pantry Patchwork | 4 | 3 | 4 | 4 | 4 | 3 | 5 | 4 | 3 | 34 |

Unweighted totals prevent hidden precision from arbitrary weighting. The shortlist is not determined by total alone: Rain Rescue is included for its transformation hook; Rooftop Relay for movement replayability. Pantry Patchwork remains a lower-cost backup, but exercises fewer of the desired 3D reusable systems.

### Why the top three

**1. Scrap to Skyline: best studio foundation.** The action reads without much text, collection and spending are physical, and one small scene can show persistent achievement. It exercises more reusable modules than a pure puzzle: movement, camera, inventory, recipe objectives, rewards, upgrades, saves and configurable jobs. It avoids the crowd simulation and weapon balancing of the shooter references. Its weakness is content cost: endless distinct buildings would overwhelm a first game. Use three modular repairs and test whether choosing material routes adds enough agency.

**2. Slice & Serve Circuit: strongest food feedback.** The pizza reference suggests a readable, appealing transformation from ingredients to completed food. Stations naturally introduce new decisions, and short order sequences offer replay. It needs fewer environments than a full restaurant tycoon. However, cooking is familiar territory; routing must be its clear identity. Its business score is not a claim that food games automatically monetize better.

**3. Parcel Switchyard: cheapest learning experiment.** It can begin with deterministic movement on paths, very few characters and no free physics. Puzzles provide visible mastery and straightforward level completion. It is the fallback if first-playable cost dominates. Its limitation for our studio goal is that it validates puzzle systems more strongly than a reusable character-driven 3D foundation.

My recommendation remains provisional. None is selected for production before your approval.

## 6. Smallest useful test of Scrap to Skyline

This is a scope proposal for approval, not a full GDD or approved technical architecture.

- One portrait-oriented scene, fixed angled camera, one-finger movement, one cart.
- Two materials with both shape and colour cues; capacity of 12 pieces.
- Three authored build jobs: bench, awning, rooftop garden pavilion.
- One decision: collect the material needed now or use capacity for the next job; one completed structure opens a useful shortcut.
- First job can teach one material before mixed recipes appear. No forced timer or unavoidable failure in onboarding.
- A few reusable particle bursts and tactile sounds, settings to disable sound/haptics, local progress save.
- First prototype contains no paid purchases, live ads, multiplayer, open world, offline-income system or complex AI. Instrument key actions locally so we can evaluate the loop.

Proposed first-session reward pacing:

| Time | Player experience | What we want to learn |
|---|---|---|
| 0–30 seconds | Move immediately, collect one material, deliver and finish a small bench | Can they understand the action without verbal coaching? |
| By 2 minutes | See a new recipe and make a material/route choice | Are they deciding, or only following an arrow? |
| By 5 minutes | Complete several short jobs and choose a cosmetic detail | Does the world feel meaningfully changed? |
| By 15 minutes, if they choose to continue | First small area completed; a new interaction introduced | Does interest survive beyond the first reveal? |
| First major milestone | New area or functional route tool, with a clear stopping point | Is the next activity attractive without pressure to continue? |

Prototype effort planning assumption: roughly **40–80 focused developer hours** for the tiny first playable, before polished production, store setup or monetization. A Unity beginner may need substantially longer. At 2–3 hours per day, that is roughly 3–6 weeks if working every day; this is not a launch promise or a contractor quote. We should re-estimate after the first control prototype.

## 7. Revenue model: transparent illustrative arithmetic

The following values are **invented planning scenarios**, not current eCPM benchmarks or earnings forecasts for India. Country mix, format, consent status, seasonality and traffic quality can change results substantially. All three cases deliberately use the same 1,000 average DAU to isolate monetization assumptions.

| Assumption | Conservative | Moderate | Optimistic |
|---|---:|---:|---:|
| Average DAU | 1,000 | 1,000 | 1,000 |
| Ad requests per active user/day | 2 | 4 | 6 |
| Simplified served/request ratio | 50% | 75% | 83.33% |
| Monetized impressions per active user/day | 1 | 3 | 5 |
| Assumed blended realized eCPM | ₹30 | ₹80 | ₹150 |
| Ad ARPDAU | ₹0.03 | ₹0.24 | ₹0.75 |
| 30-day ad revenue | ₹900 | ₹7,200 | ₹22,500 |

Formula: revenue = average DAU × 30 × monetized impressions per active user/day × realized eCPM / 1,000. The optimistic row uses 5 impressions exactly; its displayed percentage is rounded. Use revenue credited to the publisher rather than advertiser spend; do not deduct network shares twice. Taxes, labour, acquisition and other operating expenses are not deducted, and IAP revenue is assumed zero. Ad requests are opportunities actually initiated; optional offers not accepted are not requests. Rewarded completion must be tracked separately; not every served impression implies an earned reward.

**Profitability example:** suppose a player is active on eight days over their lifetime, and earns the moderate ₹0.24 per active day. Simplified ad LTV = ₹1.92. Buying that player for a hypothetical ₹5 loses ₹3.08 before operating costs. Downloads can increase losses. Proper cohort LTV sums each day's expected revenue, accounts for retention and cohort mix, and includes net IAP if any.

With a hypothetical ₹10,000 monthly operating budget and no paid acquisition, the moderate case requires about **1,389 average DAU** merely to cover that budget: 10,000 / (30 × 0.24), rounded up. The required DAU is much higher when salaries or acquisition are included. Neither DAU nor MAU can be inferred from cumulative downloads, and MAU cannot be inferred from DAU without return-frequency data.

Proposed monetization sequence: test fun first; then test clearly optional end-stage reward ads with a visible base reward and an equally easy continue button; then evaluate sparse between-stage interstitials. No banners in the action area. Cosmetic purchases may come later if players value customization. No paid solution to deliberately unfair stages. Initial frequency hypotheses: no forced ads in the first session, then at most one interstitial after three completed jobs and at least three minutes since the last full-screen ad; tune using retention and revenue together. These are product choices, not statements of platform minimums.

Ad network/mediation selection, current SDK requirements, eligibility, privacy implementation and pricing comparisons belong in the approved technical/monetization phase. No SDK or subscription is selected here. Target countries and audience age must be decided before implementation.

## 8. Reusable framework direction

Proposed separation:

| Layer | Reusable responsibility | Scrap-specific content |
|---|---|---|
| Core loop | State transitions, session start/end, pause/restart | Restoration-job win condition |
| Movement and camera | Input adapter, movement interface, camera modes | Cart tuning and yard bounds |
| Interaction | Collect, inventory, deposit, objective interfaces | Metal/wood recipes and build pads |
| Content | Level loading, configuration validation, difficulty configuration | Yard layout, repair recipes and shortcut unlocks |
| Progression | Reward transactions, upgrades, unlocks, missions | Cart cosmetics, neighbourhood milestones |
| Persistence | Versioned local save, recovery, settings | Completed repairs and chosen decorations |
| Presentation | UI flow, pooled effects, audio and accessibility settings | Models, materials, sounds and theme UI |
| Services | Analytics interface, ad adapter, optional IAP adapter, error handling | Placement IDs, product catalog and game event properties |
| Performance | Pooling and runtime budget monitoring | Per-scene asset budgets |

Use Unity/C# as requested once approved, but verify the supported version and dependencies before setup. Begin with interfaces at real boundaries, not an enormous generic engine. Parcel routing and cooking station logic will need their own gameplay modules; a new theme is not enough to produce a distinct second game.

Google Play prohibits repetitive content with highly similar functionality, content and experience [S7]. Apple's guideline 4.3 also addresses spam and indistinguishable apps [S8]. Reuse code privately while giving each release different gameplay decisions, content and value. Google's ad rules prohibit unexpected disruptive interstitial placements [S9]. Complete audience/privacy/ad-network requirements must be checked again at integration and submission.

## 9. Validation and next decision

1. **Approve a candidate and bounded scope.** Output: full GDD draft, architecture proposal and prioritized backlog. Architecture approval precedes Unity setup under your supplied instructions.
2. **First playable after approval.** Test with 10–20 people outside the development process. Observe whether they understand, choose and replay; do not treat such a small group as a retention benchmark.
3. **Internal decision thresholds, not industry standards:** at least 8 of 10 observed testers complete the first job without spoken coaching; at least 6 voluntarily choose another job when stopping is easy. If they do not, change the loop before polishing.
4. **Closed cohort testing:** collect enough consenting independent users to estimate D1/D7/D30 retention with uncertainty. A few hundred installs is a directional start, not precision, especially for D30. Proposed provisional goals are D1 ≥30%, D7 ≥10%, D30 ≥3%; revise for cohort, genre and acquisition source rather than treating them as universal launch rules.
5. **Business gate:** measure ad ARPDAU and cohort net LTV; compare with measured CPI and cost. Do not spend to scale while economics are unresolved. Qualitative enjoyment alone is insufficient for commercial approval.

Analytics specification to carry into design: first launch, tutorial completed, session start/end, level start/completed/failed, material collected, deposit made, reward claimed, upgrade purchased, feature unlocked, ad offer/accepted/requested/shown/completed/failed, impression revenue, and errors. Reward grants must be idempotent so retries cannot duplicate rewards. Record level/config version and acquisition cohort; avoid unnecessary personal information.

Dashboard: unique DAU/MAU; sessions and duration; first-job completion; voluntary replay; D1/D7/D30 exact-day retention by acquisition cohort; progression stalls; ad opt-in and completion; requests, fill and shown impressions; realized eCPM; ad/IAP ARPDAU; cohort LTV; measured CPI; crashes and frame-time percentiles on real low/mid-range phones. Choose explicit session/retention definitions before comparing versions.

Later milestone acceptance includes persistence after restart, no double rewards, offline core gameplay, predictable ad failure behaviour, an ordinary route through all stages without purchases, and performance on selected physical devices. Initial target is stable 30 fps on the chosen lower-end test phone; polygon/draw-call/memory caps should be set from profiling that device rather than invented now.

Documentation plan after approval: PROJECT_MASTER.md, GAME_DESIGN_DOCUMENT.md, CURRENT_STATUS.md, TECHNICAL_ARCHITECTURE.md, DEVELOPMENT_ROADMAP.md, REUSABLE_FRAMEWORK.md, GAME_THEME_CONFIGURATION.md, MONETIZATION_PLAN.md, TESTING_GUIDE.md, CODING_RULES.md and NEXT_SESSION_PROMPT.md. Proposed source-control policy: stable main, short feature branches, review and relevant checks before merge, milestone tags, separate theme data from core. No repository, architecture or stack subscriptions have been committed.

**Approval requested:** proceed with Scrap to Skyline's small collect–choose–build prototype direction, or select one of the alternatives. Your original prompt reserves the complete GDD and implementation for after this decision.

## Sources

S1. Sensor Tower, State of Gaming 2026 release, February 2026: https://sensortower.com/press/press-release-sensor-tower-state-of-gaming-gaming-drove-52-billion-downloads-82b-iap-revenue-on-mobile-and-12b-premium-revenue-on-steam

S2. Sensor Tower, H1 2026 Digital Gaming Market Index, July 2026: https://sensortower.com/blog/h1-2026-digital-gaming-market-index

S3. Supersonic, historical Bridge Race developer case study: https://supersonic.com/learn/case-studies/bridge-race/

S4. Bridge Race, Google Play listing and displayed reviews: https://play.google.com/store/apps/details?hl=en-US&id=com.Garawell.BridgeRace

S5. My Perfect Hotel, Google Play listing and displayed reviews: https://play.google.com/store/apps/details?hl=en_US&id=com.master.hotelmaster

S6. Real War: Survival Game / Zombie War: Real Survival, India App Store listing and displayed reviews: https://apps.apple.com/in/app/real-war-survival-game/id6772532581

S7. Google Play Developer Programme Policy, repetitive content: https://support.google.com/googleplay/android-developer/answer/18258653?hl=en-GB_ie&rd=4

S8. Apple App Review Guidelines, section 4.3: https://developer.apple.com/app-store/review/guidelines/

S9. Google Play Ads policy: https://support.google.com/googleplay/android-developer/answer/9857753

Research limits: public descriptions, publisher case studies, industry estimates and storefront review samples; no hands-on competitor sessions, private revenue data, exhaustive similarity search, live ad-auction test or player study. The generated concept board illustrates directions and does not validate gameplay, revenue or performance.
