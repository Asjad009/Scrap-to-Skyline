# M4 save + audio/haptics integration — 11 November 2026

Integrated Gemini's exact passing component snapshot into `.utmp/m4b1-isolated`, then completed the necessary BenchObjective hookups. Original `game`, `game-m3b` and `game-m4a-audio` gameplay files remain untouched. Unity 6000.6.7f1 and all package choices remain unchanged.

## Resulting behavior and ownership

Music and haptics settings now reach the supplied controllers at yard start and when toggled. Saved settings survive reload; in-game pause and application suspension pause playback, and application suspension remains authoritative if the in-game pause is cleared. Owned scene audio is cleaned up on objective destruction/reload.

Actual accepted collections and existing throttled full-cart reports reach haptics. Delivery/milestone feedback is triggered only inside successful save-result publication, with milestone feedback taking precedence over a second delivery pulse. Failed saves and merely completed-but-unpublished disk tasks do not emit committed-delivery feedback. All save/recovery, cargo, recipe, replay/accent/settings and local-event behavior is retained. BenchSave is byte-identical to the reviewed save integration.

Gemini's 24 component/test/meta files were imported byte-for-byte and remain unchanged. Its work included a corrected AudioSource initialization path during this turn: the earlier observed 21/22 result was superseded by 22/22 EditMode and 5/5 PlayMode passes. Independent integrated tests run against the exact imported hashes, so the active-worktree timing is not used as source-binding proof. No audio component or dedicated Gemini test was recreated or edited. The only owned edits beyond the previous save integration are BenchObjective hookup and three cases in the existing M3bCompletionReplayTests.

## Regression proof

Before hookup, all three new gameplay integration cases failed because the supplied coordinator was not connected. After hookup, **3/3** pass. Broader affected suites pass **53/53 EditMode** and **37/37 PlayMode**. Complete suites then ran sequentially and pass **84/84 EditMode**, **56/56 PlayMode**, zero failed/skipped, exit 0.

The new cases exercise persisted toggles/reload, pause/application suspension, one coordinator after scene reload, real pickup/full-cart paths, no delivery pulse on write failure, no pulse before result publication, successful retry with one cargo debit and one pulse, and no duplicate pulse on later updates. Driver-count tests certify logical dispatch, not physical vibration or audibility.

Authored scenes, settings, packages and pre-existing meta files remain byte-identical to the original M4 source. All 259 final authored files are hashed. Complete final suites restored no Assets/Packages/ProjectSettings files. The combined test regenerated its event trace as designed; that fresh trace is archived under `Logs/m4-audio-integration-20261111/fresh-full-suite-gameplay-trace.jsonl`, and the original local-closeout fixture was restored afterward. Static checking still has only the four documented DefaultVolumeProfile findings, zero warnings; no static clean pass is claimed.

## Rebuilt source-bound Android artifacts

| Artifact | Size | SHA-256 |
|---|---|---|
| Development: `Builds/M4_Integrated_Development_20261111/ScrapToSkyline.apk` | 50,372,180 bytes | `ed05c946a25c2410e2906bec49b3b3da18cc7c0f7c4a1c8c6143e3008ca2d697` |
| Release-like: `Builds/M4_Integrated_ReleaseLike_20261111/ScrapToSkyline.apk` | 26,340,570 bytes | `f20a075fbeabdbd3cb3a214a083f259df6982e5ad9cf7efedc6e5f910c1af77b` |

Both builds succeeded, exit 0. ZIP CRC/unique entries, signature, manifest identity, ARM64 ABI and matching packaged IL2CPP/metadata inputs are verified. Generated code retains save/retry/recovery and integrated audio dispatch. Release-like debugging/profiler attachment are disabled; all 16 M4 save field names remain in metadata. Existing app identity/signing remains local development configuration. The generated-code snapshots are archived with each build's evidence. Earlier pre-audio APKs and receipts remain preserved.

These are compile/package/static-retention checks, not proof of phone runtime serialization, sound or vibration. Fresh ADB checks show no connected phone. Actual phone sound/vibration, lifecycle/process-kill, FPS/frame-time, Android PSS, thermals, cold startup and save latency are **NOT MEASURED / NOT RUN** in this task. No phone-performance claim follows from APK size or Editor playback state.

## Reviewable delivery

Choose one source path:

- `Docs/Patches/m4-save-audio-integrated.patch`: 32 files, applies to original current `game-m3b` at 9ceca2e plus its local closeout changes. Includes reviewed save safeguards, previous five-file QA patch, exact Gemini files and final hookup.
- `Docs/Patches/m4-audio-hookup-on-save-integrated.patch`: 26 files, applies to the already save-integrated M4b.1 source, adding only exact Gemini files plus the two owned hookup/test edits.

Both pass application checks against separate copies of their stated bases. Do not apply both or reapply the older five-file patch on top of the combined patch. No original checkout was patched, committed, pushed, merged or published.

Tests/source/patch receipt: `Docs/Verification/m4-audio-integration-20261111.json`. Build receipts: `Docs/Verification/m4-integrated-audio-development-20261111.json` and `Docs/Verification/m4-integrated-audio-release-like-20261111.json`.

The owner's manual prototype testing and continuation approval remain recorded. The code/audio hookup and packaging are complete; separately measured device evidence remains open under `Docs/M4B2_DEVICE_ACCEPTANCE.md`. No repeat approval is requested, no device details are invented, and no M5 recruitment or dependency change occurred.
