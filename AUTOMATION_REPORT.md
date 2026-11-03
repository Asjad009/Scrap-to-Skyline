# Automation report

3 November 2026. Only M1a setup, local APK builds and bootstrap-lifecycle proof are automated; no external service, CI runner or recurring task is configured.

- `ProjectSetup.Configure`: uses the existing editor/template, preserves existing scene files, rejects occupied layer indices, configures mobile settings and authors missing smoke scenes. Corrected run verified: exit 0; inspect `Logs/project-setup-fixed.log`.
- `ProjectSetup.BuildDevelopment` / `BuildReleaseLike`: same two scenes and ARM64/IL2CPP baseline; distinct development/profiler flags, local ignored outputs. Require Android already selected at editor startup; fail explicitly if the module/target is unavailable. No automatic install, device destruction, upload or publishing.
- `ProjectSetup.CreateAndroidBuildProfiles`: uses the installed Android platform GUID (its display label is Android™) and Unity's supported Build Profile API. Native development/release-like assets verified with distinct diagnostics, ETC2, APK and no script-debugging flags; final run exits 0. Shares the global two-scene list and global player settings.
- `BootstrapTests.BootstrapLoadsYardAndSurvivesRepeatedStartup`: checks actual asynchronous scene loading and persistent-root identity after repeated Bootstrap loads; test-only assembly excluded from normal builds. Passed 1/1; `Docs/Verification/setup-results.json` records the result.
- `Docs/Verification/supplied-file-hashes.json`: point-in-time SHA-256 baseline for supplied files. PROJECT_STATUS.md is intentionally updated; compare all other supplied sources/archive unchanged. Original status is preserved in local Git/history and the marked historical section.

Commands and prerequisites are in README.md. Successful process launch is not successful setup/build/test; use exit status, complete logs and test results. Native profiles and build commands use one Unity project; ordinary test assemblies do not ship.

The development command is verified through a successful APK build, package/ABI/signature/ZIP inspection, and post-build ETC2 checks. ReleaseLike is configured but not built. `BuildPlayerWithProfileOptions` consumes the profile's target/subtarget and scene list; the earlier explicit-target overload reset the texture subtarget and was corrected (SETUP-003). This matches [Unity 6.6 subtarget API guidance](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityeditor/buildplayeroptions/subtarget).

Additional checks executed: paired .meta files, assembly GUID resolution, normal-player test/editor exclusion, original supplied-file hashes and authored source/document whitespace. Unity-generated YAML's empty-field trailing spaces are preserved; it is not rewritten to satisfy authored-text formatting rules. `.utmp/` is a generated Android/CMake build cache and is ignored alongside Library/Logs/Builds and signing files. Receipts are in `Docs/Verification/`; full logs remain local under ignored `Logs/`.
