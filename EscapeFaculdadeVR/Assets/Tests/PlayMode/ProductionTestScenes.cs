using System;
using System.IO;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
#endif

// Register scenes before entering Play Mode: changing Build Settings during a
// running test does not update Unity's runtime scene lookup table.
public class ProductionTestScenes : IPrebuildSetup, IPostBuildCleanup
{
#if UNITY_EDITOR
    private const string Key = "EscapeFaculdade.ProductionTestScenes";
#endif

    public void Setup()
    {
#if UNITY_EDITOR
        if (!string.IsNullOrEmpty(SessionState.GetString(Key, ""))) return;
        // EditorBuildSettingsScene is not JsonUtility serializable; store paths
        // and enabled states explicitly to preserve the user's build scene list.
        var lines = new System.Collections.Generic.List<string>();
        foreach (var scene in EditorBuildSettings.scenes)
            lines.Add((scene.enabled ? "1" : "0") + scene.path);
        SessionState.SetString(Key, string.Join("\n", lines));
        const string final = "Assets/_EscapeFaculdade/Scenes/Game.unity";
        const string pilot = "Assets/_EscapeFaculdade/Scenes/Game_ArtPilot.unity";
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity", true),
            new EditorBuildSettingsScene(File.Exists(final) ? final : File.Exists(pilot) ? pilot : "Assets/_EscapeFaculdade/Scenes/Game_Graybox.unity", true)
        };
#endif
    }

    public void Cleanup()
    {
#if UNITY_EDITOR
        string saved = SessionState.GetString(Key, "");
        if (string.IsNullOrEmpty(saved)) return;
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();
        foreach (string line in saved.Split('\n'))
            if (line.Length > 1) scenes.Add(new EditorBuildSettingsScene(line.Substring(1), line[0] == '1'));
        EditorBuildSettings.scenes = scenes.ToArray();
        SessionState.EraseString(Key);
#endif
    }
}
