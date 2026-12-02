# Tactile Haptics

Call `Haptics.Play(HapticPreset.MediumImpact)` from Unity's main thread during play.
Set `Haptics.Enabled` to respect your game's haptics preference. The package does
not persist that preference; store it with your game's settings.
`Haptics.MinimumInterval` is seconds, defaults to 0.04, and accepts finite values >= 0.

Results distinguish dispatched, disabled, rate-limited, unavailable, simulated and
backend failure. Dispatched does not confirm motor output. Inspect Capabilities
and Diagnostics for backend facts and the last request. UIKit availability is Unknown.

Editor output is simulation. Android device validation is pending. iOS is experimental.
Use the Editor's compatible Unity UI/uGUI package for the optional Playground. TMP resolves its own settings; import Essential Resources only if requested. The core package
has no uGUI or TextMesh Pro dependency. See the repository README for development,
installation, verification and release instructions.
