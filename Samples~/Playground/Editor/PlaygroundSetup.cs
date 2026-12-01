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
            if (Resources.Load<TMPro.TMP_Settings>("TMP Settings") == null)
                throw new System.InvalidOperationException("Import TMP Essentials from Window > TextMeshPro before creating the playground.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("HapticsPlayground").AddComponent<HapticsPlayground>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        // Batch entry points for the dedicated development project only.
        public static void BuildAndroid()
        {
            CreateScene();
            PlayerSettings.companyName = "Tactile Foundry";
            PlayerSettings.productName = "Tactile Haptics Playground";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.tactilefoundry.haptics.playground");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            Directory.CreateDirectory("Builds");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { ScenePath }, locationPathName = "Builds/tactile-playground.apk",
                target = BuildTarget.Android, options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.InvalidOperationException("Android player build failed: " + report.summary.result);
        }
    }
}
