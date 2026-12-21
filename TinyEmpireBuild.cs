using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using TinyEmpire;

public static class TinyEmpireBuild
{
    public static void BuildAndroid()
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            throw new System.Exception("Could not switch active build target to Android. Install Android Build Support in Unity Hub.");
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToList();
        if (!scenes.Contains("Assets/TinyEmpire/Scenes/Main.unity"))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Tiny Empire Game"); root.AddComponent<TinyEmpireGame>();
            System.IO.Directory.CreateDirectory("Assets/TinyEmpire/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/TinyEmpire/Scenes/Main.unity");
            scenes = new System.Collections.Generic.List<string> { "Assets/TinyEmpire/Scenes/Main.unity" };
            EditorBuildSettings.scenes = scenes.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
        }
        var options = new BuildPlayerOptions { scenes = scenes.ToArray(), locationPathName = "Build/TinyEmpire.apk", target = BuildTarget.Android, options = BuildOptions.None };
        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result + "; errors=" + report.summary.totalErrors);
        Debug.Log("APK created at Build/TinyEmpire.apk");
    }
}
