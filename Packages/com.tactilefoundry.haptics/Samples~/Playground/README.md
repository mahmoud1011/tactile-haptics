# Haptics Playground

Use the Unity Editor-compatible Unity UI/uGUI package. TMP settings are resolved
through TMP itself. Import TMP Essential Resources only if Unity requests them;
Examples & Extras are not required.

In this repository, the Unity project is the repository root. Run
`node tools~/prepare-dev.mjs` to copy the sample into Assets/Playground, or use
`--refresh` after pulling sample changes. Keep custom edits in
Packages/com.tactilefoundry.haptics/Samples~/Playground. The refresh overwrites
matching generated files while retaining unrelated destination files.

In another Unity project, import the sample through Package Manager instead.
Select Tools > Tactile Foundry > Create Playground Scene, then enter Play Mode.
The menu asks to save work, creates Assets/Scenes/TactilePlayground.unity and
sets the build scene list. The scene's Canvas is generated at runtime.

Use preset buttons, enabled control, 40 ms/off toggle and rapid-fire test.
Tap ten targets; hits produce impacts, misses warn, and completion celebrates.
Visible feedback works with haptics disabled. Optional AudioClips can be assigned.
The CSV capture measures software dispatch time, not physical motor onset.
Editor output is simulation; iOS remains experimental.

For a 32-bit Android test phone, use Tools > Tactile Foundry > Build Android
ARMv7 and ARM64 APK. It creates `Builds~/tactile-playground-compat.apk` for Android
8.0+ with ARMv7 and ARM64 support and a distinct test application ID. Unity
6000.5.8f1 rejects an Android minimum below API 26 even though the native
haptics bridge itself is designed for API 23+. The build
uses a debug certificate and is not a store release. The actual device must still
be installed and tested; Android version, CPU, and installer errors remain
unknown until observed.

Unity compilation, mobile layout, touch interaction and physical feedback still
require validation on the connected Unity machine.
