# ChatGPT continuation handoff — Tactile Haptics

Updated: **2026-12-02**. Previous code/assets baseline: **ec84d37** (`unity example setup`).
This document is for continuing locally on the PC that can run Unity. Inspect the
current checkout and Editor before assuming any recorded state is still current.

## Local checkpoint — 2026-12-02

The current checkout was audited on the Unity PC. The obsolete `Development~`
sample copy was removed after comparing it with the canonical package sample;
the only different file was its outdated README. Unused TMP Examples & Extras
were removed after confirming no remaining project references. Generated root
`.csproj`/`.slnx` files were removed from Git tracking but kept locally, and
`.gitignore` now excludes them, `Builds~/`, and `.utmp/`.

The existing `Assets/Playground` copy matches the canonical sample byte-for-byte.
The current build scene is `Assets/Scenes/TactilePlayground.unity`. The owner has
uncommitted ProjectSettings, URP, and TMP asset changes; preserve and review them.
Unity's Editor log reports a successful Android build of `Builds~/HapticZ.apk`
on this PC. The APK passes ZIP integrity, Android manifest and v2 signature
checks, and includes the scene and ARM64 libraries. It has minSdk 26, targetSdk
36, application ID `com.TactileFoundry.Haptics`, and a debug certificate. The
owner reports that installation fails on an older phone, but no exact device
model, Android version, or installer error has been provided. ADB found no
connected device. Do not infer that install or runtime behavior passed.

Local checks now pass: 31 core checks, Java mapping, AAR source comparison,
package validation, and archive verification (85 entries). Unity EditMode tests
passed (2/2), and a new Android player build completed. Unity Play Mode and
physical-device tests remain open. The Git remote is the existing public
`mahmoud1011/tactile-haptics` repository; no preview release exists yet.
The canonical sample now has an ARMv7/ARM64 APK build command with a separate
test application ID. The generated `Assets/Playground` sample was refreshed,
Unity EditMode tests passed (2/2), and Unity built the APK successfully. The
result is `Builds~/tactile-playground-compat.apk` (75,424,372 bytes, SHA-256
`fdb9026c1fae8e0e1b4434c2c7d18b78c7461c11ededbef70e72d29b31493ccb`).
Its manifest lists both ABIs but still requires Android API 26. Unity
6000.5.8f1 logged that API 26 is its minimum and rejected the attempted API 23
setting. The build command was corrected to request API 26 explicitly. The
owner has not tested this APK on a device. No device is connected through ADB.
The public GitHub repository exists but has no release. Its latest CI run passed
core and iOS object-compilation jobs; Android stopped in `setup-android@v3`
because Google's deprecated `tools` package is unavailable. The workflow now
uses `setup-android@v4`; it needs a new GitHub run to confirm the fix.

## 1. Goal and decisions already made

Build a professional, public, MIT-licensed Unity mobile haptics package as an
open-source portfolio project for Mahmoud Anwar, primarily targeting gameplay and
systems roles. Finish a small, reliable preset release with evidence before expanding.

| Item | Decision |
|---|---|
| Brand | Tactile Foundry |
| Product/repo | Tactile Haptics / tactile-haptics |
| GitHub | https://github.com/mahmoud1011/tactile-haptics |
| Package / Java namespace | com.tactilefoundry.haptics |
| C# namespace | TactileFoundry.Haptics |
| Version | 0.1.0 development preview, not a stable release |
| License/credit | MIT; Mahmoud Anwar remains author/copyright holder |
| Active Unity version | **6000.5.8f1** |
| Project location | **Repository root** — Assets, Packages, ProjectSettings |
| Reusable code | Embedded under Packages/com.tactilefoundry.haptics |

The owner does not want personal names in product identifiers, assemblies or code
namespaces. Keep author attribution. The package.json minimum of 6000.3 is an intended
API baseline, not proof of testing on Unity 6.3. Do not downgrade the current project
or recreate the old development layout to match that field.

The Unity PC reportedly has 6000.5.8f1 and 6000.0.23f1 with Android Build Support,
SDK, NDK and OpenJDK. Use 6000.5.8f1 first. Android hardware is available, but its
model/OS and results have not been recorded. Mac/iPhone access has not been established;
iOS remains experimental. The preparation machine could not run Unity, so prior
source/native checks must not be presented as successful Unity/device execution.

## 2. Historical first checkpoint from ec84d37

**First objective: get the existing root-project playground running cleanly in the
Editor, then build and test on Android.** No confirmed successful Play Mode/device
result was provided in the preceding chat.

Latest observations from ec84d37:

- The owner committed `Assets/Scenes/TactilePlayground.unity` and TMP assets under
  `Assets/TextMesh Pro`, including Examples & Extras. Their presence is not proof
  of successful playback. Preserve the owner's files while diagnosing.
- That commit also reintroduced **Development~/Assets/Playground**. This is an
  obsolete sample copy, not a decision to restore the old Unity project.
- Running `node tools~/validate-package.mjs` now **fails** with
  `AssertionError: Obsolete development project remains` at its Development~ check.
  This is a current failure, not a hypothetical one. Do not remove the assertion
  merely to hide the unwanted old layout.
- Canonical sample source is in the embedded package's `Samples~/Playground`.
  The generated copy for this project belongs in **Assets/Playground** and is ignored
  by Git. `git pull` alone does not refresh that generated copy.
- The old generated HapticsPlayground.cs was compared with canonical source and
  matched. Its HapticsPlayground/TargetGame meta GUIDs also match the canonical files.
  Inspect the rest and any local uncommitted edits before retiring the stale copy.
- The saved scene references HapticsPlayground and TargetGame using those GUIDs.
  Ensure the scripts resolve after preparing the correct root Assets copy.
- `ProjectSettings/EditorBuildSettings.asset` currently lists
  `Assets/Scenes/SampleScene.unity`. Verify the build scene/profile and select
  TactilePlayground before Android builds; do not assume the new scene is selected.

The owner previously reported TMP/uGUI not being recognized, but never supplied the
exact Console error. Obtain the **current first compilation/runtime error** and
inspect Editor.log rather than diagnosing from the old description alone.

Two fixes already shipped:

1. Scene setup uses `TMPro.TMP_Settings.instance`, not a Resources-only existence
   check. TMP can resolve settings supplied elsewhere, including its package.
2. The sample-copy command accepts `--refresh` to update generated files explicitly.

The old root `Runtime`/`Editor` package layout moved into Packages in **a35aac4**.
That migration preserved the fresh Hub project files. Do not restore Development~.

## 3. First-session workflow on this PC

1. Work in the cloned **tactile-haptics** repository, not the separate portfolio26
   website. Run `git status`, inspect recent commits and read README.md.
   Preserve local edits and saved Unity work before updating or refreshing files.
2. Identify the active Editor/project and read the local instructions/available Unity
   skills. Read documentation for the actual Editor/package versions before changing
   APIs. Do not install another Editor merely because older docs mention 6.3.
3. Inspect the stale Development~ copy against canonical source, preserve any real
   edits, and retire the obsolete copy in accordance with the root-layout decision.
   Keep `.git`, root Assets/Packages/ProjectSettings and their metadata intact.
4. With Unity closed, prepare the root sample:

   ```powershell
   node tools~/prepare-dev.mjs --refresh
   ```

   This overwrites matching **generated** Assets/Playground files and retains
   unrelated destination files. Make lasting edits in the canonical package sample,
   then refresh the generated copy. Do not edit only the ignored copy and lose the fix.
   The command preserves the root project's package manifest.
5. Open the **repository root** in Unity Hub with 6000.5.8f1. Let compilation finish.
   Inspect the existing TactilePlayground scene first. The menu
   **Tools > Tactile Foundry > Create Playground Scene** can regenerate it if needed,
   but it creates/saves a scene and replaces the build scene list. Save existing work.
6. Use the Editor-compatible Unity UI/uGUI package already installed (2.5.0 was
   recorded). Do not install an old standalone TMP package or pin uGUI back to 2.0
   from the initial draft. TMP Essentials are already committed in the latest state.
   Examples & Extras are optional; do not repeatedly import them as a proposed fix.
7. Verify actual Play Mode progress and interactions: preset buttons, enable/disable,
   40 ms/off rate limiting, rapid fire, ten-target game, restart, diagnostics, scrolling,
   and visible feedback with haptics disabled. Inspect the Console for actual failures.
   Editor haptics should return **Simulated**, not produce physical vibration.
8. Run Unity integration tests, configuring the Editor-compatible Unity Test Framework
   and the package's `testables` setting if necessary. Test domain reload enabled and
   disabled. Keep the fresh project's dependencies unless a demonstrated issue needs
   changing. Use Unity's Package Manager/installed tooling for dependency changes.
9. Build Android ARM64 IL2CPP, install on the phone and record model/OS/build settings.
   Test presets, disabled state, rapid calls, background/resume, cancellation and OS
   haptics settings. Verify a minified player too, to exercise JNI keep rules.
10. Record real measurements and footage, update evidence/docs, then prepare a preview
    release and portfolio case study. Keep this handoff current as checkpoints change.

## 4. Implementation and source map

The API includes seven presets: Selection, LightImpact, MediumImpact, HeavyImpact,
Success, Warning and Error. The facade exposes Enabled, MinimumInterval (default
0.04 seconds), Capabilities and Diagnostics. Play results distinguish Dispatched,
Disabled, RateLimited, Unavailable, Simulated and BackendFailure.

Dispatched means a native request was submitted, not confirmed motor response.
Calls are main-thread-only during Play Mode. Core policy uses a monotonic clock;
only dispatched/simulated requests consume the interval. Native failures are contained;
invalid arguments/thread misuse are programming errors. Static state resets at
SubsystemRegistration; a lifecycle host combines pause and focus state.

| Location | Purpose |
|---|---|
| Packages/com.tactilefoundry.haptics/Runtime/Core | Unity-free types, router, clock and backend interface |
| Packages/com.tactilefoundry.haptics/Runtime/Unity | Public facade, lifecycle host, Android/iOS adapters, simulation |
| Packages/com.tactilefoundry.haptics/Runtime/Plugins | Android AAR and platform-scoped iOS Objective-C++ source |
| Native~/android | Java bridge, mapping tests, manifest, consumer keep rules, artifact fingerprint |
| Native~/ios/check.sh | macOS iPhoneOS object-compilation check, not Unity linking/device validation |
| Packages/com.tactilefoundry.haptics/Editor | Simulation diagnostics window |
| Packages/com.tactilefoundry.haptics/Samples~/Playground | Canonical UI, game, benchmark, scene/build menu source |
| Packages/com.tactilefoundry.haptics/Tests/Editor | Unity integration tests |
| Tests~/Core.Tests | Standalone policy checks |
| tools~ | Copy, native build, metadata, package and archive validation/export |
| docs~ | Testing ledger, architecture, benchmarks, release checklist and case-study draft |

Android uses JNI to Java, API-gated Vibrator/VibratorManager/VibrationEffect calls,
finite fallback rhythms, VIBRATE permission and lifecycle cancellation. LightImpact
and MediumImpact share the platform click on API 29+; identical sensation there is
expected. The AAR is checked in so package consumers do not need Java tools.

iOS uses cached UIKit feedback generators through a native C ABI. Availability is
Unknown; UIKit cannot confirm physical feedback or generally cancel an already
submitted effect. This backend is experimental. Core Haptics/custom patterns are deferred.

## 5. Verification evidence and commands

At the a35aac4 root-layout migration, the preparation agent verified:

- 31 pure-C# policy checks passed using Roslyn/.NET Framework; .NET 8 execution was
  not run on that machine. The .NET 8 project/CI path is supplied.
- Java preset mapping checks passed; Android API 36 compilation succeeded using
  Temurin JDK 17.0.21.1+2, targeting Java 8 bytecode.
- Fresh AAR rebuild matched the checked-in binary byte-for-byte.
- 36 package asset GUIDs and 6 assemblies passed structure checks.
- Exported tarball had 85 safe entries and excluded the Unity project/toolchain.
- Root sample copy/refresh fixtures passed and retained the fresh project manifest.
- 12 JavaScript tools parsed; JSON/asmdefs/workflow YAML parsed.

These are historical source/package checks. The **latest package check is red due
to reintroduced Development~**, as described above. Unity compilation, current
Play Mode behavior, Android player/device testing, allocations/timing results,
iOS compilation/linking and real demo footage have not been confirmed in this chat.
Do not describe authored CI workflows as verified GitHub runs; inspect actual runs.

From the repository root:

```powershell
dotnet run --project Tests~/Core.Tests/Core.Tests.csproj
node tools~/test-android.mjs
node tools~/build-android.mjs --check
node tools~/validate-package.mjs
node tools~/pack.mjs
node tools~/verify-archive.mjs
```

Use Node 24, .NET 8, JDK 17 and Android SDK platform 36 where those checks require
them. Discover tool locations on this PC. Temporary Roslyn/JDK/SDK paths from the
preparation machine are not portable and must not be copied into project settings.
If Android source changes, rebuild the AAR and its `Native~/android/artifact.json`
fingerprint together; preserve platform importer metadata and all existing GUIDs.

The sample's opt-in benchmark records software dispatch CSV data after warm-up
(60 samples, 150 ms spacing). Measure allocations separately with the Unity profiler.
Publish device/build/method details. Stopwatch around a JNI call is not physical
motor-onset latency; no zero-allocation claim has been established.

## 6. Scope, release gates and references

First release is presets, lifecycle handling, diagnostics, a small game/demo, tests
and honest evidence. Notifications, custom patterns, looping, global intensity
scaling, a pattern editor, Core Haptics, controller/VR rumble and audio synchronization
are out of scope. The fresh mobile template may include unrelated dependencies;
that does not expand the haptics package's scope.

Keep iOS experimental until Mac/iPhone testing exists. Stable 1.0 requires a stable
API plus Android acceptance evidence. No stable tag/release was created in the prior
chat. Draft release automation exists; inspect artifacts before publication. Add a
portfolio case study after results exist. Future projects are Tactile Replay and
Tactile Audit; neither should interrupt completing this package.

Read [README.md](README.md), [testing](docs~/testing.md),
[architecture](docs~/architecture.md), [benchmarks](docs~/benchmarks.md),
[release checklist](docs~/releasing.md), and [root migration evidence](docs~/root-layout-validation.md).
Older preparation docs mentioning Development~/Unity 6.3 are historical; the root
layout and current ProjectVersion.txt take precedence.

## Ready-to-paste prompt for the next chat

> Continue Tactile Haptics in this local repository. Read HANDOFF.md and README.md
> first, then inspect git status, the current Unity 6000.5.8f1 root project and its
> Console. Start with the known stale Development~/Assets/Playground copy and the
> root Assets/Playground setup, preserving my edits. Verify the existing playground
> in Play Mode, fix demonstrated problems, then build/test on Android and record
> evidence. Keep the Tactile Foundry naming and embedded package layout. Earlier
> source checks are not proof of Unity/device behavior. Update the handoff as you go.
