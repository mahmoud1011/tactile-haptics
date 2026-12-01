# Tactile Haptics

Native mobile haptic presets for Unity, by **Tactile Foundry**.
Seven presets, explicit dispatch results, lifecycle handling, and a playable sample.

**0.1.0 development preview. Android device validation is pending. iOS is experimental,
compile/device validation pending. No Unity version has been execution-verified yet.**

## Why this exists

A small native-integration project with an inspectable C#/Java/Objective-C++ boundary.
Its goal is predictable integration and honest platform reporting. Native presets
can feel different across hardware; Android LightImpact and MediumImpact intentionally
share the platform click on API 29+. This package does not promise identical sensations.

## Install

Target baseline: **Unity 6.3 LTS**. The development project pins **6000.3.24f1**;
this is an intended baseline, not a tested compatibility claim.

Until a public repository is created, install the local `package.json` using
**Window > Package Manager > + > Install package from disk**. A built `.tgz` can
also be installed through **Install package from tarball**. After publication,
use the actual repository's Git URL with a version tag; no speculative URL is listed here.

```csharp
using TactileFoundry.Haptics;

Haptics.Enabled = true;
Haptics.MinimumInterval = 0.04; // seconds; zero disables rate limiting
HapticResult result = Haptics.Play(HapticPreset.MediumImpact);
```

Call from Unity's main thread during Play Mode, for example in a UI callback.
Background threads, Edit Mode, invalid enum values and invalid interval values are
programming errors and throw. Native failures are contained and reported as results.

## Presets and results

Presets: `Selection`, `LightImpact`, `MediumImpact`, `HeavyImpact`, `Success`, `Warning`, `Error`.

| Result | Meaning |
|---|---|
| Dispatched | Native call accepted; physical playback is not confirmed |
| Disabled | User disabled feedback, application suspended, or backend inactive |
| RateLimited | Too soon after the previous dispatched/simulated request |
| Unavailable | Unsupported platform, missing hardware, or missing Android permission |
| Simulated | Editor request recorded, no native call |
| BackendFailure | Native error or bridge failure |

`Haptics.Capabilities` reports backend availability, cancellation, simulation, and
experimental status. iOS availability is **Unknown**: UIKit offers no public API
that proves a generator will produce physical feedback. `Haptics.Diagnostics`
records the last request, result, monotonic timestamp, count, and C# exception text
when available. A diagnostic timestamp is not a measurement of motor onset.

Disabling cancels Android playback; UIKit has no general cancellation facility.
Pause/focus loss suspends new requests; foregrounding resumes only when enabled.
Only successful dispatch/simulation consumes the default 40 ms interval.
The policy uses a monotonic clock, independent of `Time.timeScale`.

## Support status

| Environment | Implementation | Evidence |
|---|---|---|
| Unity Editor | Simulation and diagnostics | Tests supplied; Unity execution pending |
| Android API 23+ | Vibrator/VibrationEffect, API-gated methods | Native build and mapping checks; physical-device testing pending |
| iOS 13+ | UIKit feedback generators | **Experimental**; macOS compilation workflow supplied; no device verification |
| Desktop/WebGL | Safe unavailable backend | Unity execution pending |

Android uses `VIBRATE` declared in the AAR's manifest and touch/sonification usage.
The operating system and user settings may suppress feedback. OEM hardware varies.
The package does not override these settings. See [platform notes](Documentation~/platforms.md).

## Try the playground

Install **uGUI 2.0.0**, import **TMP Essentials** from Window > TextMeshPro,
import **Haptics Playground** from Package Manager, then
select **Tools > Tactile Foundry > Create Playground Scene**. Enter Play Mode.
The sample builds its UI at runtime using the project's TMP settings/font.
The scene menu asks to save work, writes an Assets/Scenes scene, and
sets the build scene list. See [sample instructions](Samples~/Playground/README.md).

The panel tests all presets, enabled state and rate limiting. The target game adds
visible feedback to hits, mistakes and completion. Optional audio clips can be assigned.
**Window > Tactile Foundry > Haptics** opens Editor simulation diagnostics.

## Architecture

```mermaid
flowchart TD
    Game[Gameplay or UI] --> Facade[Unity facade and lifecycle host]
    Facade --> Router[Unity-free routing policy and monotonic clock]
    Router --> Editor[Editor simulation]
    Router --> Android[JNI bridge → Android Vibrator]
    Router --> iOS[Native C ABI → UIKit generators]
    Router --> Other[Unavailable backend]
```

Runtime code has no Editor references or UI package dependency. The sample is optional.
Native numeric IDs are fixed across languages. Android source, AAR and fingerprint
are kept together; CI rebuilds and compares the artifact.

## Build and verify

Requires Node **24**, .NET **8** for the policy tests, JDK **17**, and Android SDK
`platforms;android-36` for AAR compilation. No Gradle or AndroidX dependency is needed.

```text
dotnet run --project Tests~/Core.Tests/Core.Tests.csproj
node tools~/test-android.mjs
node tools~/build-android.mjs --check
node tools~/validate-package.mjs
node tools~/pack.mjs
node tools~/verify-archive.mjs
```

Set `JAVA_HOME` and `ANDROID_HOME` as appropriate. To intentionally rebuild the AAR,
omit `--check`, then review the AAR and source fingerprint together.
`node tools~/meta.mjs --write` creates missing stable metadata without rewriting GUIDs.
On Windows without .NET SDK, `tools~/test-core-framework.mjs` can use a supplied modern
Roslyn `CSC_PATH`; it runs the same policy checks against .NET Framework instead.

See [testing](docs~/testing.md), [benchmark methodology](docs~/benchmarks.md),
[development project](Development~/README.md), and [release checklist](docs~/releasing.md).
Real demo footage and measurements will be added after physical-device validation.
No benchmark numbers, demo footage, CI status or device results are fabricated.

## Roadmap

- Complete Unity import/build checks and Android physical-device validation.
- Stabilize the preset API; release 1.0 only after Android acceptance evidence.
- Validate iOS on a Mac and iPhone before changing its experimental designation.
- Evaluate custom patterns/Core Haptics from actual usage, in a later release.

Notifications, VR/controller rumble, loops, global intensity scaling and a pattern
editor are outside this release. See the [portfolio roadmap](docs~/roadmap.md).

## Contribute and license

Bug reports should include Unity version, device/OS, preset, result and reproduction
steps. See [CONTRIBUTING](CONTRIBUTING.md) and [SECURITY](SECURITY.md).
MIT © 2026 Mahmoud Anwar. Product and code identity: Tactile Foundry.
