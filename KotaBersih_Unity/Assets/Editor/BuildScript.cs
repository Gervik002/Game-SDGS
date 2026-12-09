using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

// Build otomatis: membuat scene utama lalu mem-build KotaBersih.exe (Windows 64-bit)
// Menu: KotaBersih > Build Windows EXE
// Command line: Unity.exe -batchmode -quit -projectPath <path> -executeMethod BuildScript.BuildWindows
public static class BuildScript
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    [MenuItem("KotaBersih/Siapkan Scene")]
    public static void PrepareScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        if (!File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(18, 22, 40, 255);
            camGo.transform.position = new Vector3(0, 0, -10);
            camGo.AddComponent<AudioListener>();
            new GameObject("GameManager").AddComponent<GameManager>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    [MenuItem("KotaBersih/Build Windows EXE")]
    public static void BuildWindows()
    {
        PrepareScene();

        PlayerSettings.companyName = "UNSRAT Teknik Informatika";
        PlayerSettings.productName = "Kota Bersih - Misi SDGs";
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.SplashScreen.backgroundColor = new Color32(18, 22, 40, 255);
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/icon.png");
        if (icon != null) PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { icon });

        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Build"));
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-buildOutput") outDir = args[i + 1];
        Directory.CreateDirectory(outDir);

        var opts = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = Path.Combine(outDir, "KotaBersih.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("KOTABERSIH_BUILD_RESULT: " + report.summary.result + " -> " + opts.locationPathName + " (" + report.summary.totalSize + " bytes)");
        if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
