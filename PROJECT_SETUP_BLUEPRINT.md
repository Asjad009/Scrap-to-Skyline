# Scrap to Skyline — Phase 3 project structure and setup blueprint

Version 0.1 · 3 November 2026 · Setup blueprint awaiting approval

## Scope and authority

The GDD and Phase 2 technical architecture are complete. This document translates their approved structure into project setup rules; it does not replace their gameplay, dependencies or persistence design. GAME_DESIGN_DOCUMENT.md and TECHNICAL_ARCHITECTURE.md remain unchanged. Any historical approval wording in those files is superseded by the decision record in PROJECT_MASTER.md.

This phase creates Markdown only. It does not create a Unity project, scripts, asmdef files, a package manifest, an actual .gitignore, Git repository, asset files or installed packages. File names below are specifications for later setup. Initial implementation still waits for approval.

## 1. Repository root and project placement

Proposed repository name: scrap-to-skyline. The Unity project occupies the repository root, exactly as assumed by Phase 2. Avoid an extra UnityProject/ wrapper or a second nested Git repository. A different remote repository name does not change runtime IDs.

| Root path | Purpose | Git policy |
|---|---|---|
| Assets/ | Unity scripts, imported assets, scenes, definitions and .meta files | Track |
| Packages/ | Direct package manifest and resolved package lock | Track manifest.json and packages-lock.json |
| ProjectSettings/ | Shared editor, player, graphics, input, quality and build configuration | Track, including ProjectVersion.txt; inspect for secrets |
| ArtSource/Blender/ | Editable custom model/rig sources | Track; LFS only when justified by binary size |
| ArtSource/Audio/ | Editable original sound sessions if used | Track useful sources; omit reproducible render caches |
| Docs/ | Existing approved documentation plus this setup blueprint | Track one authoritative copy per subject |
| Builds/ | Local APK/AAB artifacts | Ignore; distribute verified builds separately later |
| README.md | Short entry point: editor version, open procedure, links and current status | Add during actual repository setup; not another design document |
| .gitignore | Generated/local output and secret exclusions | Add after setup approval |
| .gitattributes | Line endings; LFS rules only if needed | Add after setup approval; do not force text onto binaries |
| Library/, Temp/, Obj/, Logs/, UserSettings/ | Unity/generated local state | Ignore |

The current design pack remains documentation, not a runnable Unity repository. Its directory name is not a required future repository wrapper.

## 2. Complete approved Assets hierarchy

Each row is a parent directory and its immediate planned children. Slash suffixes denote subdirectories. This preserves the Phase 2 layout. Typed module folders already organize scripts: do not add a competing global Assets/Scripts directory or wrap the existing modules in a new Scripts layer.

| Parent directory | Immediate children / responsibility |
|---|---|
| Assets/ | Studio/, Games/, Tests/, ThirdParty/, Settings/ |
| Assets/Studio/ | Core/, UnityRuntime/, Services/, UI/ |
| Assets/Studio/Core/ | Studio.Core.asmdef; Session/, Inventory/, Objectives/, Progression/, Persistence/, Ports/ |
| Assets/Studio/UnityRuntime/ | Studio.UnityRuntime.asmdef; Input/, Movement/, Camera/, Interaction/, Presentation/ |
| Assets/Studio/Services/ | Studio.Services.asmdef; Save/, Analytics/, Ads/ |
| Assets/Studio/UI/ | Studio.UI.asmdef; Presenters/, Navigation/, Prefabs/ |
| Assets/Games/ | ScrapToSkyline/; future games get independent peer folders |
| Assets/Games/ScrapToSkyline/ | Runtime/, Content/, Editor/ |
| Assets/Games/ScrapToSkyline/Runtime/ | ScrapToSkyline.Runtime.asmdef; Composition/, Gameplay/, Presentation/, Configuration/ |
| Assets/Games/ScrapToSkyline/Content/ | Configs/, Prefabs/, Scenes/, Art/, Audio/, UI/ |
| Assets/Games/ScrapToSkyline/Content/Configs/ | Materials/, Recipes/, Jobs/, Yards/, Tuning/, Palettes/, AssemblyStages/ |
| Assets/Games/ScrapToSkyline/Content/Prefabs/ | WorkerCart/, Pickups/, Pads/, Builds/, Gate/, Environment/ |
| Assets/Games/ScrapToSkyline/Content/Scenes/ | Bootstrap.unity, Yard_001.unity |
| Assets/Games/ScrapToSkyline/Content/Art/ | Models/, Materials/, Textures/, Animations/, VFX/ |
| Assets/Games/ScrapToSkyline/Content/Audio/ | SFX/, Music/, Mixer/ |
| Assets/Games/ScrapToSkyline/Content/UI/ | Icons/, Fonts/, Theme/, Screens/ |
| Assets/Games/ScrapToSkyline/Editor/ | ScrapToSkyline.Editor.asmdef; approved scene/config/build validators when implemented |
| Assets/Tests/ | EditMode/, PlayMode/ |
| Assets/Tests/EditMode/ | Studio.EditModeTests.asmdef; rule/storage tests and small fixtures |
| Assets/Tests/PlayMode/ | ScrapToSkyline.PlayModeTests.asmdef; scene/input/lifecycle tests and fixtures |
| Assets/ThirdParty/ | Separate vendor/pack folders with their notices; no unapproved imports |
| Assets/Settings/ | Shared URP pipeline/renderer, input actions and approved quality configuration |

Subfolders need not be filled with placeholder scripts or assets. During implementation create directories when their first real file is needed; empty directories are not tracked by Git. This is the complete logical hierarchy, not an instruction to generate dozens of .gitkeep files.

### Ownership rules

Studio/Core contains plain C# models and ports, never theme visuals or Unity objects. Studio/UnityRuntime adapts controls, camera and presentation; Studio/Services owns platform storage/local logging/NoAds; Studio/UI owns generic UI behaviours and neutral control prefabs.

The game's Runtime/Gameplay owns recipes/jobs and restoration-specific orchestration. Runtime/Presentation owns build stages, stack and gate views. Runtime/Configuration owns ScriptableObject definition classes; Content/Configs holds their data instances. Configs/Materials means material-item definitions such as wood; Art/Materials means Unity rendering materials. They are different asset types and must not be mixed.

Signature worker/cart/build assets remain under the game. Generic support packs remain under ThirdParty and are referenced by game prefabs rather than copied repeatedly into Studio. Keep library dependencies and license notices visible. Package-generated essential resources may use a package-required location; record that location and do not relocate it blindly or treat it as shared Studio source.

## 3. Naming conventions

Use ASCII names, consistent capitalization and no spaces in project-owned file/folder names. Use PascalCase for folders and C# types, descriptive asset stems, and stable two/three-digit indices for real variants/levels. Avoid Final, New, Copy or dates as normal asset names. Case-only renames must be handled deliberately in Git on Windows.

| Kind | Convention | Example / exception |
|---|---|---|
| C# files/types | PascalCase; main public Unity class matches file stem | MovementMotor.cs, RecipeObjective.cs |
| Interfaces | I + PascalCase | IAnalytics, IAdsService; retain approved contract names |
| Namespaces | Existing assembly namespace plus feature | Studio.Core.Inventory; Games.ScrapToSkyline.Gameplay |
| Public methods/properties | PascalCase | ClaimReward, Capacity; no business rules in button handlers |
| Local variables/parameters | camelCase | outstandingCount |
| Private fields | _camelCase | _inventory; serialized private fields remain deliberate inspector data |
| Assembly definitions | Exact approved assembly name + .asmdef | Studio.Core.asmdef; no asset prefix |
| Scenes | Preserve approved names; indexed yards | Bootstrap.unity, Yard_001.unity |
| Prefabs | PF_ + descriptive stem | PF_WorkerCart.prefab, PF_BuildBench_001.prefab |
| Imported models | MD_ + descriptive stem | MD_Worker.fbx, MD_Cart.fbx |
| Unity materials | MAT_ + role | MAT_WoodOrange.mat |
| Textures | TEX_ + subject + channel | TEX_Worker_BaseColor.png |
| Animation clips | AN_ + subject + action | AN_Worker_PushWalk.anim |
| Animator controllers | AC_ + subject | AC_Worker.controller |
| Audio | SFX_/MUS_ + cue; MIX_ for mixer | SFX_WoodPickup_01.wav, MUS_YardLoop_01.ogg, MIX_Main.mixer |
| UI sprites | ICO_ for icons; UI_ for themed sprites | ICO_Metal.png, UI_PanelBackground.png |
| Font files | Preserve licensed source name | Keep font license; name generated TMP asset FONT_ExampleFamily |
| ScriptableObject instances | SO_ + type + purpose | SO_Recipe_Bench_001.asset, SO_Material_Wood.asset |
| VFX prefabs | PF_VFX_ + effect | PF_VFX_CompletionBurst.prefab |
| Pipeline/renderer assets | RP_/RD_ + purpose | RP_Mobile.asset, RD_Mobile.asset |
| Input action assets | IA_ + purpose | IA_Gameplay.inputactions |
| Blender source | Descriptive source; optional work revision | Worker.blend, Pavilion.blend; Git tracks history |
| Documentation | Existing UPPER_SNAKE_CASE.md names | CURRENT_STATUS.md, PROJECT_SETUP_BLUEPRINT.md |

Prefixes are project conventions, not Unity requirements. Do not rename third-party/package internals to satisfy them. Asset display names and save IDs are separate: mat_wood, mat_metal, yard_001, job_001_bench, job_002_awning, job_003_pavilion and palette_yard001 remain unchanged. Never derive persistent IDs from filenames or regenerate them on rename.

## 4. Assembly setup and code organization

This table carries forward the approved dependency graph; it does not add new modules. Every source file belongs to its nearest intended asmdef. UI receives Core-defined data/command ports, not concrete game-type references.

| Assembly | Direct project references | Setup constraints |
|---|---|---|
| Studio.Core | None | No Engine References enabled; no vendor assemblies; standard C# only |
| Studio.UnityRuntime | Studio.Core | Unity engine/Input System references as needed |
| Studio.Services | Studio.Core | Unity APIs only at adapters; no game or UI reference |
| Studio.UI | Studio.Core | uGUI/TMP/Input System references required by actual code; no game reference |
| ScrapToSkyline.Runtime | Studio.Core, Studio.UnityRuntime, Studio.Services, Studio.UI | Composition root binds theme to shared ports |
| ScrapToSkyline.Editor | ScrapToSkyline.Runtime and specifically used Studio assemblies | Editor platform only; never player dependency |
| Studio.EditModeTests | Core, Services where tested | Test assembly; editor test execution; excluded from ordinary player |
| ScrapToSkyline.PlayModeTests | Game and specifically used Studio assemblies | Test assembly; include only in explicit test builds |

Use assembly GUID references through Unity's inspector so file moves do not break references. Explicit references must cover directly used types; referencing Game does not substitute for declaring every directly used Studio reference. Keep engine references enabled only where needed. Avoid platform constraints on plain Core. Do not place runtime scripts beneath Editor directories or editor utilities beneath an unrestricted runtime asmdef.

Configure test assemblies using the installed Test Framework's supported test-assembly configuration; no hand-guessed JSON or obsolete flags are prescribed. Resolve package assembly names from the actual compatible installed versions during setup. Do not use asmref files to bypass approved dependency boundaries. Review any new reference edge as an architecture change.

## 5. Initial project and Android settings

These are the setup targets within the approved architecture. Settings remain unconfigured until approval and a supported local Unity environment exist. The exact 6.3 LTS patch and package versions are selected and recorded at setup, not invented here.

| Group | Initial target | Verification / scope |
|---|---|---|
| Editor | Unity 6.3 LTS, exact patch pinned | ProjectVersion.txt; no silent version upgrade |
| Template | Minimal URP 3D baseline | One pipeline, no HDRP/Built-in material mixing |
| Version control | Visible meta files; Force Text serialization | Commit Assets with .meta and reviewable scene/prefab data [S1] |
| Identity | Product name Scrap to Skyline; owner/company and package ID confirmed before first installed build | No invented legal studio identity; production identifier remains owner-controlled |
| Package IDs | Stable developer-selected test ID, separate from later production ID if needed | Changing ID changes app/storage identity; changing names alone must not reset saves |
| Platform | Android; IL2CPP; ARM64 | Real ARM64 smoke build; not just editor execution |
| OS | Proposed minimum API 26, subject to selected editor/packages/device compatibility | Same proposed floor as Phase 2; escalate incompatibility rather than silently change support |
| Target API | Supported installed SDK satisfying current release requirements | Record actual value at setup/release; do not assume an unverified API number |
| Orientation | Portrait; no auto-rotation | Verify actual window behaviour on phone/tablet |
| Input | Input System package as the active input path | One UI input module; no simultaneous old/new path without justification |
| Graphics API | OpenGLES3 baseline, Auto Graphics API off | Vulkan remains a later separately tested option |
| Rendering | Shared URP pipeline/renderer; no baseline post-processing; single base camera | Graphics and quality overrides both reference intended pipeline |
| Frame pacing | Optimized Frame Pacing enabled; runtime target 30 fps when implemented | Setting a runtime target requires later code; no claim it is configured now |
| Stripping | Conservative baseline; validate DTOs/serialization in IL2CPP | Do not introduce reflection preservation rules without need |
| Texture compression | ETC2 baseline compatible with OpenGLES3; inspect alpha/quality on devices | Keep texture dimensions within approved 512–1024 guidance |
| Lighting/shadows | Simple directional/ambient treatment; initially disabled or tightly budgeted shadows | Remains within approved performance plan; no new heavy lighting pipeline |
| UI | Safe-area-aware uGUI overlay, one EventSystem | Handle current Android edge-to-edge/cutout behaviour; test instead of assuming a checkbox solves it |
| Background | Run without focus disabled; lifecycle clears input when implemented | No background farming or continuous gameplay |
| Permissions | No forced internet or external-storage permissions for offline P0 | Inspect merged manifest; future SDKs need explicit review |
| Signing | Development signing for direct tests only | Production keys/passwords outside repository and owner-controlled |
| Build format | APK for direct testing; AAB deferred to release | No upload/publication implied |

Create two build configurations within the same project during implementation: Android_Development with development diagnostics/profiler connection, and Android_ReleaseLike without development/debug/autoconnect features. Both use the same P0 gameplay and IL2CPP/ARM64 baseline. Test-only scenes/assemblies do not ship in ordinary builds. Do not create a second Unity project for release settings.

Bootstrap is the startup scene; Yard_001 is included as the runtime-loaded scene. Test scenes stay outside the normal scene list. The persistent root, loading and save recovery responsibilities stay exactly as in Phase 2; no new menu/onboarding scene is added.

Use the approved five layers: Player, WorldObstacle, PickupQuery, InteractionQuery and Decoration. Allocate free user-layer indices during setup and record them in ProjectSettings. Player collides with WorldObstacle; pickup/pad query shapes do not push the cart. Query masks include only approved layers. Do not change collision rules or add tags as a substitute for stable content IDs.

## 6. Packages and dependencies — plan only

No package is installed or downloaded in this phase. Use supported versions resolved against the pinned editor; commit manifest and lock together. Engine-provided/core packages follow the editor's constraints rather than independently selecting arbitrary versions [S2].

| Package / dependency | Identifier or source | Purpose / handling |
|---|---|---|
| Universal Render Pipeline | com.unity.render-pipelines.universal | Required renderer; keep compatible pipeline core dependencies resolved by Unity |
| Input System | com.unity.inputsystem | Touch and editor pointer input; compatible package assembly references |
| Unity UI | com.unity.ugui | Canvas UI and TextMeshPro support in the matched package/editor |
| Test Framework | com.unity.test-framework | EditMode/PlayMode verification; test-only execution paths |
| TMP essential resources | Editor/package-provided resources | Import only essentials during approved setup if required; omit examples/extras by default [S3] |
| Android Build Support | Unity Hub module, not a manifest package | Editor-matched SDK/NDK/OpenJDK and Android build tooling |
| Git / editor C# support | Development tools, not shipped gameplay packages | Use existing legitimate tooling; no paid subscription assumed |

Do not add a second standalone TextMeshPro package blindly where the matched uGUI/editor already supplies it. Record any required generated TMP resource path; game-owned fonts/icons still belong in Content/UI. URP may bring required dependencies such as render-pipeline core; retain the resolver's lock, do not copy package source into Assets. Retain necessary engine modules from the template; avoid broad package deletion without verifying its effect.

Ad SDKs, analytics vendors, IAP, multiplayer, Addressables, Cinemachine, DOTS, NavMesh and third-party DI/tween frameworks remain absent in P0 as approved. A later service adapter must preserve Core ports and be approved through the existing roadmap. Package upgrades occur in a small branch with compatible-version checks, relevant tests and an Android smoke build.

## 7. GitHub workflow and .gitignore requirements

Plan local Git first; no remote repository is created or pushed during this phase. When a GitHub destination is authorized, use main as the stable branch, short feature branches named setup/<topic>, feature/<topic>, fix/<topic> or docs/<topic>, and milestone tags only for verified states. A tag such as p0-m1a is not a certification if no build was executed.

Review changes before merging: assembly references, new dependencies, scene/prefab diffs, .meta pairing, licenses, secrets, relevant tests and the stated untested limits. No generated AI change is accepted solely because files compile in an editor. GitHub Actions/hosted Unity builds are deferred until editor licensing, runners, secrets and usage costs are understood; no workflow or paid runner is installed now.

| Ignore requirement | Patterns / reason |
|---|---|
| Unity caches/output | /[Ll]ibrary/, /[Tt]emp/, /[Oo]bj/, /[Ll]ogs/, /[Uu]ser[Ss]ettings/ |
| Local build output | /[Bb]uild/, /[Bb]uilds/; do not accidentally ignore intended Assets build prefabs |
| IDE-generated state | /.vs/, /.idea/, generated *.csproj, *.sln and *.slnx files |
| OS junk | .DS_Store, Thumbs.db, desktop.ini |
| Native/local caches | /MemoryCaptures/, /Recordings/ where generated; real QA deliverables saved separately |
| Secrets | *.keystore, *.jks, private signing/credential files, .env and local secret overrides |
| Source-tool backups | *.blend1, *.blend2 and verified reproducible audio/render caches |

Do not ignore Assets/, .meta files, Packages/manifest.json, Packages/packages-lock.json, ProjectSettings/, original .blend files or required notices. Do not use broad *.json, *.asset, *.unity, *.fbx or *.wav rules that would remove real project content. Ignore rules do not remove secrets already committed; review before the first commit. No credential values belong in versioned build profiles or documentation.

Use LF for project-owned text where practical; preserve binary assets. Keep Unity text serialization reviewable. LFS is optional for selected large art/audio sources and must be explicit in .gitattributes; do not put scene/prefab/YAML text under LFS by default. Shared-scene edits need coordination; a merge tool cannot guarantee valid references. Move/rename Unity assets through Unity when possible, retaining the paired .meta GUID.

The source repository uses a code-license decision made by the owner; third-party notices and asset licenses remain separate. Do not assume the game becomes open source because it uses GitHub. Repository visibility and destination are setup decisions, not inferred from this blueprint.

## 8. Reuse and maintenance

Studio is shared technology; Games/ScrapToSkyline owns its mechanic and identity. Future games may reuse inventory, session state, reward/save contracts, platform adapters and generic UI without importing a bench model or RecipeObjective. New mechanics can implement a new objective/controller module. Keep theme-specific asset rights and package dependencies separate from reusable code.

Do not extract Studio into a distributed Unity package before a second real consumer justifies it. Until then, preserve the approved assembly boundaries in this repository. A neutral objective fixture verifies dependency independence without building another game. Any new cross-module edge or external framework is reviewed as a technical change.

| Existing document | Maintenance responsibility |
|---|---|
| PROJECT_MASTER.md | Decisions, approvals and authoritative document index |
| CURRENT_STATUS.md | What exists, what was tested, blockers and next authorized step |
| GAME_DESIGN_DOCUMENT.md | Approved product rules; change only with design approval |
| TECHNICAL_ARCHITECTURE.md | Approved contracts/dependencies; change only with technical approval |
| PROJECT_SETUP_BLUEPRINT.md | This setup specification, naming and project/repository settings |
| DEVELOPMENT_ROADMAP.md | Milestone sequence and acceptance; retain existing estimates/gates |
| REUSABLE_FRAMEWORK.md | Ownership/reuse guidance; no duplicate architecture |
| GAME_THEME_CONFIGURATION.md | Stable content IDs and tuning definitions |
| MONETIZATION_PLAN.md | Later service/economy decisions; not P0 setup work |
| TESTING_GUIDE.md | Repeatable verification and evidence standards |
| CODING_RULES.md | Implementation quality rules when coding is authorized |
| NEXT_SESSION_PROMPT.md | Minimal accurate continuation instructions |

READ_FULL_DESIGN.md remains the existing derived reading copy, not another source of truth. Regenerate it from those source documents after approved documentation changes. Record actual editor/package versions and relevant test/build results in status when they exist; do not add an empty document for every task. The asset register begins when the first real external asset is imported. No duplication of GDD, roadmap or class contracts is needed here.

## 9. Setup execution checklist after approval

1. Record approval of this Phase 3 version. Verify actual development computer, Unity licensing eligibility and available Android tooling; do not claim this environment can build Unity without checking.
2. Choose and pin the supported 6.3 LTS patch and matching required packages. This phase has not installed them.
3. Create the repository-root Unity project, configure metadata/text serialization and approved module folders/assemblies. No gameplay or future-module stubs just to fill the hierarchy.
4. Apply approved Android/input/URP/layer settings. Confirm owner-selected test identifier before installing the first build; preserve it during save tests.
5. Add only required package-provided resources, build-profile configuration and minimal scenes when setup/implementation is authorized. No third-party asset pack is required for the smoke test.
6. Check dependency direction, package lock and absence of secrets/generated caches. Initialize local Git and commit the real setup. Push only to an authorized destination.
7. Execute the existing M1a Android smoke-build gate when implementation is authorized; record the exact patch/package versions, phone/build result and untested paths. Then follow M1b onward; this document does not authorize gameplay coding by itself.

Acceptance for this planning phase: complete path/ownership/naming/settings/package/repository rules; unchanged GDD and architecture; Markdown saved; no installs/downloaded assets/code. Acceptance for a future real setup requires actual editor import/compilation and Android smoke-build evidence. These are different milestones.

## Official setup references

Checked 3 November 2026; local conventions/settings are proposals within the approved architecture, not official Unity defaults. Exact menu names/packages are confirmed against the pinned patch at setup.

- S1 — Unity version-control and text serialization guidance: https://learn.unity.com/tutorial/unity-tips
- S2 — Unity 6.3 core-package constraints: https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-core
- S3 — TextMeshPro resources in uGUI: https://docs.unity.cn/Packages/com.unity.ugui%402.6/manual/TextMeshPro/index.html (reference, not a request to install package 2.6)
- S4 — Unity 6.3 Android Player settings: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/class-player-settings
- S5 — Unity 6.3 assembly definitions: https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/script-compilation/assembly-definition-files/assembly-definitions-intro

Stop here and wait for user approval before performing setup or implementation.
