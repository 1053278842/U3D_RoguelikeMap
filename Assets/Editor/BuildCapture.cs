using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 构建带 CaptureDriver 的场景，用于录 GIF。
/// 项目根目录放 capture_scene.txt（场景路径）和 capture_name.txt（exe 名）。
/// </summary>
public static class BuildCapture
{
    [MenuItem("Build/Capture Windows x64")]
    public static void BuildWithCapture()
    {
        string root = Path.GetDirectoryName(Application.dataPath);
        string scene = File.ReadAllText(Path.Combine(root, "capture_scene.txt")).Trim();
        string name = File.ReadAllText(Path.Combine(root, "capture_name.txt")).Trim();

        Scene s = EditorSceneManager.OpenScene(scene);
        if (GameObject.Find("CaptureDriver") == null)
        {
            var go = new GameObject("CaptureDriver");
            go.AddComponent<CaptureDriver>();
        }
        EditorSceneManager.SaveScene(s, "Assets/Scenes/CaptureScene.unity");

        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.runInBackground = true;

        Directory.CreateDirectory("Build");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/CaptureScene.unity" },
            locationPathName = "Build/" + name + ".exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Capture build result: " + report.summary.result);
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}