using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.Build.Reporting;
using ProjectStrike;
using System.IO;

namespace ProjectStrike.Editor
{
    public static class ProjectStrikeBuild
    {
        [MenuItem("ProjectStrike/Build Android APK")]
        public static void BuildAndroid()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("ProjectStrikeLobby");
            root.AddComponent<ProjectStrikeLobby>();
            const string scenePath = "Assets/Scenes/Lobby.unity";
            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            PlayerSettings.productName = "ProjectStrike";
            PlayerSettings.companyName = "ProjectStrike Studio";
            PlayerSettings.applicationIdentifier = "com.projectstrike.mobile";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            var options = new BuildPlayerOptions {
                scenes = new[] { scenePath },
                locationPathName = "Builds/ProjectStrike.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            Directory.CreateDirectory("Builds");
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Android build failed: " + report.summary.result);
            Debug.Log("PROJECTSTRIKE_APK=" + options.locationPathName);
        }
    }
}
