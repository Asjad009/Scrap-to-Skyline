# Scrap to Skyline — Project status

Reviewed: 3 November 2026. Documentation migration review only; awaiting the owner's next instruction.

## Review coverage and authority

Read all 15 supplied Markdown files: three at the workspace root and twelve inside `Scrap_to_Skyline_Design_v1.zip`, without extracting or changing originals. The archive includes eleven source documents and `READ_FULL_DESIGN.md`; its entire source content was verified verbatim against those eleven documents and its remaining introduction was read. The root architecture is v0.2; the archive architecture is the older v0.1.

Preserve the selected concept and the GDD supplied in the archive. The owner's migration instruction identifies the GDD as approved, although the archived heading predates that approval. This status file records the review; it does not grant approval, replace `PROJECT_MASTER.md`, or revise any design.

## Design and technical baseline

- **Game:** Android-first, portrait, offline single-player 3D restoration game. One worker/cart, floating one-finger joystick, fixed-angle orthographic follow camera, one authored yard.
- **Loop:** collect wood/metal, choose loads/routes, deposit only outstanding recipe items, assemble repairs, open a useful shortcut, finish or replay. Capacity is 12; supplies replenish; a free return pad prevents unusable-load deadlocks.
- **Ordered jobs:** bench = 6 wood; awning = 8 wood + 4 metal and opens the shortcut; pavilion = 8 wood + 12 metal, requiring at least two loads. First yard unlocks a saved cart-accent choice. Replay preserves settings, unlocks and first-clear records.
- **P0:** three-job loop, movement/collision, assembly feedback, HUD, pause/settings, local saves/recovery, local events and replay. No coin shop, live ads, purchases, backend, multiplayer or open world.
- **Architecture:** documented Unity 6.3 LTS/C#, minimal URP, Input System, uGUI/TMP and Test Framework; exact compatible patch/packages remain unselected. One kinematic CharacterController root includes the cart footprint; no towing simulation. Immutable content definitions and authoritative logical state are separate from presentation.
- **Persistence:** root v0.2 specifies two checksum/revision-validated save slots, one serialized writer, commit before displayed success, atomic inventory/objective/reward state, and a separate Continue transaction. Reward claims are idempotent; animations never grant rewards. Preserve recovery files and unsupported newer schemas.
- **Structure:** Unity project at repository root; `Assets/Studio/{Core,UnityRuntime,Services,UI}` for shared systems; `Assets/Games/ScrapToSkyline/{Runtime,Content,Editor}` for game logic/assets; `Assets/Tests`, `ThirdParty`, `Settings`; root `Packages`, `ProjectSettings`, `ArtSource`, `Docs` and ignored `Builds`. Core is plain C#; Studio assemblies never reference game assemblies. Bootstrap loads Yard_001. This hierarchy is a specification, not existing folders.
- **Later scope:** P1 introduces authored variations, coin/cosmetic economy and optional test services after validation; P2 requires separate review for new districts/mechanics, functional upgrades, iOS/cloud. No speculative framework expansion.

## Completed and pending work

| Phase / milestone | Current state |
|---|---|
| Phase 1 — discovery and design | Delivered: research, 15 concepts, comparison/shortlist and documentation bundle. Concept selection recorded; GDD approval stated by owner in this migration request. |
| Phase 2 — technical blueprint | Root architecture v0.2 delivered. Approval is asserted by Phase 3 but not recorded in the supplied master; confirmation/history is missing. Do not repeat blueprint work. |
| Phase 3 — structure/setup planning | Root setup blueprint v0.1 delivered; explicitly awaiting approval. No actual setup performed. |
| M0 — review gate | Design documents exist; technical/setup approval record remains unresolved. |
| M1a–M4b — P0 implementation | Not started: environment/version pinning and Android smoke build; movement; inventory/collection/return; bench/save transactions; remaining jobs/gate; UI/replay/settings; audio/events; device QA. |
| M5–M10 | Pending: observed playtests, polished slice, economy/services, closed cohorts, release preparation, authorized launch and post-launch iteration. |

No Unity project, C# implementation, imported game assets, Git repository, APK, device measurements, user studies or SDK integration is supplied. Historical preparation checks are documentation checks only. P0's 40–80 focused hours is an unvalidated effort estimate excluding installation/learning; performance and playtest thresholds are targets, not achieved results.

## Missing records and contradictions

1. **Approval history is incomplete.** Phase 3 says GDD/architecture are complete and historical approval wording is superseded by `PROJECT_MASTER.md`. The only supplied master is archived v0.1, with D003–D005 still proposed; archived status/continuation files and the root architecture also retain pending-approval language. A later master/status/decision record or confirmation of technical approval is needed before execution. Preserve the owner's stated GDD approval without inventing architecture/setup approval.
2. **Architecture versions differ.** Archived v0.1 uses temporary-file replacement/current-backup loading and advances the next-job pointer in final delivery. Root v0.2 explicitly replaces this with alternating slots and a separately committed Continue. Treat v0.2 as the latest technical specification for review; its approval cannot be inferred solely from its existence. The aggregate reading copy contains only v0.1 and omits Phase 3.
3. **Upgrade timing conflicts within the architecture.** The carried-forward module summary puts generic upgrade configuration at P1; the later scope mapping/contracts and GDD postpone functional upgrades to later separately reviewed work. No upgrades belong in P0; resolve P1/P2 wording before that later work.
4. **Documents are split across deliveries.** All eleven planned source documents exist inside the ZIP; none is absent. Updated master/status/continuation records matching Phases 2–3 are not supplied. `PROJECT_STATUS.md` is this migration snapshot; the archived `CURRENT_STATUS.md` remains unchanged.
5. **Referenced source material is absent.** Original studio instructions, eight reference images and the generated concept board are described but not included. Their historical review is reported by the documents, not independently reproduced here.
6. **Future decisions/evidence remain open.** Actual Unity/Android tooling, pinned versions, physical phones, owner-selected app identity, audience/markets/privacy, licenses/name clearance, provider selection and release/signing decisions are unrecorded. Asset registers and build/test reports are intentionally future artifacts, not missing completed deliverables. External platform/version claims were not revalidated during this document review.

## Current action boundary

Review complete. Existing documents and ZIP remain unchanged; only this status file was added. No coding, installation, Unity setup or completed-phase repetition was performed. Wait for the owner's next instruction; ask before major changes and reconcile the approval record before any setup or implementation.
