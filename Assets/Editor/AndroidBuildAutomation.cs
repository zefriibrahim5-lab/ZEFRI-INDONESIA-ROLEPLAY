#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidBuildAutomation
{
    [MenuItem("ZEFRI/Android/Build APK")]
    public static void BuildApk()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(
            BuildTargetGroup.Android, BuildTarget.Android);

        string[] scenes = { "Assets/Scenes/MainCity.unity" };
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/ZEFRI_INDONESIA_ROLEPLAY.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            Debug.LogError("ZEFRI APK build failed: " + report.summary.result);
        else
            Debug.Log("ZEFRI APK created: " + options.locationPathName);
    }
}
#endif
