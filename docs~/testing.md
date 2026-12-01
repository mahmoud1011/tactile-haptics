# Verification ledger

Never substitute implementation intent for a test result. Record commands, tool
versions, commit hash and logs for each executed check. See artifacts/ for local outputs.

| Gate | Initial status |
|---|---|
| Pure C# policy checks | Run locally; results recorded in local-verification.md |
| Java preset mapping checks | Run locally; results recorded in local-verification.md |
| AAR source compilation/rebuild | Run locally; results recorded in local-verification.md |
| Package/archive structure | Run locally; results recorded in local-verification.md |
| Unity 6000.3.24f1 import/compile | Pending — no runnable Editor on preparation machine |
| EditMode integration tests | Pending |
| Clean-project Git/tarball install + sample import | Pending |
| Android minified ARM64 IL2CPP build | Pending |
| Android physical hardware | Pending — no device result recorded |
| iOS macOS compile | Pending — workflow provided, not run locally |
| iOS Unity export/link + physical device | Pending — experimental |

## Unity handoff

1. Use Unity 6000.3.24f1 with Android Build Support on the connected PC.
2. Run `node tools~/prepare-dev.mjs`; open Development~, let defaults/packages import, then import TMP Essentials.
3. Run EditMode tests including enter/exit Play Mode; repeat with domain reload disabled.
4. Create the sample scene, inspect portrait/landscape and small-screen scrolling.
5. Test mouse and touch; verify one EventSystem and valid input module.
6. Test preset buttons, enabled control, 40 ms/off toggle and rapid-fire outcomes.
7. Complete/restart the target game; verify visible feedback with haptics disabled.
8. Test optional sound clips. Check logs for new errors.
9. Install the packed tarball in a clean project; import the sample separately.
10. Build Android ARM64 IL2CPP, then repeat with minification enabled to exercise JNI keep rules.

## Physical-device record template

Record model, OS/API, Unity patch, build settings, commit, package version, and date.
For each preset record dispatch result, perceived sensation, and whether it differs
from neighboring presets. Shared Android Light/Medium click is expected on API 29+.

Check rapid calls; disable during feedback; pause/background; foreground while
disabled; lock/unlock; OS haptics settings on/off; silent/DND/battery-saver modes
where available. Record suppression as observed behavior, not necessarily a failure.
Check missing-hardware/permission cases where a suitable device/build is available.
No effect is allowed to repeat indefinitely. API levels not tested stay unverified.

Attach real footage with visible input and diagnostics. Video cannot prove exact
tactile quality or sub-frame onset latency. Record subjective observations separately.
