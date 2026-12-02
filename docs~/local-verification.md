# Local preparation results — 2026-12-01

Historical preparation record from before the root-project migration. Current
project layout is described in README.md; original version references below are historical.

Preparation machine: Windows; Unity execution explicitly deferred by the owner.
No Unity installation, activation, sign-in or launch was performed.

| Check | Result |
|---|---|
| Pure C# policy suite | **31 checks passed**, Roslyn 4.8.0 against installed .NET Framework 4.8 |
| C# parsing | 15 source files parsed as C# 9 under Editor/Android/iOS/Input System configurations; syntax only |
| Java mapping checks | Passed using Temurin JDK 17.0.21.1+2 |
| Android bridge | Compiled against Android API 36, Java 8 target bytecode |
| AAR consistency | Fresh source rebuild matched the checked-in artifact byte for byte |
| Package | 36 unique asset GUIDs, 6 assemblies, required files and native import metadata passed |
| Distribution archive | 80 safe entries, expected runtime/native/sample content, development/toolchains excluded |
| Tooling configuration | 12 JavaScript tools parsed; JSON/assembly definitions and workflow YAML parsed |

The initial sandboxed Java compilation reported AccessDeniedException while closing
the SDK archive despite producing output. It was rerun outside the sandbox and
completed without that exception. Expected Java warnings remain for Java 8 source
targeting on JDK 17 and intentionally supported deprecated Android APIs.

The Android AAR SHA-256 is recorded in Native~/android/artifact.json. The tarball's
checksum is provided beside the generated artifact. Downloaded tools stayed in a
temporary directory; no global PATH or Java configuration was changed. The JDK
download was verified against Adoptium's published SHA-256.

Not run: .NET 8 execution, Unity compilation/tests, clean Unity install/sample import,
Android player build, physical-device tests, allocation/dispatch measurements,
macOS/iOS compilation, Unity iOS export/linking, screenshot review or real footage.
Provided workflows have not run on GitHub. No public repo or release was published.
These results are preparation evidence, not supported-device certification.
