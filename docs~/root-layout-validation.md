# Root layout migration — 2026-12-02

The fresh Unity 6000.5.8f1 project from commit 9dfcc16 is retained at the repository
root. All 53 tracked files under Assets, Packages and ProjectSettings from that
commit were verified byte-for-byte unchanged in the staged migration.

The reusable package moved under Packages/com.tactilefoundry.haptics with existing
Unity asset GUIDs preserved. The obsolete Development~ project was removed.
Build tools, core-test paths, native checks, CI and tarball packaging use the new path.
Git installation from another project now requires the package subfolder URL.

Checks performed:

- 31 core policy checks passed with Roslyn/.NET Framework.
- Java preset mapping checks passed; Android bridge compiled against API 36.
- AAR source rebuild matched the embedded artifact byte-for-byte.
- Package validation passed: 36 package asset GUIDs and 6 assemblies.
- Tarball validation passed: 85 safe entries; project/toolchain content excluded.
- Root sample copy and explicit refresh passed in a disposable fixture; unrelated
  files and the fresh project's manifest were preserved. No Development~ was created.
- 12 JavaScript tools parsed; JSON, asmdefs and workflow YAML parsed.

Unity compilation, scene generation, TMP/uGUI runtime behavior, player builds,
iOS compilation and physical-device behavior remain pending on the connected PC.
These checks verify repository/package integrity, not a resolution of an unseen
Unity Console error. No Unity Editor was installed or run on the preparation machine.
