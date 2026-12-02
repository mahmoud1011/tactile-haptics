# Verification ledger

Never substitute implementation intent for a test result. Record commands, tool
versions, commit hash and logs for each executed check. See artifacts/ for local outputs.

| Gate | Initial status |
|---|---|
| Pure C# policy checks | Run locally; results recorded in local-verification.md |
| Java preset mapping checks | Run locally; results recorded in local-verification.md |
| AAR source compilation/rebuild | Run locally; results recorded in local-verification.md |
| Package/archive structure | Run locally; results recorded in local-verification.md |
| Root Unity 6000.5.8f1 import/compile | Pending — no runnable Editor on preparation machine |
| EditMode integration tests | Pending |
| Clean-project Git/tarball install + sample import | Pending |
| Android minified ARM64 IL2CPP build | Pending |
| Android physical hardware | Pending — no device result recorded |
| iOS macOS compile | Pending — workflow provided, not run locally |
| iOS Unity export/link + physical device | Pending — experimental |

## Unity handoff

1. Use Unity 6000.5.8f1 and open the repository root, which now contains Assets, Packages and ProjectSettings.
2. Keep the fresh Hub-generated dependencies; the embedded haptics package is discovered automatically.
3. Close Unity and run `node tools~/prepare-dev.mjs`, then reopen the root project. Use --refresh for later sample updates.
4. Import TMP Essential Resources only if Unity requests them. Skip Examples & Extras.
5. Create the Playground scene through Tools > Tactile Foundry and inspect portrait/landscape scrolling.
6. Test mouse/touch, enabled state, rapid calls, target completion/restart and optional audio.
7. Configure Unity Test Framework and package testables when running the EditMode integration tests; repeat with domain reload disabled.
8. Build Android ARM64 IL2CPP, then repeat with minification enabled to exercise JNI keep rules.
9. Install the exported tarball or Git subfolder URL in a separate clean project and import its sample.

The previous Development~ project has been removed. Root-level Hub-generated
settings/assets are retained. Unity integration remains pending until executed.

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
