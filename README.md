# Tactile Haptics

Continuing on another PC or in a new chat? Read [HANDOFF.md](HANDOFF.md) for the current state, known blockers and next checkpoint.

Native mobile haptic presets for Unity, by **Tactile Foundry**. MIT licensed.

**0.1.0 development preview. Unity EditMode tests and Android player build pass;
Android installation and haptics on a phone remain unverified. iOS is experimental
and device-unverified. The root project uses Unity 6000.5.8f1.**

## Open the Unity project

**The repository root is the Unity project.** Add `tactile-haptics` itself to Unity Hub.
Use **6000.5.8f1**, with Android Build Support, SDK, NDK and OpenJDK for device builds.
The fresh Hub-generated Assets, project settings and package dependencies are retained.
The obsolete Development~ project has been removed.

```text
tactile-haptics/
  Assets/                              # Fresh Unity project assets
  Packages/
    manifest.json                      # Hub-generated project dependencies
    com.tactilefoundry.haptics/         # Editable embedded UPM package
      Runtime/  Editor/  Tests/  Samples~/  Documentation~/
      package.json
  ProjectSettings/
  Native~/  Tests~/  tools~/  docs~/     # Repository build tools and evidence
```

There is no local `file:../..` package reference to maintain. Unity discovers the
embedded package in Packages automatically. The runtime package has no uGUI dependency;
only the optional Playground uses the Editor's compatible Unity UI/uGUI package.
Keep the fresh project's UI package version; do not install an old standalone TMP package.

## Prepare the optional playground

Close Unity, then run from the repository root with Node 24:

```text
node tools~/prepare-dev.mjs
```

After pulling sample updates, use `node tools~/prepare-dev.mjs --refresh` to overwrite
the generated Assets/Playground files. Keep custom sample edits under
Packages/com.tactilefoundry.haptics/Samples~/Playground. Unrelated destination files remain.
Alternatively, import Haptics Playground through Package Manager; use one copy, not both.

Open the repository root in Unity Hub. After compilation, choose **Tools > Tactile
Foundry > Create Playground Scene**, then press Play. TMP settings are resolved through
TMP itself, including package-provided settings. Import TMP Essential Resources only
if Unity requests them; Examples & Extras are not needed.

The sample has seven preset buttons, enable/rate-limit controls, diagnostics,
a ten-target game, optional sound hooks and an opt-in CSV dispatch benchmark.
Editor playback is simulation. **Window > Tactile Foundry > Haptics** opens diagnostics.

**Tools > Tactile Foundry > Build Android ARMv7 and ARM64 APK** builds an ignored
debug test APK at `Builds~/tactile-playground-compat.apk`. It requires Android
8.0+ (API 26); Unity 6000.5.8f1 rejects a lower minimum. The embedded native
haptics bridge has an API 23 design baseline, which does not lower the Unity
player's requirement. Device installation and physical feedback still need testing.

## Use the package

```csharp
using TactileFoundry.Haptics;

Haptics.Enabled = true;
Haptics.MinimumInterval = 0.04;
HapticResult result = Haptics.Play(HapticPreset.MediumImpact);
```

Call on Unity's main thread during Play Mode. Results distinguish Dispatched,
Disabled, RateLimited, Unavailable, Simulated and BackendFailure. Dispatched does
not prove physical motor response. Invalid arguments and thread misuse throw;
native failures are contained. Capabilities and Diagnostics expose backend facts.

Seven presets: Selection, LightImpact, MediumImpact, HeavyImpact, Success, Warning, Error.
Android light/medium share the platform click on API 29+. UIKit availability is Unknown;
it cannot confirm physical feedback or cancel an already submitted effect. Disabling
cancels Android playback. Pause/focus loss suspends new commands.

Other projects can install the reusable package with this Git URL:

```text
https://github.com/mahmoud1011/tactile-haptics.git?path=/Packages/com.tactilefoundry.haptics
```

The package's minimum intended API baseline remains Unity 6.3; execution-verified
compatibility must be recorded separately. See [platform notes](Packages/com.tactilefoundry.haptics/Documentation~/platforms.md).

## Build and verify

Requires Node 24, .NET 8 for policy checks, and JDK 17 + Android API 36 reference files
for native AAR builds. Set JAVA_HOME and ANDROID_HOME for the native commands.

```text
dotnet run --project Tests~/Core.Tests/Core.Tests.csproj
node tools~/test-android.mjs
node tools~/build-android.mjs --check
node tools~/validate-package.mjs
node tools~/pack.mjs
node tools~/verify-archive.mjs
```

The packer exports only the embedded package, not the Unity project or toolchains.
Windows without .NET SDK can use `tools~/test-core-framework.mjs` with a modern
Roslyn CSC_PATH. Source changes to Android require rebuilding the AAR and fingerprint.

Unity EditMode integration tests currently pass (2/2) in the root project. The
Android player builds, but no connected phone has been used to validate install,
runtime UI or physical feedback. Do not change project package versions merely
to match the earlier development scaffold.

See [testing](docs~/testing.md), [benchmarks](docs~/benchmarks.md),
[architecture](docs~/architecture.md), and [release checklist](docs~/releasing.md).
No physical-device results, benchmark numbers or demo footage are fabricated.

## Roadmap and license

Complete Unity/Android validation before stabilizing 1.0. iOS stays experimental
until Mac/iPhone validation. Custom patterns, Core Haptics, loops, notifications,
controller rumble and intensity scaling are outside this release.
See [portfolio roadmap](docs~/roadmap.md) and [CONTRIBUTING](CONTRIBUTING.md).
MIT © 2026 Mahmoud Anwar. Product/code identity: Tactile Foundry.
