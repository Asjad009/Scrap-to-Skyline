# Verified environment

3 November 2026. Direct filesystem/process/tool checks in the existing project; no assumptions of installed build capability.

| Component | Evidence / current result |
|---|---|
| Unity Editor | `C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe`; executable reports `6000.6.7f1_b22767f04f04`; first batch import exits 0 in `Logs/initial-import.log`. |
| Licensing | Editor log reports resolved entitlement and successfully runs import. Owner's commercial license eligibility is not inferred from this. |
| Android modules | Completed and verified installed under the pinned Editor's `Data/PlaybackEngines/AndroidPlayer`. Windows consent was handled outside automation; no prompt action remains needed. Android target compilation/build checked separately in BUILD_REPORT.md. |
| Matched Android tools | NDK `source.properties`: 27.2.12479018 (r27c). `java.exe -version`: Temurin 17.0.18+8. `adb.exe version`: 37.0.1-15733141. SDK `build-tools/36.0.0/source.properties`: 36.0.0. SDK platforms 34, 36 and 37.0 are present. Hub supplies matched command-line tools 16.0 and CMake 3.22.1. Test builds explicitly target API 36. |
| Visual Studio | `vswhere` confirms Community 2026 18.11.3 and `Microsoft.VisualStudio.Component.Unity`. Unity generated `.vsconfig` requests `Microsoft.VisualStudio.Workload.ManagedGame`. IDE debugging attachment has not been tested. |
| Git | Git 2.56.0.windows.4; local repository initialized at this root. No remote configured. |
| .NET | SDK 10.0.403 present; Unity uses its own bundled compilation tooling. |
| Blender | Not found in PATH or `C:\Program Files\Blender Foundation\*\blender.exe`. No claim that all nonstandard installation paths were searched; not installed by this work. Not required for original greybox primitives. |
| Disk | C: approximately 399 GiB free of 928 GiB at initial inspection, before cache/module downloads. This is a point-in-time measurement. |
| Phones/emulator | No confirmed physical device or emulator. No connected-device or device-testing claim. |

The current brief's Unity 6.6 target supersedes the plans' 6.3 LTS version choice; other approved contracts remain in force. Package versions come from this Editor's shipped URP template and built-in Test Framework, then the resolver's lock file. No ad/analytics/IAP SDK was requested.

Android dependency compatibility was checked against [Unity 6.6 supported dependency versions](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/getting-started/sdksetup/supported-dependency-versions). Actual executable/version checks and build results belong in BUILD_REPORT.md after installation. No release-policy or Google Play compliance is certified here.
