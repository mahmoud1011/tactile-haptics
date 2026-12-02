# Haptics Playground

Install **uGUI 2.0.0** through Unity Package Manager, import **TMP Essentials**
from Window > TextMeshPro, then import this sample.
Select **Tools > Tactile Foundry > Create Playground Scene** and enter Play Mode.
The menu asks to save existing work before creating the scene. It writes
`Assets/Scenes/TactilePlayground.unity` and replaces the build scene list.

The sample creates its UI at runtime; no scene YAML or external artwork is required.
TMP Essentials supplies the project settings and default font. A runtime font from
Unity's built-in font is used only if those settings have no assigned default font.
After pulling sample changes, run `node tools~/prepare-dev.mjs --refresh` from
the repository root to update Development~/Assets/Playground. This overwrites
matching generated sample files; keep custom edits in Samples~/Playground.
TMP settings are resolved through TMP itself, including package-provided settings.

It creates an EventSystem only if none exists, selecting the Input System module
when that package is enabled, or StandaloneInputModule otherwise.

Use the seven preset buttons, enabled control, interval toggle and rapid-fire test.
Tap ten green targets; misses warn and completion celebrates. Visual feedback works
with haptics disabled. Optional hit/miss AudioClips can be assigned on the component.
The scrollable panel respects the device safe area. Editor output is simulation.

Build to Android for physical feedback. iOS remains experimental and device-unverified.
Screenshots, mobile layout, touch interaction and audio hooks await Unity validation.
