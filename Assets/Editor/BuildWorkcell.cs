using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class BuildWorkcell
{
    [MenuItem("Tools/Robot/Build")]
    public static void Run()
    {
        Build(false);
    }

    [MenuItem("Tools/Robot/Build ARM64")]
    public static void RunArm64()
    {
        Build(true);
    }

    // Regenerate the supplied scene and build the selected architecture.
    static void Build(bool arm)
    {
        UnityEditor.WindowsStandalone.UserBuildSettings.architecture = arm ? UnityEditor.Build.OSArchitecture.ARM64 : UnityEditor.Build.OSArchitecture.x64;
        var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var c = new GameObject("Camera").AddComponent<Camera>();
        c.transform.position = new Vector3(7, 6, -8);
        c.transform.LookAt(new Vector3(0, 2, 0));
        var l = new GameObject("Light").AddComponent<Light>();
        l.type = LightType.Directional;
        l.transform.rotation = Quaternion.Euler(45, -30, 0);
        new GameObject("Workstation").AddComponent<Workcell>();
        EditorSceneManager.SaveScene(s, "Assets/Workcell.unity");
        System.IO.Directory.CreateDirectory(Application.dataPath + (arm ? "/../Build-ARM64" : "/../Build"));
        var r = BuildPipeline.BuildPlayer(new[] { "Assets/Workcell.unity" }, Application.dataPath + (arm ? "/../Build-ARM64/RobotWorkcell.exe" : "/../Build/RobotWorkcell.exe"), BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Build failed");
    }
}

