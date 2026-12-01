# Tactile Haptics — case study draft

Status: implementation prepared; Unity/device validation pending. Not ready to
publish as a completed portfolio case study.

**Problem:** expose native mobile feedback to Unity gameplay through a small API
without pretending all devices produce identical sensations.

**Constraints:** presets first, Windows preparation machine, Android-only physical
hardware access, no local Unity execution, iOS experimental. No vendor SDK dependency.

**Design:** Unity-free routing policy with injectable clock/backend; native Android
and UIKit adapters; explicit dispatch results; lifecycle suspension; optional demo.

**Tradeoffs:** shared Android click for light/medium, UIKit availability Unknown,
no cross-platform intensity scale or general iOS cancellation, source-built AAR in Git.

**Evidence to add:** Unity build/test logs, actual Android device table, real footage,
dispatch/allocation data and methodology. Keep failed experiments and limitations
visible where they affect users. Do not replace missing evidence with estimates.

**Next:** stabilize the API after device use; validate iOS separately. Publish this
case study and link it from the portfolio only after the Android evidence is recorded.
