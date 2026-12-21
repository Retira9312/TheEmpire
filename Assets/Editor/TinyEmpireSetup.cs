using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TinyEmpire;

public static class TinyEmpireSetup
{
    [MenuItem("Tiny Empire/Create Playable Scene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Tiny Empire Game"); root.AddComponent<TinyEmpireGame>();
        EditorSceneManager.SaveScene(scene, "Assets/TinyEmpire/Scenes/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/TinyEmpire/Scenes/Main.unity", true) };
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("Tiny Empire scene created. Press Play to run the vertical slice.");
    }
}
