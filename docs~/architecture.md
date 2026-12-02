# Architecture and decisions

The public Unity facade creates one lifecycle host lazily. SubsystemRegistration
disposes stale state and resets policy at every play session. The host combines
pause and focus state so a focus callback cannot accidentally override an active pause.
The Unity-free router owns enable state, monotonic rate limiting and diagnostics.
Backends own platform interop; the Editor backend only simulates commands.

The router takes a backend and clock through internal interfaces, enabling policy
tests without Unity. The package runtime does not reference editor assemblies or UI.
The Editor window consumes runtime diagnostics, and the importable sample depends
on uGUI/TMP separately. Public enum numeric IDs form the native ABI and must not be reordered.

Native exceptions become BackendFailure, but programmer misuse throws explicitly.
Unsupported devices return Unavailable. UIKit can only report request submission,
so availability remains Unknown. No hardware capability is invented from device names.

Why presets first: they bound the API and validation surface while demonstrating
JNI, native C ABI, lifecycle policy, packaging and diagnostics. Custom patterns
would introduce ordering, overlap, timing, amplitude and platform-fidelity decisions
that are unnecessary for the first release. UIKit is sufficient for iOS presets;
Core Haptics will be considered with a later custom-pattern design.

Why an AAR in Git: UPM users should not install Java build tools. Its source and
deterministic build are included, with hash checks and a source rebuild CI gate.
Release packaging uses an explicit allowlist so development projects and downloaded
toolchains cannot leak into the installable package.

## Root Unity project layout

Assets, Packages/manifest.json and ProjectSettings come from the fresh Hub project.
The reusable UPM package is embedded under Packages/com.tactilefoundry.haptics.
Runtime/Editor/Test/sample GUIDs are preserved when moving the package.
The development project no longer depends on its own parent through file:../...
The package's Git install URL now requires ?path=/Packages/com.tactilefoundry.haptics.
The tarball still contains only the reusable package. Repository build tools and
native sources stay outside Assets and outside the embedded package.
