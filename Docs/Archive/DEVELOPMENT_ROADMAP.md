# Scrap to Skyline — Development roadmap

Version 0.2 · 3 November 2026 · Phase 4 complete for review; approval pending

## 1. Authority, scope and current position

This expands the existing v0.1 `DEVELOPMENT_ROADMAP.md` from `Scrap_to_Skyline_Design_v1.zip`. This root file is the working roadmap; the ZIP remains the unchanged historical delivery. It preserves M0–M10, the architecture's M1a–M4b subdivisions, effort allocations and acceptance gates. It is not a second competing roadmap or a replacement GDD.

The owner's Phase 4 instruction confirms the approved game concept, technical architecture and Unity structure. That latest instruction supersedes older pending-approval wording for those baselines. `PROJECT_STATUS.md` remains the dated migration-review snapshot. The approved technical reference is root `TECHNICAL_ARCHITECTURE.md` v0.2, not the archive's v0.1 save design.

**Only Phase 4 is delivered here.** Phases 5–8 remain pending and each needs its own completion and approval. No Unity project, code, repository, installation, asset acquisition, build or gameplay test has been performed. Approval of this roadmap permits continuing the planning workflow; implementation requires a later explicit instruction after the planning gates.

### Source map

| Source | Sections used / responsibility |
|---|---|
| Archive `GAME_DESIGN_DOCUMENT.md` v0.1 | Gameplay loop; first yard/jobs; controls; progression; rewards; feature priorities; success and limits |
| Root `TECHNICAL_ARCHITECTURE.md` v0.2 | Scope mapping; assembly boundaries; folder map; scene lifecycle; interaction ordering; two-slot persistence; asset inventory; performance; small implementation steps; test matrix; risks |
| Root `PROJECT_SETUP_BLUEPRINT.md` v0.1 | Repository placement; ownership/naming; assembly graph; Android settings/packages; setup checklist |
| Archive `DEVELOPMENT_ROADMAP.md` v0.1 | M0–M10 sequence, effort ranges and exit rules |
| Archive `TESTING_GUIDE.md`, `CODING_RULES.md` | Invariant, recovery and device evidence standards; implementation discipline |
| Archive `REUSABLE_FRAMEWORK.md`, `GAME_THEME_CONFIGURATION.md`, `MONETIZATION_PLAN.md` | Shared ownership, stable IDs/tuning and later economy/service gates |

No engine API signatures or package versions are invented here. Before future implementation, read official documentation for the pinned versions and cite the actual supported APIs in the task handoff. Current Play/SDK obligations must be verified at the relevant integration/release milestone; this roadmap does not assert current policy numbers.

### Preserved boundaries

- P0: one portrait Android yard, capacity 12, wood/metal, return pad, bench 6 wood, awning 8 wood + 4 metal, pavilion 8 wood + 12 metal, awning shortcut, saves/settings, local events, replay and milestone accent. No currency shop or live services.
- P1 follows gameplay evidence: limited authored variations, polished presentation, configured coin/cosmetic economy and optional test services. Existing economy values remain in the GDD; no new balancing decision is made here.
- Functional upgrades, missions/achievements, new districts/mechanics, iOS and cloud remain separate later scope. The architecture's early mention of P1 upgrade configuration does not authorize implementing upgrades; use its explicit P2 scope mapping and the GDD's deferred scope.
- Shared Studio assemblies depend toward plain Core; none reference ScrapToSkyline. Game configuration/presentation remains game-owned. No speculative universal framework, extra controller family or distributable package.

## 2. Stages and implementation order

Planning phases 4–8 are document approvals. Product stages below are future implementation checkpoints; P0/P1/P2 retain the GDD's priority meanings.

| Stage | Milestones | Result | Exit decision |
|---|---|---|---|
| Preparation | M0 | Approved baselines and remaining planning, then explicit implementation authorization and environment readiness | Owner authorizes setup; no implementation before this gate |
| Prototype | M1a–M2b | Real-device movement plus one durable bench loop using greybox assets | Controls, inventory and storage approach proven on Android |
| MVP / P0 first playable | M3a–M4b | Complete three-job offline yard, replay, accent, settings, local events and QA evidence | P0 gates pass; ready for observed testing |
| Alpha | M5–M6 | Observed loop validation and a limited polished vertical slice | Understanding/continuation evidence supports further investment; no critical regressions |
| Beta | M7–M8 | Approved economy/test services and instrumented closed-cohort build | Mature cohort evidence, safe service failure behaviour and release/business decision |
| Release | M9 | Reviewable signed release candidate and authorized publication | Owner approves release; applicable store checks pass |
| Post-launch | M10 | Budgeted monitoring and evidence-led updates | Continue, revise or stop based on observed results |

Dependency chain: **M0 → M1a → M1b → M2a → M2b → M3a → M3b → M4a → M4b → M5 → M6 → M7 → M8 → M9 → M10.** Failed gates return to the smallest responsible earlier task. Stage labels do not waive acceptance requirements.

Within each milestone, numbered tasks run in order unless the dependency column permits otherwise. Every milestone requires its predecessor's accepted output. Presentation production may be prepared alongside stable gameplay only after Phase 5 and implementation authorization; do not use parallel work to bypass gameplay gates. Recruitment/device scheduling may overlap development once separately authorized. Never let multiple agents edit the same scene or shared asset without coordination.

## 3. Estimation and ownership

Effort is **total focused developer time**, including implementation, review and the task's normal verification. It assumes one developer comfortable with Unity/C#, existing tools, a tiny authored scope and available phones. AI assistance is already a working aid, not a promised speed multiplier. These are provisional allocations, not delivery promises.

Complexity: **L** = contained and well understood; **M** = several interacting systems or device checks; **H** = persistence, lifecycle, provider or uncertain product integration. Task ranges sum to their milestone ranges; do not add the parent range again.

AI suitability: **C** = bounded code/tests suitable for AI after authorization; **D** = AI can draft documents, fixtures or analysis; **H** = developer/owner/device/player judgment is essential. Combined labels mean assistance is useful but cannot supply acceptance evidence alone. Developer owns correctness and builds; owner owns scope, business and release decisions; independent testers provide observation evidence.

| Allocation | Base effort | Scheduling implication |
|---|---:|---|
| M1–M4 / P0 | 40–80h | Preserves the approved estimate; re-estimate after M1b and M2b |
| M5 | 8–16h | Recruitment and failed-gate retests additional |
| M6 | 24–60h | Limited art slice; revise after Phase 5 asset planning |
| M7 | 16–40h | One provider, limited service scope; accounts/consent issues additional |
| M8 | 8–20h | Analysis effort plus at least 30 days after relevant installs for D30 observation |
| M9 | 12–30h | Candidate preparation; external review/account waits additional |
| Total M1–M9 | 108–246h | Excludes M0 readiness, external waits, major redesign and M10 |
| Planning contingency | 25–40% above base | Budget scenario: about 50–112h for P0; 135–345h through release preparation |

At 2–3 focused hours on five days per week (10–15h/week), buffered P0 is roughly **4–12 working weeks**; all buffered M1–M9 effort is roughly **9–35 working weeks**, before unoverlapped external delays. These are capacity calculations, not dated commitments. The earlier 3–6-week P0 illustration assumed daily work and excluded this buffer/setup.

Reserve a provisional **6–20h separately for environment/tool readiness** if installation or configuration is needed later; actual availability is unknown. This does not authorize installing anything now. Beginner learning, unfamiliar Blender production, major gameplay revisions, policy remediation and repeated failed gates require separate estimates, not absorption into the 40–80h claim. Capture actual hours and forecast remaining work after each gate. The contingency is one reserve across risks, not an allowance to add every risk estimate automatically.

## 4. Task backlog and measurable completion

### M0 — Readiness and authorization

Complexity M; document approvals already completed are not repeated. Readiness work is outside M1–M4.

| ID | Small task | Dependency | Completion evidence | AI |
|---|---|---|---|---|
| M0.1 | Record current design/architecture/structure confirmation and review this roadmap | Owner's latest instruction | Baselines identified above; Phase 4 approval recorded when actually received | D/H |
| M0.2 | Complete and seek approval for planning Phases 5, 6, 7 and 8 individually | M0.1 / Phase 4 approval; then each preceding approval | Each phase delivered once in its appropriate existing subject document, reviewed before the next starts | D/H |
| M0.3 | Obtain implementation instruction; establish available computer, tool/license eligibility, phone access and owner-selected test app identity | M0.2 plus explicit authorization | Recorded go/no-go, environment facts and two intended test devices; no invented identifiers | H |
| M0.4 | Verify compatible editor/package documentation and actual readiness | M0.3 | Exact proposed versions/toolchain checked; missing tools/time reported; installation only when authorized | D/H |

Gate: confirmed baselines, remaining plans approved, implementation authorized and a viable build/test path. If the environment cannot run Unity/Android, record that limitation and reproducible manual steps; source files alone cannot satisfy later device gates.

### M1a — Minimal project and Android smoke build

Complexity M · 3–6h · Source: setup blueprint §§1–7, 9; architecture assembly boundaries and scene lifecycle.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M1a.1 | Pin editor/packages; create root project and only required assemblies/folders | M0 | 1–2 | Clean import/compile; Core has no engine/game references; package lock and editor version recorded | C/H |
| M1a.2 | Configure minimal Bootstrap/Yard_001, Android profiles, input/URP/layers; initialize local Git with approved exclusions | M1a.1 | 1–2 | One persistent root; scene loads; .meta files retained; caches/secrets excluded; no vendor SDK | C/H |
| M1a.3 | Build and install a plain development smoke APK | M1a.2 | 1–2 | Actual IL2CPP/ARM64 APK cold-starts on a named phone; build/config/version evidence saved | H |

Gate: plain Android build works before gameplay grows. No remote creation/push is implied.

### M1b — Movement, camera and cart footprint

Complexity M · 5–10h · Source: GDD controls/camera; architecture interaction ordering; setup §5.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M1b.1 | Pointer ownership, floating joystick and editor drag | M1a | 1–2 | UI touches never move cart; release/multitouch ownership behave; new touch required after focus loss | C/H |
| M1b.2 | Kinematic movement and combined cart collision | M1b.1 | 2–4 | Full footprint traverses authored corners/paths without leaving bounds or getting stuck; no physical trailer | C/H |
| M1b.3 | Orthographic follow, safe framing and back/focus handling; test phone build | M1b.2 | 2–4 | Screen-up input moves visually up; fixed rotation/zoom; background/resume/back cases pass without stuck input | C/H |

Gate: developer checks the planned input/lifecycle cases and records real-device control observations. Re-estimate P0 from actual setup/control effort. Route-affecting changes need approval.

### M2a — Inventory, supplies, collection and return

Complexity M · 5–9h · Source: GDD materials/recovery; architecture inventory/query/pool contracts and configuration schemas.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M2a.1 | Plain inventory model, stable material definitions and invariants | M1b | 1–2 | Counts nonnegative; capacity never exceeds 12; invalid commands rejected in meaningful state tests | C |
| M2a.2 | Query scanner, pickup token reservation, supply pool and stack presentation | M2a.1 | 2–4 | Duplicate pickup accepted once; at 11/12 simultaneous candidates add at most one; saturation reported; visual stack is not authority | C/H |
| M2a.3 | Return pad, replenishment and full-cart feedback | M2a.2 | 2–3 | Unusable full load can be returned free; supplies remain reachable; no currency from pickup/return; feedback rate-limited | C/H |

Gate: no resource/capacity softlock in the blockout, with domain and device interaction evidence.

### M2b — First durable bench loop

Complexity H · 7–13h · Source: root architecture persistence/storage/interaction contracts and race-test matrix. Build a minimal test completion view here; final UI follows M3b.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M2b.1 | Bench objective, pad occupancy/dwell and bounded deposit cadence | M2a | 2–4 | Exactly 6 wood completes bench; wrong/excess items remain; pad exit cancels unstarted transfers | C/H |
| M2b.2 | Two-slot DTO storage, checksum/revision validation and serialized writer | M2b.1 | 2–4 | Highest valid compatible revision loads; interrupted inactive write preserves prior slot; failed write cannot publish success | C/H |
| M2b.3 | Atomic completion/claim and separate Continue; checkpoint ordering and minimal recovery | M2b.2 | 2–3 | Pending deposit cannot overwrite newer state; repeated Continue grants/transitions once; unsupported schema preserved | C/H |
| M2b.4 | Fault injection and Android process-kill bench runs | M2b.3 | 1–2 | Cases before/during/after commit recorded; displayed committed delivery survives tested process termination; recent pickup rollback documented | C/H |

Gate: one playable, durable bench; domain/storage/race/device cases pass. Resolve disk-cadence viability here. Re-estimate remaining P0; do not silently weaken persistence for speed.

### M3a — Complete job sequence and shortcut

Complexity M · 5–10h · Source: GDD first yard/jobs; theme configuration layout rules; architecture JobDirector and presenters.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M3a.1 | Ordered jobs, prerequisites and recipe configuration | M2b | 1–2 | Only active pad accepts delivery; bench → awning → pavilion; invalid IDs/config fail clearly | C |
| M3a.2 | Awning, gate and pavilion greybox stages | M3a.1 | 2–4 | 8+4 and 8+12 recipes exact; pavilion requires at least two 12-capacity loads; gate collider changes when visually clear | C/H |
| M3a.3 | Reload poses and complete-yard reachability checks | M3a.2 | 2–4 | Restart after awning opens shortcut without re-grant; gate route measured shorter than closed route; full cart reaches supplies/return/pads | C/H |

Gate: entire ordered yard completable offline; progress and gate presentation agree after reload.

### M3b — Completion, replay, accent, HUD and settings

Complexity H · 7–14h · Source: GDD UI/progression; architecture UI/progression/lifecycle contracts.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M3b.1 | Completion overlays, confirmed Continue and confirmed replay | M3a | 2–4 | Persisted completion phase resumes; replay creates new run ID; stale run and duplicate taps rejected | C/H |
| M3b.2 | First-clear/milestone accent entitlement and picker | M3b.1 | 2–4 | First yard unlocks accent once; selected owned accent survives restart/replay; invalid selection falls back safely | C/H |
| M3b.3 | HUD/labels, safe areas, pause/settings/back and recovery UI | M3b.2 | 2–4 | Remaining recipe and capacity displayed unambiguously; settings persist separately; retry/backup/reset paths explicit; no stuck overlay/input | C/H |
| M3b.4 | Theme-neutral objective fixture and integration checks | M3b.3 | 1–2 | Shared assemblies load a non-restoration test objective without game reference; replay preserves settings/unlocks; no duplicate subscriptions/root | C |

Gate: all user-facing P0 flows work across replay/restart; no shop or ads appear.

### M4a — Basic feedback, local events and validation

Complexity M · 3–7h · Source: GDD sound/accessibility; architecture audio/analytics and validators. Use only authorized original/licensed assets; full production planning belongs to Phase 5.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M4a.1 | Minimal pooled sound/effects and sound/music/haptics/reduced-effects bindings | M3b | 1–2 | Distinct material cues, bounded effects, settings applied; muted/reduced-effects play remains understandable | C/H |
| M4a.2 | Bounded local JSONL events and NoAds adapter | M4a.1 | 1–3 | Sample event trace matches commands/commits; unique run/job IDs present; rotation bounded; logger failure cannot block progress; no network SDK | C |
| M4a.3 | Configuration/scene validators and final assembly-pose checks | M4a.2 | 1–2 | Missing IDs/references/ambiguous pads detected; interrupted effects restore final pose; animations cannot grant rewards | C/H |

Gate: feedback and diagnostic evidence support observation without live monetization or external analytics.

### M4b — P0 device QA, optimization and MVP sign-off

Complexity H · 5–11h · Source: architecture test matrix/performance; testing guide device protocol. Phase 6 will own detailed procedures.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M4b.1 | Domain, storage, race and lifecycle regression pass | M4a | 1–2 | Required cases pass; low storage, corrupt/both-invalid/too-new saves, pad-exit in-flight transfer and repeated taps covered | C/H |
| M4b.2 | Two-phone stress/profile, UI/audio and offline compatibility run | M4b.1 | 2–5 | Named lower-end 3–4GB ARM64 and mid-range phones; 10-minute warmed replay and 20-minute thermal run; results against budgets recorded | D/H |
| M4b.3 | Fix blockers, rerun affected cases and publish internal P0 evidence bundle | M4b.2 | 2–4 | Zero open blocker/critical defects; actual APK/build hash, results, device matrix, remaining minor issues and limitations linked | C/H |

Gate: complete three-job Android loop, no duplicate claims/data-loss failures, acceptable controls and measured performance. Initial architecture targets: 30 fps, p95 active-play frame time ≤33.3ms, Android PSS <300MB, compressed prototype APK <100MB, first interactive yard <5s on selected phone; scene aims ≤100 draw calls/100k triangles and ≤80 active scrap entities. These remain targets until measured. Misses require a recorded fix or explicit owner-accepted exception, never a hidden scope change. This gate yields the MVP/P0 first playable, not a store-ready release.

### M5 — Observed gameplay validation

Complexity M · 8–16h plus recruitment/retests · Source: roadmap validation gate; GDD success; testing guide observed study.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M5.1 | Prepare neutral observation sheet and recruit 10–20 independent testers | M4b; participant authorization/access | 2–4 | Common prompt, consent appropriate to study, recruitment/prior familiarity recorded; stopping is easy | D/H |
| M5.2 | Observe movement, first bench, full-cart recovery, route choice and voluntary continuation | M5.1 | 3–6 | Per-participant observations/times and stop reasons collected without spoken coaching | D/H |
| M5.3 | Analyze failures, estimate targeted revisions and recommend go/revise/stop | M5.2 | 3–6 | Report denominators; internal targets 8/10 unaided bench and 6/10 voluntary next job; misses explained and revised version retested before advancing | D/H |

Gate: credible comprehension and voluntary continuation evidence, with owner decision on misses. Ten-person results never establish population retention. Major revisions/recruitment delays are outside the base allocation.

### M6 — Limited polished Alpha slice

Complexity H · 24–60h · Source: GDD P1; architecture required asset/source decisions; reusable framework; approved Phase 5 plan when available.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M6.1 | Lock the limited production slice and validate one art/rig import sample | M5 positive/revised retest; Phase 5 approved | 3–6 | Owner accepts exact asset/layout scope; scale, pivots, rig, URP and provenance verified before bulk work | D/H |
| M6.2 | Replace greyboxes with prioritized worker/cart/build/environment assets and assembly stages | M6.1 | 8–22 | Approved inventory for this slice integrated; source/license register complete for imports; final poses and cart footprint remain correct | D/H |
| M6.3 | Refine UI/audio/VFX/accessibility and limited approved authored variation | M6.2 | 6–16 | Coherent readable presentation; any selected variation introduces route choice and remains completable; no new mechanic/upgrade | C/H |
| M6.4 | Repeat player/compatibility/performance checks and resolve regressions | M6.3 | 7–16 | M4b critical gates still pass on real assets; no open blocker/critical; versioned Alpha build and findings | C/H |

Gate: a small polished slice validates production cost without expanding into a city. Asset estimates remain low-confidence until Phase 5 and the sample import. Scope exceeding the allocation needs re-estimation and approval.

### M7 — Beta economy, test services and telemetry

Complexity H · 16–40h plus accounts/provider waits · Source: existing monetization/GDD P1 rules; architecture wallet/claim/adapter contracts; approved Phase 7 plan when available. This schedules that plan, not its execution now.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M7.1 | Resolve audience/markets/data decisions; select one compatible provider and integration specification | M6; Phase 7 approval; necessary account authorization | 3–6 | Current official SDK/policy docs reviewed; data/consent and event definitions accepted; no unsupported API guesses | D/H |
| M7.2 | Configured integer wallet, first-clear/replay grants and cosmetic shop | M7.1 | 4–10 | Existing GDD values preserved; first/replay mutually exclusive; debit+ownership atomic; repeat owned purchase/stale command rejected | C/H |
| M7.3 | Isolated test-ad adapter, optional reward flow and consent/failure handling | M7.2 | 5–14 | Only official test ads/devices; no-fill/error/offline/close/duplicate/late callback cases pass; base reward/Continue independent | C/H |
| M7.4 | External cohort/event export validation and regression build | M7.3 | 4–10 | Agreed retention timezone/session rules implemented; sample raw events reconcile with dashboard; consent/data paths and real-device profile verified | C/H |

Gate: instrumented closed-test candidate, no intrusive monetization or dependency on ads to progress. Any later interstitial experiment needs the approved Phase 7 placement plan; no interstitial is assumed mandatory for Beta or release. Live ads/public data collection require their applicable authorization/readiness; IAP remains separate, unapproved scope.

### M8 — Closed Beta cohort and release decision

Complexity H · 8–20h analysis plus recruitment, observation and remediation · Source: existing roadmap M8 and monetization business gates; approved Phases 6–8 plans when available.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M8.1 | Prepare approved test track, participant instructions, cohort labels and staged recruitment | M7; audience/privacy/distribution readiness | 2–4 | Eligible consenting participants; install/build/config/acquisition labels usable; current account testing obligations checked before distribution | D/H |
| M8.2 | Monitor faults/progression and audit cohort data during observation | M8.1 | 2–6 | Critical reports triaged; event completeness checked; material version changes separated into cohorts; fixes individually estimated | D/H |
| M8.3 | Analyze mature D1/D7/D30, engagement, economy and business evidence | M8.2; relevant cohort days elapsed | 4–10 | Denominators/maturity/uncertainty reported; no D30 claimed for immature installs; owner receives release/revise/stop recommendation | D/H |

Gate: viable gameplay/reliability evidence and explicit owner decision. Preserve provisional internal retention hypotheses D1 ≥30%, D7 ≥10%, D30 ≥3%; these are not universal launch rules. Report DAU, active duration, first-job funnel, voluntary continuation, crashes/performance and permitted revenue metrics. If no authorized live monetization/acquisition sample exists, ARPDAU/LTV/CPI economics remain unvalidated; test-ad values cannot substitute. Any release with unresolved economics requires an explicit bounded learning decision and cannot authorize paid scale. Recruiting a directional sample can take weeks; rolling recruits extend the D30 window. Do not confuse this research gate with Play's separately verified account testing requirements.

### M9 — Release candidate and publishing gate

Complexity H · 12–30h plus external reviews · Source: existing roadmap M9 and approved Phase 8 checklist when available. This is milestone scheduling; the full publishing plan is a later phase.

| ID | Task / deliverable | Depends on | Hours | Measurable acceptance | AI |
|---|---|---|---:|---|---|
| M9.1 | Finalize owner-controlled identity/signing and current release obligations | M8 decision; Phase 8 approval | 3–7 | Identifier/version/keys ownership recorded without secrets; licenses/name/privacy/content/data/store obligations checked | D/H |
| M9.2 | Produce listing materials from the accepted build | M9.1 | 3–8 | Owner reviews icon, actual-game screenshots and accurate description; no misleading assets or gameplay claims | D/H |
| M9.3 | Signed release-like candidate, upgrade/save and final device regression | M9.2 | 3–8 | Required device matrix and offline/lifecycle/update/save/service cases pass; no blocker/critical; build artifact/version verified | C/H |
| M9.4 | Assemble release evidence, rollout/recovery proposal and seek publication approval | M9.3 | 3–7 | Checklist complete, known issues disclosed, support/monitoring ready; owner explicitly approves destination and rollout before submission | D/H |

Gate: reviewable release candidate. Submission/publication only after authorization and applicable store acceptance. An upload is not proof of release; remediation and queue times are not guaranteed. Existing installations must retain data during compatible updates; store rollout halting and app/data recovery must be assessed without promising a universal downgrade.

### M10 — Budgeted post-launch iteration

Complexity M/H · recurring allocation decided by owner, excluded from release totals · Source: existing roadmap M10; approved Phase 8 follow-up plan when available.

| ID | Small task | Dependency / order | Completion evidence | AI |
|---|---|---|---|---|
| M10.1 | Review crash/ANR, save/progression, device and service reports | Authorized live release; monitor first, then fix | First 24h/72h/7-day reviews recorded; initially reserve 1–2h per week for routine review, with separately estimated incidents | D/H |
| M10.2 | Triage and patch the highest-impact reproducible defect | M10.1 evidence | Reproduction and focused regression test; device recheck; reviewed patch; update rollout authorized | C/H |
| M10.3 | Evaluate one versioned gameplay/economy hypothesis at a time | M10.1; stable critical systems | Metric definition, cohort/window and stop rule recorded before change; compare mature outcomes without confounding builds | D/H |
| M10.4 | Decide next budget, content scope and any acquisition experiment | M10.2–3 evidence; owner decision | Continue/revise/stop recorded; paid scale only with measured economics, uncertainty margin and separate spend approval | D/H |

Bug fixes typically need individual 1–8h estimates once reproduced; severe storage/provider incidents can exceed this. No uncapped live-operations commitment or automatic campaign is authorized.

## 5. Evidence, task tracking and AI efficiency

Future task states: **Not started → Ready → In progress → In review → Verified**, or **Blocked** with named dependency. Mark Verified only against the task's evidence column. Current implementation state for every M1–M10 task is **Not started**. Phase 4 document completion is not milestone implementation completion.

Each future task handoff contains its ID, prerequisite accepted build, exact source sections, permitted files/assembly boundaries, acceptance cases and time box. Read only that relevant slice plus current status. Batch small related edits; avoid rereading the entire design pack or regenerating documents. Save compact findings and build/test references once. Review AI output before merging; keep each change small enough to inspect independently.

AI is especially suitable for Core inventory/objective state, DTO codecs/validators, idempotent command tests, generic presenters, bounded local logging, fault fixtures and report summaries. Human/device work remains essential for touch feel, scene wiring, cart reachability, asset/rig quality, sound balance, Android profiling, study interpretation, consent/audience/legal choices, signing and release. No AI-generated source or mocked result counts as a phone build, consent review, licensed asset or user observation.

At task completion record build/config hash where applicable, versions, exact device/method, expected/actual results, failures/untested paths and artifact location. Test domain changes with invariant/transaction tests, scene changes with relevant PlayMode checks, and device-facing changes on Android. Re-profile after final art/SDK changes. Do not repeat unaffected checks just to increase test counts.

For gate purposes: **blocker** prevents starting/completing ordinary play; **critical** includes lost committed progress, duplicate entitlement/debit, crash/ANR or broken required recovery/service/privacy behaviour. Both block progression to the next stage. Lesser issues need an owner-visible disposition at stage exit. Phase 6 will define the detailed bug workflow; do not create a second bug/testing manual here.

## 6. Technical risks and likely delays

These are planning risks, not observed defects. Delay ranges are rough additional focused effort when triggered and overlap the contingency; waits are separate.

| Risk / warning | First checkpoint | Response / evidence | Possible impact |
|---|---|---|---|
| Unity/Android tooling unavailable, incompatible packages or licensing uncertainty | M0/M1a | Verify real environment; pin supported toolchain; get plain ARM64 APK working first | Separate 6–20h readiness allowance; access/installation waits unknown |
| Beginner learning or AI output requires substantial repair | M1a/M1b | One bounded task at a time; review and build early; replace estimate with actual velocity | Days/weeks beyond base; no beginner delivery promise |
| Cart clips corners; pointer ownership or camera feels poor | M1b | Test full footprint and UI/focus cases on phone before expanding | 4–12h iteration; route-design changes need approval |
| Disk commits cannot sustain starting 0.12s transfer cadence | M2b | Profile pending writes/backpressure, keep one writer, expose latency; never weaken atomicity silently | 6–20h profiling/refinement or escalated persistence decision |
| Save/checkpoint race, corrupted slots or duplicate claims | M2b/M3b | Fault/kill tests, one authoritative snapshot, stale-run rejection, explicit recovery | 4–16h or more; advancement blocked until resolved |
| Required resources or return route become unreachable | M2a/M3a | Whole-yard/full-cart traversal and replenishment checks; gate reload proof | 2–8h blockout fixes; approved layout boundary preserved |
| Collection feels like chores; few players choose another job | M5 | Observe causes; tune routes/controls within scope and retest before adding rewards/art | 8–24h per revision cycle plus recruitment; major redesign needs approval |
| Rig/pivot/material/license mismatch or production art grows | M6 | One sample import, asset register and limited slice; Phase 5 prioritizes actual inventory | 8–24h rework or revised production budget |
| Art/effects degrade memory, frame time or thermal stability | M4b/M6/M7 | Re-profile both phones; cap pools, reduce shadows/effects before control readability | 4–16h optimization; hardware access waits |
| SDK/Gradle/stripping/consent incompatibility; late reward callbacks | M7 | One isolated provider at a time, current official docs, test ads and failure fixtures | 8–24h remediation; provider/account waits unknown |
| Logs or consent choices invalidate cohort data | M7/M8 | Reconcile raw events, freeze definitions, separate changed builds and immature cohorts | 4–12h repairs; possibly restart a 30-day observation window |
| Too few testers or phones; audience/privacy decisions unresolved | M0/M5/M8 | Schedule access early when authorized; retain explicit blocked dependency | Days/weeks of calendar delay; study cannot be replaced by AI opinions |
| Store identity, signing, policy or listing remediation | M9 | Current requirements check and reviewable checklist before submission | 4–16h fixes plus external review time; no guaranteed approval date |
| Retention/LTV evidence weak or unmeasured | M8/M10 | Owner go/revise/stop decision; no paid scale from illustrative revenue or test-ad data | May stop or rescope release; spending needs separate approval |
| Generic framework grows beyond one real consumer | Every review | Enforce Studio dependency graph and neutral fixture; postpone packaging/new subsystems | Preventable scope delay; new module edges need technical review |

## 7. Phase 4 acceptance and next action

Phase 4 output: a single expanded roadmap with Prototype/MVP/Alpha/Beta/Release mapping, small task IDs, explicit dependencies/order, measurable completion criteria, complexity/effort, AI suitability, preserved M0–M10 gates and a delay register. Source documents, archive and migration snapshot remain unchanged. No assets, packages or code were created/downloaded.

**Await owner approval of Phase 4.** After approval, the next work is **Phase 5: Asset & Production Planning**, expanding the relevant existing production specification rather than duplicating it. Do not start Phase 5, any later planning phase or implementation automatically. Complete and review each remaining planning phase separately.
