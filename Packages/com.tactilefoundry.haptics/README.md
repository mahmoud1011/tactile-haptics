# Tactile Haptics

Seven native mobile presets for Unity, by Tactile Foundry. MIT licensed.
Android device validation is pending. iOS is experimental and device-unverified.

```csharp
using TactileFoundry.Haptics;
Haptics.Enabled = true;
Haptics.Play(HapticPreset.MediumImpact);
```

Use Unity's main thread during Play Mode. Dispatched means a request was submitted,
not that physical feedback was confirmed. Editor playback is simulation.
The default minimum interval is 40 ms; disable cancels Android playback.
UIKit cannot confirm physical availability or cancel previously submitted feedback.

Presets: Selection, LightImpact, MediumImpact, HeavyImpact, Success, Warning, Error.
Inspect Haptics.Capabilities and Haptics.Diagnostics for backend facts and results.

This package is embedded under Packages/com.tactilefoundry.haptics in the development
repository. Other projects can install it using this Git URL:

```text
https://github.com/mahmoud1011/tactile-haptics.git?path=/Packages/com.tactilefoundry.haptics
```

The optional Playground sample requires the Editor's compatible Unity UI/uGUI package.
Use Package Manager to import the sample. TMP settings are resolved through TMP itself.
Import TMP Essential Resources only if the installed version asks for them.
See Documentation~/index.md and Documentation~/platforms.md for behavior and limitations.
See the repository README for the root Unity project and build/test instructions.
