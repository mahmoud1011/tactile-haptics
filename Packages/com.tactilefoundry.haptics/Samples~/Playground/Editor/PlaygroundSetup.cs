using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TactileFoundry.Haptics.Samples.Editor
{
    public static class PlaygroundSetup
    {
        private const string ScenePath = "Assets/Scenes/TactilePlayground.unity";
        [MenuItem("Tools/Tactile Foundry/Create Playground Scene")]
        public static void CreateScene()
        {
            // TMP can resolve project or package settings outside Resources.
            if (TMPro.TMP_Settings.instance == null)
                throw new System.InvalidOperationException("TextMesh Pro could not resolve its settings. Check uGUI installation and Console errors.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("HapticsPlayground").AddComponent<HapticsPlayground>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        // Also callable from batch mode after the sample has been prepared.
        [MenuItem("Tools/Tactile Foundry/Build Android ARMv7 and ARM64 APK")]
        public static void BuildAndroid()
        {
            if (!File.Exists(ScenePath))
                throw new FileNotFoundException("Prepare and save the playground scene before building.", ScenePath);

            var android = UnityEditor.Build.NamedBuildTarget.Android;
            var company = PlayerSettings.companyName;
            var product = PlayerSettings.productName;
            var identifier = PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android);
            var minSdk = PlayerSettings.Android.minSdkVersion;
            var architectures = PlayerSettings.Android.targetArchitectures;
            var scriptingBackend = PlayerSettings.GetScriptingBackend(android);
            try
            {
                PlayerSettings.companyName = "Tactile Foundry";
                PlayerSettings.productName = "Tactile Haptics Playground";
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.tactilefoundry.haptics.playground.compat");
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
                PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
                Directory.CreateDirectory("Builds~");
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes = new[] { ScenePath }, locationPathName = "Builds~/tactile-playground-compat.apk",
                    target = BuildTarget.Android, options = BuildOptions.Development
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new System.InvalidOperationException("Android player build failed: " + report.summary.result);
            }
            finally
            {
                PlayerSettings.companyName = company;
                PlayerSettings.productName = product;
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, identifier);
                PlayerSettings.Android.minSdkVersion = minSdk;
                PlayerSettings.Android.targetArchitectures = architectures;
                PlayerSettings.SetScriptingBackend(android, scriptingBackend);
            }
        }
    }
}
