# Scrap to Skyline — Release and publishing plan

Version 0.1 · 3 November 2026 · Phase 8 complete for review; approval pending

## 1. Scope, authority and current state

The owner's latest “ok” approves Phase 7 and permits Phase 8 planning only. This is the first standalone release plan, expanding the release requirements already outlined in `DEVELOPMENT_ROADMAP.md` M8–M10. It references, rather than duplicates, the detailed test, asset and monetization specifications. All prior documents and the ZIP remain unchanged.

Sources: approved GDD in `Scrap_to_Skyline_Design_v1.zip`; root `TECHNICAL_ARCHITECTURE.md` v0.2, `PROJECT_SETUP_BLUEPRINT.md` v0.1, `DEVELOPMENT_ROADMAP.md` v0.2, `ASSET_PRODUCTION_PLAN.md` v0.1, `TESTING_GUIDE.md` v0.2 and `MONETIZATION_PLAN.md` v0.2. Older pending-approval headings remain historical; the owner's subsequent approvals govern the planning sequence.

**No Unity project, implementation, signed build, store account, listing, test track, production access application or release exists from this work.** No packages/assets were installed/downloaded, no account connected and no content uploaded. Every checklist item below is Pending / Not executed. Store copy is a reviewable future draft, not a statement that the game already exists.

Follow the approved M1–M9 gates before release: prove the P0 yard, observe M5 players, finish the accepted slice, validate any permitted P1 services and mature M8 cohort evidence. Do not publish an untested P0 because the planning documents are finished. Release with unresolved economics requires the roadmap's explicit bounded-learning decision; paid scale is separately authorized. No new game concept, billing system, backend, platform or architecture is introduced here.

## 2. Release ownership and prerequisites

| Area | Accountable role | Required decision/evidence before execution |
|---|---|---|
| Product and release | Owner | Exact release scope/version, selected countries, audience, pricing, publication timing and final go/no-go |
| Account/legal identity | Owner | Legitimate personal/organization account type, verified identity/contact details, account creation date/status and required verification tasks |
| Build/signing | Developer with owner-controlled access | Production package ID, versioning, approved Unity/toolchain, upload key/certificate ownership and recovery arrangements |
| QA/reliability | Developer; independent testers where available | Phase 6 report, Play-delivered build checks, device coverage and known-issue disposition |
| Privacy/monetization | Owner with appropriate specialist/provider review as needed | Actual audience/markets/SDKs/data flows; Phase 7 gates, disclosures and support/deletion route |
| Assets/listing | Owner and production contributor | Original/licensed media, name clearance, faithful gameplay capture and final text approval |
| Live support | Named owner/developer before launch | Coverage windows, issue channel, incident decision rights and sustainable maintenance budget |

The account, phones, legal identity, production app ID, markets, real privacy/support contacts and exact launch date remain unknown. Do not invent these values, register accounts, pay fees or choose launch countries on the owner's behalf. Proposed business format is a free download with only separately accepted monetization; owner must confirm pricing before listing setup. Real-money goods/subscriptions remain outside approved implementation scope.

Google account identity/contact requirements vary by account type, and applicable new personal accounts require real Android-device verification. Check the actual Console dashboard before estimating readiness. Store credentials and identity documents privately, never in Markdown/Git. [Required account information](https://support.google.com/googleplay/android-developer/answer/13628312), [device verification](https://support.google.com/googleplay/android-developer/answer/14316361?hl=en)

## 3. Current technical publishing requirements

Official public guidance was checked on **3 November 2026**. These are release-time checks, not settings already applied. Recheck the sources and the actual Console immediately before submission; rules can change during development.

| Requirement | Checked guidance / project action | Evidence to retain |
|---|---|---|
| Target API | Current phone-app guidance requires new apps/updates to target **Android 16 / API 36 or higher**, effective 31 August 2026. Confirm again at submission; select a compatible editor/module/SDK configuration then. | Actual target API, toolchain versions and accepted Console validation |
| Minimum OS | Proposed minimum API 26 remains a support choice requiring actual editor/package/device validation; target API and minimum API are different. | Claimed support matrix and oldest supported-version evidence; escalate incompatibility rather than silently dropping support |
| ABI/runtime/rendering | Preserve IL2CPP/ARM64, portrait, OpenGLES3 and approved conservative stripping/URP settings. | Release configuration and actual ARM64 installs; no unsupported platform promises |
| Native page sizes | Verify all shipped native libraries, including Unity/IL2CPP and third-party SDKs, support required **16KB page-size** devices. Inspect packaging/ELF compatibility and test an appropriate environment; editor version alone is not proof. | Per-library/packaging analysis, environment page size and installation/runtime result |
| Play artifact | Plan a signed **Android App Bundle (AAB)** for the new Play app; direct-test APK remains a different artifact. | AAB hash/version, Play processing/device-delivery results and actual download/install sizes |
| Signing and versioning | Configure Play App Signing and owner-controlled upload signing at authorized setup; increase versionCode for each uploaded candidate as required. | App-signing/upload certificate fingerprints, safe backup/recovery record and version map; no secret key/password in repo |
| Dependencies/permissions | Audit actual merged manifest, SDK versions and Console warnings; ship only approved dependencies/resources. | No test fixtures/debug secrets; justified permissions and privacy declarations match the artifact |

Sources: [Play target API requirements](https://support.google.com/googleplay/android-developer/answer/11926878?hl=en-AU), [Android 16KB guidance](https://developer.android.com/guide/practices/page-sizes), [new-app AAB guidance](https://support.google.com/googleplay/android-developer/answer/9844679?hl=en), [Android signing](https://developer.android.com/studio/publish/app-signing).

Do not manually force an arbitrary NDK/Gradle/package upgrade to satisfy a checklist: verify the approved editor's compatible support path first and review any architectural/toolchain change. If required page-size/API compatibility cannot be demonstrated, release is blocked until resolved. A 16KB emulator/remote environment can supply compatibility evidence; it does not replace physical-phone control/performance QA.

Play App Signing distinguishes the **upload key** used to authenticate uploaded bundles from the **app-signing key** used for delivered APKs. A developer/debug/upload-signed APK may not update a Play-installed app with a different signing certificate. Keep compatible app identity/certificate lineage for update testing; never tell testers to uninstall their only save to bypass a signing mismatch. [Signing-key responsibilities](https://developer.android.com/studio/publish/app-signing)

## 4. Testing tracks and production-access plan

| Step | Purpose and proposed scope | Completion condition |
|---|---|---|
| Local Android proof | M1a onward: developer smoke/tests; APKs on the two intended physical phones | Phase 6 applicable cases pass; source compilation alone is insufficient |
| Internal testing track | Small trusted group; proposed 3–10 real testers initially, within Play's stated maximum of 100 | Play-installed candidate launches, full yard/replay/settings/save work; no blocker/critical; initial delivery/pre-launch issues triaged |
| Closed testing track | Intended-audience participants and relevant device diversity; owner-approved recruitment/feedback channel | Genuine engagement, repeated retained-data updates and actionable feedback; applicable account minimums and independent product gates both satisfied |
| Production access application, if required | Depends on actual account type/date and Console eligibility | Truthful testing/feedback/readiness answers; Console grants access; elapsed time alone is not approval |
| Optional open testing | Public visibility only if useful and owner-approved; not assumed necessary | Listing/data readiness and current account access confirmed before making it public |
| Production candidate | Accepted release bundle and listing, exact countries and launch decision | All applicable release checks, access, QA and explicit submission/publication authorization |

Google supports internal testing for up to **100 testers**. Internal and closed tests require the correct opted-in account/link; do not confuse internal app sharing with an internal testing track. A user opted into an internal track may need to opt out before joining closed/open testing. Verify their installed version, not merely their presence on a tester list. [Play testing tracks](https://support.google.com/googleplay/android-developer/answer/9845334?hl=en-en)

For **personal accounts created after 13 November 2023**, checked guidance requires at least **12 closed testers continuously opted in for the preceding 14 days** before applying for production access. Opt-out/rejoin does not preserve that individual's continuous period. Maintain authentic engagement/feedback, not nominal or fabricated testers; approval may require further testing. Determine whether this rule applies to the actual account, then follow its Console status. [Personal-account testing requirements](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en)

These are three different gates: M5's 10–20 observed players establish qualitative learning; Play's applicable 12/14-day condition establishes account eligibility; M8's mature D1/D7/D30 cohort supports the product/business decision. None substitutes for another. A 14-day closed test cannot establish D30. Per Phase 7, D30 reports also need the chosen late-data finalization allowance. Recruitment, continued opt-in, engagement, review queues and cohorts can extend the calendar beyond coding effort.

Later authorized test execution: privately invite eligible real Google accounts → share official opt-in/install link and neutral instructions → confirm track/version → collect structured bug feedback → fix with Phase 6 regression evidence → publish an authorized higher-version test update → verify retained data → keep required participation records. Tester emails/group membership stay private; no bulk messages or account changes are authorized now. Do not ask testers to click ads or leave favourable public ratings.

## 5. Store identity and media plan

Working title remains **Scrap to Skyline**, pending name/trademark clearance. Describe the actual small restoration yard and route/load choices; do not imply an open-world city, multiplayer, endless districts, real earnings or implemented future upgrades. Final language/category/tags/content rating must match the owner-approved audience and shipped build.

| Asset / field | Planned deliverable | Requirements / review |
|---|---|---|
| Store app name | Scrap to Skyline | Current 30-character name limit; 16 characters used; clearance and localization review still needed |
| Short description | Draft in §6 | Current maximum 80 characters; core action/value, no rankings or promotional claims |
| Full description | Draft in §6 plus truthful build-specific disclosures | Current maximum 4,000 characters; do not list unavailable features |
| Store icon | Original cart carrying orange plank/blue ingot, bold simple silhouette on a coherent background | 512×512, 32-bit PNG; maximum 1024KB; no ranking/price badge, borrowed mark or false notification |
| Launcher icon | Matching original launcher asset with appropriate Android resources | Separate from the high-resolution store upload; verify actual installed appearance/masking |
| Feature graphic | Extension of the yard/restoration identity with a legible repair outcome | 1024×500 JPEG or 24-bit PNG without alpha; avoid duplicating a giant icon or dense tiny text |
| Phone screenshots | Proposed 6 actual portrait captures at a consistent resolution, preferably 1080×1920 where supported | Current listing minimum is 2; up to 8 per device type; validate current format/dimension rules in Console before export |
| Optional preview video | Short actual-game sequence only if approved later | Not required for our first slice; no video generation/upload in this phase |
| Support/privacy details | Real support contact and accessible policy URL/in-app entry | Owner supplies verified values; never publish placeholders |

Text limits: [Create/set up your app](https://support.google.com/googleplay/android-developer/answer/9859152?hl=en-EN). Graphic specifications: [Play preview assets](https://support.google.com/googleplay/android-developer/answer/9866151?hl=en). Metadata must be accurate and avoid misleading ranking/promotional claims. [Metadata policy](https://support.google.com/googleplay/android-developer/answer/9898842?hl=en)

Screenshot storyboard, all from the accepted build:

1. Worker/cart collecting readable wood and metal; HUD shows the real capacity.
2. Bench assembly/result showing tangible restoration.
3. Mixed-load delivery to the awning with authentic remaining counts.
4. Open awning gate and the shorter pavilion route.
5. Finished pavilion and restored yard.
6. Saved cart-accent choice or replay result.

Use the actual gameplay camera/UI, not concept art, fake counters, inserted crowds or fictional scale. Capture each visual on its relevant real state; label composites/marketing text honestly if used. Do not expose participant/device details, dev overlays or test-ad creatives. Optional captions describe shown functionality and cannot cover essential gameplay. Provide useful alt text where supported. Only produce tablet/other-device media if that support is actually tested and claimed.

Keep original/licensed logo/font/art provenance under the Phase 5 register. At M9, place real media exports and review notes with the release evidence under a path such as `Docs/Releases/<version>/StoreMedia/`; this is a future example, not a directory created now or shipped runtime content. Reference existing art sources rather than cloning them into a second asset collection.

## 6. Draft listing copy for future review

**Status: unapproved draft for the eventual implemented build. Do not upload as a claim about today's project.** Final copy must be checked against the exact candidate and all active monetization/privacy choices.

**Name:** Scrap to Skyline

**Short description:** Collect wood and metal, plan your loads, and rebuild a tiny community yard.

**Full description draft:**

Turn discarded materials into a miniature community space.

Steer a small cart around a restoration yard, collect wood and metal, and deliver the right mix to each repair. With room for 12 pieces, choosing what to carry is part of the challenge. Return unwanted materials and try another route whenever you need to.

Build a bench, raise an awning and finish a garden pavilion. Completing the awning opens a shortcut that helps with the next delivery. Watch the yard change as each useful structure comes together.

- One-finger movement and a steady angled camera.
- Three connected restoration jobs with simple material choices.
- A saved cart-accent reward for completing the first yard.
- Replay the yard to improve your delivery routes.
- Sound, music, haptics and reduced-effects settings.

Core restoration play works offline. Progress is saved locally; recovery after uninstalling the app is not guaranteed.

Before publication: omit music-specific controls if not shipped; add accurate optional-ad/other monetization disclosure only for enabled formats, and ensure the separate Play “contains ads” declaration reflects the actual build. If interstitials are enabled, do not describe all ads as optional. Do not claim “no ads,” cloud save, new districts or real-money rewards. Actual privacy/contact text and supported languages are separate owner-approved fields. This copy does not authorize including any unimplemented UI/service.

## 7. Google Play release checklist

Every item is unchecked because execution has not started. Use Pending / Pass / Fail / Blocked / Not applicable **with a reason** in the actual release report. Link evidence rather than duplicating the whole test or policy plan.

### Identity, scope and account

- [ ] REL-01 — Record exact accepted release scope/build/config; M8 owner go/revise/stop decision and limits on unresolved economics.
- [ ] REL-02 — Clear working title/branding and all model/font/audio/media rights for the actual publication and territory.
- [ ] REL-03 — Confirm owner account type/date, identity/contact/device verification, permissions and applicable production-access eligibility.
- [ ] REL-04 — Approve production package ID, public developer identity, free/paid-download choice, countries, languages and supported devices; no placeholders.
- [ ] REL-05 — Resolve actual age audience/content classification; complete truthful rating/target-audience and required Families treatment.

### Build and artifact

- [ ] REL-06 — Pin editor/required packages/toolchain and verify current target API plus minimum-support compatibility; do not silently upgrade architecture.
- [ ] REL-07 — Produce signed release-like IL2CPP/ARM64 AAB with the intended scenes/settings; no debug/test hooks or credentials; record commit/config/version/hash.
- [ ] REL-08 — Configure Play App Signing/upload key custody and certificate record; backup/recovery privately; test compatible retained-data updates.
- [ ] REL-09 — Inspect all native libraries/packaging for required 16KB compatibility and run an appropriate environment; no assumption every SDK is compatible.
- [ ] REL-10 — Verify Play-delivered installation, launch and split/device delivery on intended phones; measure actual download/installed size separately from prototype APK.
- [ ] REL-11 — Audit merged permissions/dependencies, stripping/serialization, SDK warnings and any required symbols/mapping/native debug files; upload diagnostics only when authorized/needed.

### Data, ads and declarations

- [ ] REL-12 — Finalize in-app and public privacy policy, real support/privacy contact, data inventory, retention/deletion process and access controls.
- [ ] REL-13 — Complete Data safety, “contains ads,” app-access and other applicable Console declarations from actual behaviour, including all SDKs; keep “not applicable” claims evidenced.
- [ ] REL-14 — With no login/account in the approved core, supply accurate unrestricted app-access information; if any later restriction exists, provide a working reviewer path, not invented credentials.
- [ ] REL-15 — Pass applicable Phase 7 consent/audience/data tests and verify supported SDK versions/default collection; keep unauthorized formats/uploads disabled.
- [ ] REL-16 — Prove optional-ad failure/late/duplicate/earned-reward recovery before any live rewarded use; test ads are not revenue evidence; no IAP without separately approved design.

### Test evidence and store materials

- [ ] REL-17 — Complete internal and closed-track evidence, authentic feedback/actions, and applicable account opt-in duration/production-access approval.
- [ ] REL-18 — Review pre-launch report when available; investigate warnings/crawl failures; zero unaddressed blocker/critical; absence of a report is not a pass.
- [ ] REL-19 — Pass applicable Phase 6 gameplay/input/offline/save/load/replay/overlay/UI/audio/accessibility cases on final candidate; show device gaps and known-issue dispositions.
- [ ] REL-20 — Record two-phone release-like profile, cold launches, memory, thermal and repeated-replay results against approved budgets; fix misses or escalate permitted exceptions.
- [ ] REL-21 — Approve original icon/feature graphic/screenshots, truthful title/descriptions, contact links and localized text for actual supported languages.
- [ ] REL-22 — Write accurate player-facing release notes, archive evidence, prepare support/incident handling and confirm who is available for launch monitoring.

### Submission and publication

- [ ] REL-23 — Owner reviews the concrete candidate, artifact hash/version, exact track/countries, listing/disclosures, known issues, costs and timing; explicitly authorizes upload/submission/publication scope.
- [ ] REL-24 — Review Console publishing overview for every pending change and actual publish controls; confirm any action that may make the first release live without a later manual hold.
- [ ] REL-25 — Resolve processing/policy/access/review issues honestly; do not treat submission, production access or “approved” as proof the app is live.
- [ ] REL-26 — Verify published version/listing/availability and a real Play install/update after authorized launch; record actual time in the owner's Asia/Kolkata timezone.
- [ ] REL-27 — Begin the approved monitoring schedule; any further rollout, hotfix submission, paid campaign or scope expansion follows its explicit authorization.

Google requires accurate privacy/data disclosure even where our own event schema is minimal; audit the actual shipped SDK behaviour. Phase 7 is the detailed authority for these decisions. [Play User Data policy](https://support.google.com/googleplay/android-developer/answer/10144311?hl=en), [Data safety guidance](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en)

## 8. Final QA and release evidence bundle

The candidate must pass `TESTING_GUIDE.md`, especially GAME-11–17, SAVE-02–15, UX/AUDIO and relevant DATA cases. Carry forward its targets: steady 30fps, p95 active-play frame time ≤33.3ms, Android PSS aim <300MB, appropriate startup/size/pool budgets, no crashes/ANRs or loss of displayed committed delivery in required runs. Report actual device/method/conditions; no Editor-only claim is Android verification.

Release-specific additions: Play-installed update from the preceding closed candidate using the correct package/signing identity; preserved partially deposited, completed-awaiting-Continue, awning-open, completed-yard/owned-accent and settings fixtures; offline relaunch after delivery/update; SDK consent/error states where applicable; actual store links/reviewer flow; and current target-OS/page-size compatibility. Do not require a destructive uninstall to make the update pass.

Review Play pre-launch stability/compatibility/performance/accessibility findings and screenshots when the service supplies them. Its crawler may not complete our full yard or exercise persistence races, so a green summary is additional evidence, not a replacement for manual/transaction tests. Record uncovered scenarios rather than claiming exhaustive device coverage. [Play pre-launch report](https://support.google.com/googleplay/android-developer/answer/9842757?hl=en), [report limits/interpretation](https://support.google.com/googleplay/android-developer/answer/9844487?hl=en)

Future evidence location: `Docs/Releases/<version>/`, created only with real results. Include: versionCode/versionName; source/config/schema identifiers; approved AAB hash and signing certificate references; editor/SDK/package versions; Play track/artifact details; compatible previous-build upgrade result; test/device/trace links; current policy/declaration review; media/copy approval; unresolved issues; release notes; owner go/no-go and monitor/incident owner. Never include private keys, passwords, identity papers or tester lists.

Promote the **same accepted AAB** between tracks where possible. The AAB and Play-generated device APKs are different artifacts: record their relationship rather than comparing hashes as if identical. A rebuild, SDK/config/schema/signing change or material listing/privacy change requires review and affected checks before calling it the accepted candidate. No critical bug can be waived by relabelling it minor.

## 9. Publication, rollout and recovery

Publication is a separate authorized external action, even after all planning approvals. Before any upload/release action, provide the concrete candidate/track/destination/country scope and explain whether the action can make it live after review. No store activity is authorized by this Markdown plan.

**First production release:** Play's percentage staged rollout is unavailable for an app's first production release. Use completed closed testing and an owner-selected initial country scope for a bounded launch; do not promise a “5% first launch.” Countries remain unselected here, and limiting geography does not excuse privacy/audience obligations. [Release workflow](https://support.google.com/googleplay/android-developer/answer/9859348?hl=en-en), [staged rollout limits](https://support.google.com/googleplay/android-developer/answer/6346149?hl=en-GB)

**Publication timing:** do not assume a managed-publishing hold is available on the app's first publication. Google's guidance requires prior availability and recommends closed-track publication before using managed publishing for a product launch. Verify actual controls/which changes are covered in Console before submission; without a supported hold, review approval may publish changes automatically. Plan at least a week's review buffer, with no guaranteed review/launch date. [Review and managed publishing](https://support.google.com/googleplay/android-developer/answer/9859654?hl=en)

**Subsequent updates:** after an accepted internal/closed update and owner approval, a proposed staged sequence is 5% →25% →50% →100%, adjusted to actual audience size and Console capabilities. Each expansion needs enough observed installs/active play plus a minimum monitoring window agreed before rollout; elapsed hours alone do not prove safety at low traffic. Do not auto-expand or assume managed publishing holds every percentage change. [Play staged updates](https://support.google.com/googleplay/android-developer/answer/6346149?hl=en-GB)

If a serious issue appears: stop planned expansion, preserve affected evidence/save fixtures, triage via Phase 6, and prepare a forward-compatible fix with a higher versionCode. Halting a staged update prevents further delivery but does not remove it from already updated devices. For a first/full release, choose appropriate available Console controls with owner authorization; unpublishing is not remote removal or save recovery. Never promise all users can downgrade to an older binary/schema.

Do not delete player saves, reset coin balances, change the app ID, force reinstall or lower a schema to hide a defect. Test the patch against affected and last-good snapshots. Ads/services can be disabled only through controls actually implemented/available and authorized; no remote kill switch/backend is presumed. A local configuration change may require a reviewed new build. Keep existing offline play/recovery accessible where technically possible; promised rewards remain owed under the approved handling.

## 10. Post-launch monitoring and updates

This is a planned human workflow, not an automation or uncapped operations commitment. Name the responsible person/backup and feasible support hours before release. Retain the roadmap's initial routine allocation of roughly 1–2h/week after the early monitoring period; incident response and patches need individual estimates/authorization.

| Window | Review | Action / evidence |
|---|---|---|
| Immediately after availability | Correct live listing/countries/version, real Play install and retained-data update, startup/first job, privacy/support links | Record actual live status/time; escalate unavailable/wrong builds instead of announcing success from an upload |
| First 24 hours | Crash/ANR reports where available, save/progression feedback, consent/ad issues, download/startup/device anomalies | Prioritize blockers/critical; preserve traces and reproduction; pause affected expansion pending decision |
| 72 hours | Repeat reliability/device checks, first-job/continuation funnel, ad earn→credit gaps and provider errors | Compare by build/device/config; data may lag; no revenue claim from test ads |
| First 7 days | Qualitative feedback, eligible mature D1/D7 as available, performance/cohort coverage, reward/coin balance and store complaints | Document one prioritized fix/hypothesis; report immature/missing cohorts explicitly |
| Day 30 and later | D30 only after its actual cohort day plus finalization allowance, observed LTV/ARPDAU and any authorized CPI | Owner continue/revise/stop decision; no paid scale from an immature or biased sample |
| Ongoing weekly / per update | High-impact defects, actual policy/SDK/target-API notices, retention/economics and sustainable support budget | Revisit backlog; test narrow changes; repeat affected release gates before an authorized update |

Use Phase 7's fixed reporting timezone, consent-eligible populations, deduplication, test/live separation and provisional/finalized revenue definitions. Compare Play vitals with their own documented populations rather than equating every dashboard's DAU/crash denominator. User reviews can identify issues but are not a representative retention sample. Never request personal save files/data publicly or promise refunds/compensation through an unimplemented system.

Immediately escalate observed lost committed progress, duplicate/missing promised rewards, critical crashes/ANRs, intrusive ads or consent/data violations. For softer metrics, use experiment guardrails set before measurement; do not raise ad frequency to compensate for weak replay. Customer replies, invitations, Console edits, patches and campaigns are future actions with their own authorized scope; this plan sends no messages.

Update cycle: reproduce/evidence → narrow fix or one approved versioned hypothesis → relevant tests/retained-data update/profile → internal/closed candidate → owner-reviewed release notes and rollout → authorized publication → monitor. Re-evaluate privacy/listing/dependency declarations whenever actual behaviour changes. New mechanics, iOS/cloud, IAP or large content expansions return to separate design/cost review.

## 11. Time, risks and dependencies

Preserve M9's **12–30 focused hours** for preparation of a small accepted candidate: M9.1 identity/policy/signing 3–7h; M9.2 listing/media 3–8h; M9.3 final build/QA 3–8h; M9.4 evidence/rollout/approval 3–7h. These are effort allocations, not a launch date or a promise to resolve every external blocker within them. Account setup, unfamiliar tooling, significant art fixes, API/page-size/SDK remediation and failed QA require revised estimates.

M5 recruitment, M8 observation/analysis, any applicable 14-day opt-in period, production-access approval and release review are separate calendar dependencies. Some can overlap on the same suitable closed build, but legal/account testing and statistical cohort requirements remain independent. Build or cohort changes can require retesting or fresh maturity analysis. Do not add a 14-day requirement to every account by assumption or subtract it merely because an internal test ran.

| Risk | Early check / response |
|---|---|
| Account identity/device/production access unresolved | Owner verifies actual account dashboard before booking launch; maintain authentic feedback/testing records |
| Unity/native SDK cannot satisfy current target API/16KB | Check a plain build and each later SDK early; avoid discovering native alignment failure only at M9 |
| Signing mismatch or key loss | Owner-controlled backups/certificates; test Play-delivered update path, not debug-to-release uninstall |
| Listing overstates a tiny yard or uses unlicensed assets | Capture real accepted gameplay, clear title/rights and keep copy limited to shipped scope |
| Consent/data/ad review failure | Apply approved Phase 7 flow to actual dependencies; keep unresolved live formats disabled |
| Tester churn/low engagement/immature cohorts | Recruit suitable real users, schedule time and show denominators/maturity; do not fabricate readiness |
| Low-end thermal/save fault after art or SDK integration | Repeat required Phase 6 device/transaction tests on final workload before release |
| Review queue/rejection or publication timing surprise | Maintain buffer and inspect actual publishing controls; submit only owner-approved coherent changes |
| Serious live defect with no safe downgrade | Halt expansion where available, preserve saves and prepare a tested higher-version forward fix |
| Unsustainable support or weak economics | Bounded launch/budget decision; prioritize core reliability; no automatic paid acquisition |

## 12. Approval package and final stop point

Before a future **real release**, present one concrete package: accepted build/version/hash; track/countries/audience/pricing; reviewed listing/media/privacy declarations; all checklist outcomes and known issues; Play eligibility/review status; exact submission/publication effect; monitoring/incident owner and any costs. The owner approves that reviewable result, not an abstract plan in place of a build. Purchases, paid traffic and service subscriptions remain separate decisions.

**Phase 8 planning is complete for review.** Delivered: Google Play checklist, current requirement checks, internal/closed testing and production-access plan, icon/screenshot/description plan and draft copy, final QA/evidence, first-release versus update rollout, recovery and post-launch monitoring. All prior files remain unchanged; no external action or implementation occurred.

**Await owner approval of Phase 8, then wait for an explicit next instruction.** Completion or approval of planning does not automatically authorize Unity setup, coding, installations, asset acquisition, account creation/connection, testing-track uploads or publication. The next implementation milestone, if separately authorized, is M0 readiness followed by M1a—not repeating completed concept/design/planning work.
