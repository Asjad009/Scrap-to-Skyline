# M4b.1 save/recovery integration — 11 November 2026

Completed in `C:/Users/adf11/Downloads/game/.utmp/m4b1-isolated`. Both original gameplay checkouts remain preserved. This is an integrated M4 QA source, not the root checkout's standalone M2b gameplay and not a new APK.

## Scope and behavior

The complete M4 BenchSnapshot, recipes (6 wood; 8 wood + 4 metal; 8 wood + 12 metal), replay/accent/settings flows, NoAds closeout and interrupted-build/event regressions remain present. Only BenchSave, necessary BenchObjective integration and focused existing test files differ from the original M4 source. No audio/haptics component or dedicated test was edited.

- Save preparation, JSON encoding, normalization and snapshot detachment occur on the caller/main thread. Ordinary gameplay writes send prepared data/bytes to the disk worker; a shared writer gate serializes disk operations. Staging verification compares bytes without Unity JSON calls on the worker.
- Candidates must advance the loaded revision exactly once. The writer compares both observed slot byte sequences before writing, protecting external replacements including newer-schema slots. Failed publication after inactive-slot deletion updates the observed absent slot so the same loaded writer can retry.
- Failed-load recovery locks cargo and leaves the state unavailable until a successful retry or explicit reset. Retry delivery recomputes cargo from live inventory and the uncommitted recipe debit; it retains metal/excess wood collected after a failed attempt.
- Backup recovery preserves both original slots/staging files and commits the selected backup as revision 1 of the new preserved-reset generation. Explicit reset also archives files using collision-safe names, keeps settings/unlocks/first-clear records, and publishes fresh state only after a successful save. Backup recovery uses the same serialized save path synchronously; its phone latency is not measured.
- Pending writes clear delivery dwell on pad exit or pause. Normal delivery publishes progress, cargo debit and durable events once after success. Replay/reset keep cargo and structures until the new state is durable. Existing immediate accent-selection feedback is retained.

## Failure proof and validation

Before integration, two storage tests failed: stale revision replacement and overwrite of an external newer-schema slot. Two gameplay tests failed: cargo remained mutable during failed-load recovery and failed-delivery retry discarded later cargo. Those XML/logs are retained.

The first focused save run passed 27/28; the null-backup behavior for two invalid slots was restored. The first focused gameplay run passed 28/29; immediate accent-selection feedback was restored. These intermediate failures remain in the evidence. No gameplay assertion was relaxed. Three initial play fixtures now seed revision 1 rather than arbitrary revision 2, satisfying the writer's next-revision contract.

Final affected checks: save **31/31**, gameplay **29/29**, both exit 0. Complete suites then ran sequentially: **EditMode 62/62**, **PlayMode 48/48**, zero failed/skipped, both exit 0. Coverage includes prepared snapshot detachment and all M4 fields, worker execution, duplicate prepared revisions, publish failure/retry, newer-schema protection, archived staging/collision handling, delivery cargo, recovery, all job recipes, replay/accent/settings and local event regressions.

The earlier reconciliation's 50/50 EditMode, 46/46 PlayMode and passing yard-validator evidence is preserved unchanged as baseline evidence. Scenes and serialized bindings remain byte-identical, so no new scene-validator result is claimed. Fresh static checking still reports exactly the four documented DefaultVolumeProfile findings and zero warnings; the asset is unchanged. A static clean pass is not claimed.

## Preservation and patch

The receipt records source, XML/log and patch hashes, per-run authored-file snapshots/restorations, failed proof runs and final original-source comparison. Final full EditMode/PlayMode runs and the final focused gameplay run restored no files. Only eight intended files differ from current `game-m3b`; all authored scenes, packages, settings and `.meta` bytes match it. Outside the prior five-test patch differences, original M4 Assets/Packages/ProjectSettings hashes still match the earlier reconciliation receipt.

Patch: `Docs/Patches/m4b1-save-safeguards-integration.patch`. Base: `game-m3b` at `9ceca2e` **plus its existing local closeout changes**. It includes the earlier five-file regression/cleanup patch; do not apply both patches. `git apply --check` passed against a separate copy of those current source files. It is not a patch for the standalone M2b root checkout. No original checkout was patched, committed, pushed or merged.

Evidence: `Docs/Verification/m4b1-save-integration-20261111.json`; logs/XML: `Logs/m4b1-save-integration-20261111/`.

## Remaining work

1. Integrate Gemini's music/haptics patch and finish the final audio hookup when available. This task did not wait for it or implement its components.
2. Build and bind the final integrated M4 source to its APK after final integration; no new APK was built here.
3. Complete separately recorded named-device/profile evidence. Owner manual testing passed and continuation approval remain accepted. Phone FPS/frame-time, memory, thermals, save latency and process-kill/lifecycle behavior were **NOT MEASURED** in this run. Editor test execution does not supply phone measurements.

Unity remains 6000.6.7f1; packages are unchanged. No publication, dependency change, push or merge occurred. M5 remains after final M4 closeout.
