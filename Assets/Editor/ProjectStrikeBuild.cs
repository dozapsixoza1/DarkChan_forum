using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.Build.Reporting;
using DZX;
using System.IO;

namespace ProjectStrike.Editor
{
    public static class ProjectStrikeBuild
    {
        [MenuItem("DZX/Build Android APK")]
        public static void BuildAndroid()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("DZXGame");
            root.AddComponent<DZXGameBootstrap>();
            const string scenePath = "Assets/Scenes/DZXGameplay.unity";
            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

            PlayerSettings.productName = "Dead Zone X";
            PlayerSettings.companyName = "DZX Studio";
            PlayerSettings.applicationIdentifier = "com.dzx.mobile";
            PlayerSettings.bundleVersion = "0.2.0";
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.stripEngineCode = true;

            Directory.CreateDirectory("Builds");
            var options = new BuildPlayerOptions {
                scenes = new[] { scenePath },
                locationPathName = "Builds/DZX-Android.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("DZX Android build failed: " + report.summary.result);
            Debug.Log("DZX_APK=" + options.locationPathName);
        }
    }
}