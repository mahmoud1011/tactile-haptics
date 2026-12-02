# Development project

Development Editor: **6000.5.8f1**, matching the committed Unity project settings. This is a project scaffold, not a Unity-verified project.
Unity generates its remaining default settings on first open. It intentionally has
no cloud services, rendering-pipeline dependencies or analytics integrations.

From the repository root, run `node tools~/prepare-dev.mjs`. Open this directory in
the pinned Editor, wait for package resolution, import **TMP Essentials** from
Window > TextMeshPro, then choose **Tools > Tactile Foundry >
Create Playground Scene**. Run the package tests in Test Runner (EditMode).

The project manifest uses a local package reference resolved relative to its Packages
directory. The sample copy under Assets is generated and ignored; edit Samples~ in
the package, then run `node tools~/prepare-dev.mjs --refresh` to overwrite the
generated sample files after pulling changes. Close the Editor while refreshing;
custom edits belong in Samples~/Playground. Unrelated destination files are retained.

For Android, install Android Build Support on the Unity machine, switch the build
target, and use `TactileFoundry.Haptics.Samples.Editor.PlaygroundSetup.BuildAndroid`
as a batch `-executeMethod` entry point. The output is `Builds/tactile-playground.apk`.
Set Active Input Handling to Input Manager or Both for the default development setup.
The sample can also select InputSystemUIInputModule when that package is installed.

Before trusting results, validate normal Play Mode and disabled domain reload, sample
import in a clean project, player builds, phone layout and physical feedback.
