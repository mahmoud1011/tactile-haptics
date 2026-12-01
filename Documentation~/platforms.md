# Platform behavior

## Android

API 23 is the minimum design target; the AAR compiles against API 36. This is not
a claim of physical-device testing across that range. API 31+ uses VibratorManager;
older versions use Vibrator. Missing hardware or permission returns Unavailable.
The AAR manifest declares VIBRATE; inspect the merged host manifest when troubleshooting.

Selection uses predefined TICK on API 29+; Light/Medium use CLICK and Heavy uses
HEAVY_CLICK. Predefined effects supply platform fallbacks even when not optimized.
Success/Warning/Error use short finite rhythms. API <29 uses short rhythm fallbacks
for all presets. These may feel buzzy or indistinct on low-end hardware. No amplitude
or sharpness parity is promised. System policy may suppress accepted requests.
API 33+ labels usage as TOUCH; earlier calls use sonification audio attributes.
The bridge does not request notification permissions or bypass haptics preferences.

The AAR includes consumer keep rules for JNI entry points. Test a minified IL2CPP
player before declaring release readiness. Source rebuilds use JDK 17 and target
Java 8 bytecode. This package does not choose the host app's target SDK or store policy.

## iOS — experimental

Uses UISelectionFeedbackGenerator, three UIImpactFeedbackGenerator styles, and
UINotificationFeedbackGenerator. Native execution is marshalled synchronously to
UIKit's main queue; public C# calls must still originate on Unity's main thread.
Generators are cached during use and released on suspension/inactivity. There are
no continuous effects or queued custom patterns in this version.

Availability is Unknown because UIKit cannot confirm actual hardware response.
Unsupported hardware/settings can yield a dispatched request with no sensation.
UIKit provides no general cancel operation. Releasing generators prevents reuse,
not reversal of an effect already submitted. ARC is set in the native importer.
The macOS job compiles an object file only; Unity export/linking and iPhone testing
are separate gates. Intended deployment baseline: iOS 13+.

References: [Android haptics APIs](https://developer.android.com/develop/ui/views/haptics/haptics-apis),
[UIKit feedback](https://developer.apple.com/documentation/uikit/uifeedbackgenerator).
