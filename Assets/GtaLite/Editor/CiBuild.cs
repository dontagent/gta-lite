using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class CiBuild
{
    private const string ScenePath = "Assets/Scenes/GtaLiteCity.unity";

    // Invoke with: -buildTarget win64 -executeMethod CiBuild.Run -out Builds/GtaLite/GtaLite.exe
    public static void Run()
    {
        string[] args = Environment.GetCommandLineArgs();
        string outPath = ArgValue(args, "-out", "Builds/GtaLite/GtaLite.exe");

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        CityBuilder.BuildCity();

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outPath,
            target = EditorUserBuildSettings.activeBuildTarget,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[CiBuild] FAILED: {summary.totalErrors} errors, result={summary.result}");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[CiBuild] OK -> {outPath} ({summary.totalSize} bytes)");
        EditorApplication.Exit(0);
    }

    private static int IndexOf(string[] args, string key) =>
        Array.FindIndex(args, a => string.Equals(a, key, StringComparison.OrdinalIgnoreCase));

    private static string ArgValue(string[] args, string key, string fallback)
    {
        int index = IndexOf(args, key);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
    }
}
