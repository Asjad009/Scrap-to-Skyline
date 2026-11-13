# Scrap to Skyline — Monetization and analytics plan

Version 0.2 · 3 November 2026 · Phase 7 complete for review; approval pending

## 1. Authority and scope

This expands archived `MONETIZATION_PLAN.md` v0.1 into the working root plan. The ZIP remains the unchanged historical delivery; this is not a second competing monetization plan. Sources: approved GDD rewards/economy and monetization sections; root `TECHNICAL_ARCHITECTURE.md` v0.2 analytics, reward, wallet and service contracts; approved `DEVELOPMENT_ROADMAP.md` M5–M10; `ASSET_PRODUCTION_PLAN.md` later UI; `TESTING_GUIDE.md` DATA-01–06 and save/race cases.

The owner's latest “ok” approves Phase 6 and authorizes Phase 7 planning only. No SDK/provider/account has been selected or connected, no package or asset downloaded, and no code, Unity project, analytics collection, ad request, revenue experiment or purchase has been implemented. Original files remain unchanged. Policy/source checks below are documentation research, not approval by Google or legal clearance for an unknown audience/market.

P0 remains offline core play with local bounded events and NoAds: **no live ads, purchases, wallet/shop or external analytics**. After positive gameplay evidence, P1 may introduce the approved coin/cosmetic economy, optional test ads and approved external cohort measurement. Paid cosmetics/IAP, subscriptions, paid acquisition and production service spending require separate scope/authorization. Publishing preparation remains Phase 8.

## 2. Product sequence and existing economy

| Gate | Monetization / data state | Required decision before advancing |
|---|---|---|
| P0 / M1–M4 | Builds and first-yard accent are rewards; local diagnostics only | Complete real-device loop/save/performance evidence |
| Gameplay validation / M5–M6 | Observe voluntary continuation and limited polished slice | Positive or revised/retested gameplay evidence; no ads to conceal weak replay |
| M7 test integration | Approved coin shop; one test-ad provider; separately permitted analytics | Audience/countries, data/consent, provider, accounts and compatible SDK choices resolved |
| M8 closed measurement | Approved cohort study; test ads initially; live revenue measurement only when separately authorized and policy-ready | Distinguish test/live inventory, consent coverage, mature cohorts and measurement uncertainty |
| Later controlled interstitial test | Disabled by default; experiment only after optional-reward baseline is understood | Approved placement/experiment, eligible audience, sufficient observation and guardrails |
| Release / M9 and later | Only accepted formats/configuration; continue monitoring | Phase 8 plan, release QA and explicit publication authorization |

Preserve `economy_v001`: bench/awning/pavilion first clears **40/60/80 coins**, replays **20/30/40**. A first clear replaces its replay grant; they never stack. First yard yields **180 coins** without ads, enough for both initial **60- and 120-coin** palette packs. Milestone accent remains separately saved. Optional rewarded bonus is exactly **+20 coins**; pickup/return grants no currency. Coins have no cash-out, transfer or real-world redemption, and cosmetics have no gameplay advantage.

Shop transactions validate integer bounds, sufficient balance and ownership, then commit debit plus entitlement atomically. Preview/cancel costs nothing; equip is separate. Owned nonconsumables cannot be bought twice. Replay legitimately earns its reward once per completed run/job. Do not inflate prices, reduce ordinary rewards, slow supplies, add failure or withhold a shortcut to make advertising necessary.

## 3. Placement plan and player protections

| Placement ID | Location / offer | Allowed behaviour | Exclusions |
|---|---|---|---|
| reward_job_bonus | P1 completed-job panel, after base reward durably commits | Clear “Watch an ad for +20 coins” action; separate equally visible Continue/Finish; explicit opt-in for each attempt | No automatic playback, countdown pressure, fake scarcity, reward for clicking, bundles or ambiguous “double” promise |
| interstitial_job_break | Later experiment at a natural completed-job/results transition | Only a reviewed, expected break after completed-build feedback; preloaded/eligible ad only; skip immediately if unavailable | Never during movement/deposit/build feedback, launch/loading, after pressing Play/Continue/Replay, pause/back/exit, recovery or consent flow |
| cosmetic_shop | P1 optional coin spend for previewed palette packs | Exact price, balance, ownership and equip state; all ordinary progression remains available | No premium gems, loot boxes, energy gate or paid gameplay advantage |
| later paid cosmetics | Separate possible future scope, not implemented in this plan | Review actual store billing, purchase verification, restore/refund/entitlement design before offering | No real-money checkout, billing package or purchase authority from editable local coins now |

Reward offer: show only when base completion is committed, the current offer is valid and consent/provider availability permits it. If unavailable, hide or clearly disable the optional action; Continue remains immediate. Do not promise a loading timeout or wait for ads to progress. Repeated taps cannot show duplicate ads. No prompt nags after declining; an error/close without earned reward preserves base reward and continuation. Once the earned bonus is durably committed, show +20 once and mark the offer claimed. Do not imply Google endorses the reward.

**Rewarded frequency proposal:** at most one successfully earned bonus per run/job completion; one simultaneous request/show; no reward farming by reopening a panel or replaying callbacks. An unsuccessful attempt may be explicitly retried only while the same valid offer remains available, without an automatic retry loop. Replaying a new completed run can create a new legitimate offer. First-session forced ads remain prohibited; an optional offer never replaces tutorial/gameplay or obscures its ordinary action.

**Interstitial frequency proposal:** none in the first session; at most one after at least three completed jobs since the preceding full-screen ad **and** at least three minutes of foreground active play since that ad ended. Count rewarded ads as full-screen exposure too. Before the first full-screen exposure, count from session start. A cold restart must not bypass caps: retain necessary exposure state and conservatively restart elapsed-time eligibility rather than trusting wall-clock jumps. These are internal product hypotheses, not Google minimums or proof of compliant placement.

A break may use one format, never an interstitial followed by a rewarded offer/ad in the same break. In a later interstitial experiment, decide the break's format before exposing actionable controls; a Continue tap must never become an ad trigger. No deferred pop-up after a player starts the next job, no blocking loading spinner, no overlay on a habitual tap target. The exact results-transition presentation must pass UX/policy review before enablement; if a predictable nonintrusive transition cannot be demonstrated, keep this format off. Respect the provider's dismiss controls and Android system navigation; do not overlay a fake close button.

No banners in the action area, app-open ads, lock-screen ads, ads on app exit, offerwalls, accidental-click layouts, paid energy, hidden subscriptions, emotional pressure or misleading cash/earnings claims. Poor retention triggers gameplay diagnosis, not more impressions. Keep a local reviewed configuration switch to disable formats; a remote-config/backend system is not assumed or authorized.

Google Play forbids unexpected/disruptive interstitial placements, interference with device controls and repetitive advertising that distracts from app use. Timing caps alone do not make a placement acceptable. [Play Ads policy](https://support.google.com/googleplay/android-developer/answer/9857753)

Google-served rewarded ads require clear disclosure and affirmative choice, normal app use when declined/skipped, and delivery of promised rewards. Direct monetary rewards are prohibited; qualifying nonmonetary rewards must meet the policy's restrictions. Our proposed nontransferable in-game cosmetic coins must be reviewed against the actual implementation. [AdMob rewarded-ad policy](https://support.google.com/admob/answer/7313578)

## 4. Reward transactions, delayed callbacks and failures

Keep `IAdsService` vendor-independent, with NoAds for P0. SDK adapters live outside Core; game progression never waits for initialization/ad fill. UI requests commands but cannot grant coins. Map provider callbacks to Core-friendly outcomes on the correct execution path without accessing Unity objects from a disk writer.

For each future rewarded attempt, bind a unique offer/attempt identity to originating game/run/job, placement, fixed +20 amount, config and prior claimed state. Persist the required offer/pending state before showing so known outcomes can be reconciled. Record offered/accepted/requested/loaded/shown/earned/closed/failed separately; an impression or close is not an earned reward. An earned result submits the same idempotent RewardService claim; wallet increase and claim state commit in one snapshot through the existing writer. Never also grant from animation or ad-close callbacks.

| Situation | Expected handling |
|---|---|
| No fill, offline, consent not permitting request, load/show failure | No bonus claimed; base completion preserved; ordinary Continue available; bounded retry only after explicit action |
| User closes/skips without earned callback | No earned bonus; no penalty or loss of base reward; no forced second ad |
| Duplicate earned callbacks or repeated taps | One accepted claim/credit; duplicate rejected/logged without extra UI grant |
| Valid earned callback after panel closes or job/run changes | Reconcile using the persisted originating offer; current panel/run pointer alone must not discard a genuine earned entitlement; unrelated/stale invalid tokens rejected |
| Disk failure after earned result | Keep pending earned outcome, show honest recovery and retry the same claim; never show +20 committed before storage confirms |
| Process death before earned result is durably captured | Do not claim pure local JSON guarantees recovery; investigate provider verification/reconciliation or support recovery before live rewarded use |
| Permission/privacy choice changes while an ad is pending | Stop unauthorized future requests/collection, apply provider rules, and settle any valid earned outcome consistently without duplicate requests |

Claim pruning must preserve unresolved valid offers and prevent replay credit; do not prune solely on panel closure or abandon a promised bonus to bound the log. Keep active/pending claims and compact resolved history under a documented integration policy. TESTING_GUIDE SAVE-07–12 and DATA-04–06 govern races/recovery.

**Live rewarded gate:** promised rewards must be deliverable under the approved recovery design. A provider's server-side verification may need infrastructure outside current scope; do not add a backend automatically. If reliable entitlement reconciliation cannot be demonstrated, postpone live rewarded ads or obtain a separately reviewed solution. A disclosed technical limitation does not waive the provider's reward-delivery policy. Core offline gameplay remains usable throughout.

## 5. Provider and analytics selection

No network or analytics vendor is selected by this plan. Start assessment with one provider; do not install multiple SDKs to compare speculative eCPM. The existing shortlist remains AdMob, Unity LevelPlay and AppLovin MAX. Evaluate supported pinned Unity/Android versions, ARM64/IL2CPP/Gradle compatibility, exact audience/market rules, consent propagation, reward recovery, impression revenue quality, diagnostics, package size, memory, operational effort, terms and actual authorized geographic results. Mediation is not presumed to improve net revenue.

AdMob is a reasonable first candidate for a technical test because official Unity privacy/test/revenue guides are available, not because revenue superiority is proven. [Unity test-ad guide](https://developers.google.com/admob/unity/test-ads), [privacy guide](https://developers.google.com/admob/unity/privacy), [impression revenue guide](https://developers.google.com/admob/unity/impression-level-ad-revenue?hl=en)

LevelPlay's official Unity documentation also provides an integration path; compare it if the first assessment leaves material gaps. Verify current versions/privacy APIs at integration; do not copy a package version or component pattern into the approved architecture without review. MAX remains a comparison candidate from the original plan; its current integration has not been audited in this phase. [LevelPlay Unity documentation](https://docs.unity.com/en-us/grow/levelplay/sdk/unity/get-started-index)

Choose external analytics separately: minimum lawful collection, exportable event/cohort data, deletion/retention controls, secure transport/access, understandable pricing/quotas and no unnecessary ad-ID dependency. Check SDK automatic events/startup collection before enabling it. Local JSONL is the P0 source; P1 storage/vendor capability and cost must be approved before upload. No paid attribution platform, account, backend or hosted dashboard is required just to finish planning.

Development uses official test units/registered test devices and a distinct test configuration. Never click live ads to test, solicit ad clicks or use production developer traffic to estimate revenue. AdMob's official test guidance describes supported testing paths. [AdMob test ads](https://developers.google.com/admob/unity/test-ads)

## 6. Analytics identity, sessions and time rules

Use existing event IDs, UTC timestamps, monotonic elapsed time, app/config version, permitted install-local random ID, session/run/job IDs and build type. A random installation token is **pseudonymous**, not proof of anonymity. Do not send names, email, precise location, hardware identifiers, raw pointer traces or save files as ordinary telemetry. P0 needs neither an advertising ID nor external collection.

**Proposed reporting timezone: Asia/Kolkata**, matching the owner's planning context. Store event timestamps in UTC; convert calendar dates using this fixed named timezone for DAU/cohorts. This is an operational reporting choice for Phase 7 approval, not an audience/launch-country decision. Any future change requires a versioned metric definition/backfill policy; never silently mix reporting days.

| Definition | Operational rule |
|---|---|
| Install/cohort day D0 | First recorded foreground launch for a valid measured new installation; this is a first-launch proxy, not the store download timestamp. Persist it; reinstall/reset can create a new installation, not a claimed new person. |
| Qualifying active day | Installation reaches interactive Playing or an interactive restored completion state in foreground on that reporting date. Boot-only failures are counted in reliability, not silently treated as successful gameplay. |
| Session | Cold launch, or resume after **more than 30 minutes** in background, starts a new session; shorter background resumes remain the same session. |
| Active duration | Foreground interactive gameplay/menu time, excluding pause/settings overlays, background, ad/consent overlays and loading; track excluded time separately. This applies the architecture's foreground-active convention. |
| Tutorial completion | First committed bench completion signal for onboarding; coaching status belongs to the observation study and is not inferred by code. Do not equate it with merely seeing a hint. |
| Job/yard completion | Committed objective completion, independent of animation or pressing Continue; one valid event identity per logical outcome. |
| Voluntary continuation | After seeing a completed-job result with a real stop choice, player chooses the next job/replay; report next-job continuation separately from full-yard replay. |

Use bounded foreground heartbeats/checkpoints when external session measurement is added, as anticipated by the architecture. A kill/crash may omit session_end; reconstruct only supported intervals, cap unobserved gaps and report truncation rather than inventing uninterrupted duration. Offline uploads use occurrence time, not arrival time. Unexpected device clock changes are flagged; do not backdate a cohort based solely on mutable client time.

Separate internal/development/test traffic, build/config cohorts, participant studies, organic/authorized campaign attribution and consent-eligible analytics populations. No identifier means no deduplicated user-level metric: report unavailable/limited coverage instead of fingerprinting or estimating unique people from sessions. Do not call per-install DAU cross-device unique-human DAU.

## 7. Event and property contract

Events report accepted/committed results, not presentation callbacks. Preserve the architecture's names. This table groups them for implementation handoffs rather than adding gameplay systems.

| Event group | Events | Required additional context / interpretation |
|---|---|---|
| Lifecycle | first_launch, session_start, session_end; bounded session heartbeat when added | Start/cohort date, active/background/excluded duration, termination confidence; one first-launch identity per measured install |
| Learning and jobs | tutorial_complete, job_start, job_complete, yard_complete | Job/run/config, duration, first-clear/replay, committed transaction identity; job start occurs when its playable state actually begins |
| Resource friction | material_collected, capacity_blocked, material_returned, deposit_committed | Material ID, accepted quantity, held/outstanding counts where needed; aggregate collection/bounded block events rather than per-frame spam |
| Progress and replay | cosmetic_unlocked, cosmetic_selected, replay_started | Stable palette/run/entitlement IDs, ownership source; no money awarded from selection |
| Storage | save_failed, save_recovered | Failure category, schema/revision and recovery type; no full private save contents or raw sensitive paths |
| P1 ad funnel | ad_offer, ad_accepted, ad_requested, ad_loaded, ad_shown, ad_reward_earned, ad_closed, ad_failed | Placement, format, offer/attempt identity, consent eligibility, test/live flag, failure category and latencies; reward-earned is not coin-commit success |
| P1 revenue | impression_revenue | Deduplicated ad-instance/impression identity where available, provider/source, currency, value/unit, precision, occurrence time and test/live flag |
| P1 economy | currency_earned, currency_spent | Coin amount, balance delta, source/sink and committed transaction identity; cosmetic ownership/purchase outcome linked to the same transaction |

Provider adapters translate SDK callbacks; do not add vendor classes to Core. If the provider lacks a stable impression ID, use a documented ad-instance/event deduplication strategy without claiming a guaranteed global ID. Store provider errors as bounded categories; avoid unbounded free-text payloads/high-cardinality stack traces in ordinary gameplay events.

A callback saying reward earned and a successful currency credit are distinct records. Dashboards reconcile both; an uncommitted failure is not silently counted as paid coins. Capture impression revenue separately from the bonus: coins are not currency revenue. In AdMob, revenue values can be in micro-units with currency and precision; normalize deliberately, retain the raw unit and distinguish estimates from precise values. [AdMob impression-level revenue](https://developers.google.com/admob/unity/impression-level-ad-revenue?hl=en)

Pipeline requirements for later implementation: event schema/version validation, unique event IDs, bounded local buffer (existing P0 target about 5MB total), no gameplay dependency on upload, permitted secure transfer, deduplication, explicit late-arrival watermark and traffic filters. Analytics loss must not undo saved gameplay or rewards. After choices/permissions allow collection, reconcile a known fixture's raw events with dashboard counts before interpreting a player cohort. Do not backfill previously unpermitted telemetry merely because a user consents later.

## 8. Metrics and formulas

All dashboard cards show date/window, timezone, build/config, population/filter, denominator, completeness and sample size. Where privacy/collection limits observation, label **observed eligible installations**; do not divide measured revenue for all users by only consenting measured DAU and call it total ARPDAU. Use comparable provider/platform aggregates or report the unmatched coverage gap.

| Metric | Definition / formula | Use and limitation |
|---|---|---|
| DAU | Distinct permitted active installation IDs on one reporting day | Deduplicate across sessions; not downloads or identified people |
| MAU | Distinct permitted active installation IDs in a rolling 30-day window | DAU/MAU uses matching identity/window definitions; MAU cannot be inferred from DAU |
| D1 / D7 / D30 exact-day retention | Eligible D0 cohort members active on calendar day D0+X ÷ eligible D0 cohort size | Qualifying return on that exact date, not “within X days” or a 24h rolling window |
| Sessions per DAU | Sessions attributed to active population ÷ DAU for matched window | Define treatment of a session spanning midnight; activity can count on both days while session count is attributed to its start date |
| Active session duration | Sum of supported foreground active intervals per session; report median and p90 as well as mean | Exclude ads/pause/background/loading; truncated sessions identified |
| First-job completion | New measured installs completing bench in first session ÷ new measured installs reaching first interactive play | Show launch-to-interactive failures separately so boot problems are not hidden |
| Voluntary next job / yard replay | Eligible result views with explicit continuation/replay command ÷ eligible result views with a real choice | Separate next-job and replay; deduplicate repeated UI taps |
| Rewarded opt-in | Unique valid accepted offer IDs ÷ unique eligible displayed offer IDs | An offer is not a load request; report unavailability separately |
| Load / show rates | Successful load attempts ÷ initiated load attempts; shown ad instances ÷ eligible show attempts | Provider request/match/fill definitions may differ; retain mappings, do not equate offers with requests |
| Reward-earned / credited rates | Earned outcomes ÷ shown rewarded ads; durable bonus credits ÷ earned valid offers | Monitor entitlement gap; a close/impression does not imply completion |
| Realized eCPM | Matched publisher ad revenue ÷ monetized impressions ×1,000 | Same currency/period/format/geography; show estimation/finalization status |
| Ad ARPDAU | Matched publisher ad revenue for day ÷ matched DAU | Revenue from test ads excluded; provider earnings and player coins distinct |
| Total ARPDAU | (Matched ad revenue + net IAP receipts if ever approved) ÷ matched DAU | No IAP assumed now; avoid mixing gross sales and net receipts |
| Observed cohort LTV at day N | Sum of cohort publisher ad revenue and any approved net IAP through age N ÷ original measured cohort installs | Includes nonreturners/zero-revenue installs; label partial observed horizon, not lifetime forecast |
| Forecast LTV | Sum over future ages of expected revenue per original install, based on retention/activity/monetization model | Assumptions, horizon, uncertainty and actual-vs-forecast clearly separated |
| CPI / payback | Authorized acquisition spend ÷ attributable eligible installs; payback is first age cumulative cohort net revenue covers acquisition cost | Organic/unknown source not assigned an invented CPI; include operating costs separately for profit |
| Reliability / economy | Crash/ANR/device evidence, stalls, save recovery; coin sources/sinks, balance and ownership distributions | Lab passes do not establish population stability; use Phase 6 definitions and reconcile coin transactions |

Retention maturity: include only install dates whose entire Xth reporting day has ended **and** whose approved late-upload allowance has elapsed. Proposed allowance is **48 hours** for finalized cohort reporting; show newer data as provisional and disclose events arriving later. Freeze/record denominator and privacy exclusions per report version; separately report consent withdrawal/lost observation rather than silently treating every missing observation as confirmed churn. Do not remove ordinary nonreturners to improve retention.

Example in the proposed timezone: a 3 November 2026 D0 cohort has D1 on 4 November, D7 on 10 November and D30 on 3 December. A late-night first launch followed just after midnight can qualify as D1; these are calendar-day metrics, not elapsed-24-hour retention. If external analytics starts after an existing install's true first launch and no lawful D0 is available, label it existing/unknown, not a fabricated new install.

A few hundred installs can provide directional evidence with substantial uncertainty, especially for D30. Preserve provisional internal goals **D1 ≥30%, D7 ≥10%, D30 ≥3%** as hypotheses, not industry standards or guaranteed release criteria. Show numerator/denominator and an appropriate interval for retention proportions; do not present a tiny sample's percentage as precise population truth.

## 9. Illustrative economics, not a forecast

Preserve the original scenarios; all inputs below are invented planning values, not current India/global eCPM benchmarks. No IAP income is assumed.

| Average DAU | Monetized impressions / active user / day | Assumed publisher eCPM | Ad ARPDAU | 30-day ad revenue |
|---:|---:|---:|---:|---:|
| 1,000 | 1 | ₹30 | ₹0.03 | ₹900 |
| 1,000 | 3 | ₹80 | ₹0.24 | ₹7,200 |
| 1,000 | 5 | ₹150 | ₹0.75 | ₹22,500 |

Formula: average DAU ×30×monetized impressions per active user/day×eCPM/1,000. Use publisher-received revenue, not advertiser spend; do not deduct the same network share twice. Show invalid-traffic adjustments, currency conversion and provisional/finalized revenue separately. Choose one reporting currency (proposed INR for owner planning) and a documented dated conversion source when actual multi-currency reporting begins; no exchange rate is assumed here.

At hypothetical ₹0.24 ad ARPDAU and eight active days per install, simplified ad LTV is ₹1.92. A hypothetical ₹5 CPI therefore loses ₹3.08 before operating costs. A hypothetical ₹10,000 monthly operating budget and no acquisition expense requires about 1,389 average DAU at that ARPDAU. These examples exclude development labour, assets, devices, taxes and other costs; downloads do not demonstrate profit. Actual LTV must use observed cohort revenue/retention rather than assuming eight active days.

## 10. Privacy, audience, consent and Play policy gates

Audience age range, distribution countries, owner/legal identity, provider and external analytics recipient remain **unresolved decisions before M7 collection/integration**. Cheerful low-poly art is not a valid declaration that children are excluded. Do not choose age gates or markets on the owner's behalf simply to simplify ads. Until appropriate decisions/controls exist, keep external collection and ad requests disabled; ordinary offline play remains available.

| Gate | Required work before affected rollout | Evidence |
|---|---|---|
| Audience / Families | Determine actual target audience and content rating; if children/mixed ages are included, apply relevant neutral age-screen, approved SDK-version, ad-content/format and identifier restrictions | Owner audience decision, version-specific SDK review and child/unknown-age test paths |
| Regional privacy | Assess actual launch/user jurisdictions, applicable notice/consent/opt-out/deletion and transfer/retention obligations, including India if selected | Jurisdiction/data-flow review, chosen lawful controls and unresolved questions; no assumption one CMP covers all law |
| Ads consent | Configure actual messages/providers, apply age/privacy flags before relevant collection/initialization and gate requests using supported SDK flow | Consent-required/not-required/declined/changed/error/offline tests and permission-state records |
| Analytics permission | Independently decide legitimate collection basis/permission and disable automatic collection/features where needed | Data inventory, actual SDK defaults and consent/opt-out test trace; ad permission is not blanket analytics permission |
| Disclosures | Privacy policy available in-app and through Play, accurate Data safety and ads declarations reflecting every shipped SDK | Reviewed policy/data inventory and actual dependency/merged-manifest audit |
| Access and retention | Least-privilege dashboard/export access, secure transport, defined retention and deletion process | Chosen provider settings, owner/contact, retention verification and request test |
| Release recheck | Recheck policy/SDK versions and disclosures whenever practices/dependencies change | Phase 8 release evidence; no policy approval inferred from this document |

Google Play requires accurate disclosure of app/SDK data handling and a privacy policy, including retention/deletion information; the developer remains responsible for third-party SDK behaviour. The Data safety form must match actual practices, not just our custom events. [Play User Data policy](https://support.google.com/googleplay/android-developer/answer/10144311?hl=en), [Data safety guidance](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en)

If serving ads to children/unknown-age users where Families rules apply, review the exact allowed SDK versions, age/content/identifier treatment and format requirements. Do not treat an adult ad unit's frequency caps as child compliance. [Play Families policy](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en), [Families SDK-version guidance](https://support.google.com/googleplay/android-developer/answer/12955712)

For Google-served personalized ads in the EEA/UK/Switzerland, Google's policy requires a certified CMP integrated with its required consent framework. This is a provider requirement, not certification that all applicable law is satisfied. Non-personalized ads are not automatically exempt from privacy controls. [Google CMP requirements](https://support.google.com/admob/answer/13554116?hl=en)

If AdMob is selected, follow the actual UMP Unity guide: request consent-information update at every launch, display required forms, expose privacy options when required and gate requests through `CanRequestAds()` with redundant initialization/request protection. Respect validated previous-session permission only through the documented flow; do not invent a cached consent string. If permission is unavailable, show no ad and keep gameplay accessible. UMP does not automatically settle analytics, audience or every regional obligation. [AdMob UMP Unity guide](https://developers.google.com/admob/unity/privacy)

The coin shop exchanges earned virtual coins, not real money; it does not imply billing integration. If real-money digital goods are later approved, Play's payments rules generally require its billing system subject to applicable exceptions/programs. Review the exact markets/programs and full entitlement/refund design then; do not add an alternative checkout or billing dependency now. [Play payments policy](https://support.google.com/googleplay/android-developer/answer/9858738?hl=en)

### Proposed data inventory and retention

These are planning defaults for Phase 7 approval, to be confirmed against actual vendor/legal needs before collection. No server/database is created by this table.

| Data | Purpose / minimization | Proposed retention / handling |
|---|---|---|
| Local progress/settings | Core offline game; separate from advertising/telemetry permission | Device-local until user reset/uninstall as platform permits; no cloud or guaranteed uninstall recovery |
| P0 local diagnostic events | Debug first-job friction/save failures; bounded JSONL; install-local pseudonym only where permitted | Existing ~5MB rotating cap; manual export only when specifically authorized/appropriate, not automatic upload |
| Approved P1 raw gameplay/session events | Cohorts/funnel under accepted permission; avoid unnecessary identifiers or precise location | Proposed 90 days after event; local queued export bounded and expired rather than sent indefinitely |
| Derived cohort aggregates | Versioned product analysis; suppress identifiable small slices | Proposed 12 months, then deletion/review; aggregation alone is not assumed anonymous without checking reidentification risk |
| Provider ad/revenue/consent data | Ad operation/reconciliation and required compliance records | Document actual fields, recipients, provider periods and deletion controls before enabling; 90-day custom-event policy does not override vendor retention |
| Reward/coin claim state | Idempotent entitlements and unresolved earned outcomes | Keep required local active/permanent/pending state per architecture; do not delete owed rewards just because an analytics retention timer expired |

No custom collection of raw ad IDs, exact GPS, names/email, contacts or persistent hardware IDs is justified for this slice. Audit what a selected SDK collects independently. Add only documented necessary permissions; P0 remains offline without forced internet/external storage. Do not merge advertising identifiers into the gameplay identity or try to reconstruct opted-out identity by fingerprinting.

Before external testing, choose a real privacy contact/deletion route appropriate for a pseudonymous install and verify provider deletion/retention settings. Analytics opt-out must stop affected collection/queued upload and respect applicable deletion requests without resetting valid game progress. The game has no account system; do not invent accounts merely for consent. If accounts are added later, review applicable account-deletion obligations separately.

## 11. Experiment design, dashboards and business decisions

Start with a **no-ad gameplay baseline**, then optional rewarded ads only, then consider the sparse interstitial variant. Freeze core recipes/rewards and config per experiment; do not simultaneously change prices, routes and ad frequency. If participants cannot be measured lawfully or sample size is inadequate, label the result exploratory rather than adding SDKs or pressure.

Before any authorized experiment record hypothesis, audience/build/config, allowed data, stable permitted assignment, primary outcome, minimum observation/maturity, planned sample/uncertainty, guardrails, exposure caps and stop decision. Internal ten-person M5 targets are not an ad experiment's statistical sample-size calculation. D30 requires the relevant observation days plus late-data allowance; no early claim of mature retention.

Primary view: next-job continuation/first-session completion and D1/D7 retention, with D30 once mature. Revenue is assessed alongside active play, abandonments after ads, reward-credit gap, error/no-fill, crash/ANR and device frame/memory results. Report distributions and country/source where legitimately available; never collect location solely to make a tiny dashboard more granular.

Immediately pause affected formats for duplicate/missing promised rewards, intrusive/unexpected placement, consent/data violations or blocker/critical crashes/progression failures. Use Phase 6 issue workflow and regression evidence. For softer retention/revenue outcomes, set the acceptable change and analysis window before running rather than inventing a favourable threshold afterwards. At low traffic, qualitative friction plus uncertainty may justify keeping interstitials disabled.

Dashboard sequence: (1) build/cohort/data-quality coverage, (2) comprehension/job/replay funnel, (3) D1/D7/D30 with maturity, (4) ad offer→request→show→earn→credit, (5) matched revenue/eCPM/ARPDAU, (6) observed/forecast cohort LTV versus authorized CPI, (7) device/save/crash risks and coin sources/sinks. Show test traffic clearly excluded from live revenue metrics.

No paid scale while LTV/CPI remains unresolved. A later acquisition proposal needs a capped owner-approved budget, source attribution, comparable cohort data, payback horizon, uncertainty margin and stop criteria. A release with unresolved economics can only be an explicitly bounded learning decision under the roadmap, not an earnings promise. Publishing, service subscriptions, accounts, campaigns and purchases are separate actions.

## 12. M7/M8 acceptance and unresolved decisions

| Check | Required evidence before affected live use |
|---|---|
| Approved economy | Existing prices/grants preserved; wallet/claim/ownership atomic; no paid gameplay dependency; DATA-04 and relevant save tests pass |
| Optional ad UX | Exact +20 offer, equally visible Continue, no ambiguous click incentives; no-fill/skip/failure and repeated-tap paths pass |
| Entitlement safety | Duplicate/late/kill/write-failure cases tested; promised-reward reconciliation proven; unsupported live rewarded flow remains disabled |
| Privacy readiness | Actual audience/countries/provider/data recipients/retention/contact chosen; correct SDK defaults/consent flags and disclosure review |
| Measurement validity | Event identities and time/cohort definitions reconciled; test/live separated; mature eligible denominators; known coverage/bias disclosed |
| Performance | Actual SDK build re-profiled on both target phones; Phase 6 budgets and lifecycle/save/ordinary-play gates still pass |
| Business decision | Owner receives go/revise/stop evidence; no profitability/CPI claim without matching actual observations |

Open before execution: target age range/markets; owner identity/accounts; provider and supported versions; analytics recipient/export/deletion capability; actual consent/privacy/legal decisions; callback recovery strategy; approved live-test population/budget and any interstitial experiment. Proposed timezone, 48-hour finalization allowance and custom-event retention periods are reviewable measurement defaults, not already configured services.

Official sources were checked on **3 November 2026** and linked at each relevant claim. Recheck them at actual integration/release; a future changed rule or provider feature must not be silently assumed unchanged.

## 13. Phase 7 completion and stop point

Delivered: Google Play monetization sequence; optional rewarded and conditional interstitial placements/caps; preserved economy; idempotent reward/failure handling; vendor-selection criteria; session/event/cohort definitions; DAU/D1/D7/D30/ARPDAU/LTV formulas; privacy/consent/data inventory; current policy sources; experiment and business gates. Original documents/archive remain unchanged; no implementation or live collection occurred.

**Await owner approval of Phase 7.** After approval, continue with **Phase 8: Release & Publishing Plan**. Do not begin Phase 8, Unity setup, coding, package installation, asset acquisition, account connection, live ads/analytics or publication automatically.
