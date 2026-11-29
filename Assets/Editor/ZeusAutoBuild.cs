using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ZeusAutoBuild
{
    public static void BuildAndroid()
    {
        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            scenes = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToArray();
        }

        if (scenes.Length == 0)
        {
            Debug.LogError("[ZeusAutoBuild] Khong tim thay scene nao de build!");
            EditorApplication.Exit(1);
            return;
        }

        if (int.TryParse(Environment.GetEnvironmentVariable("ZEUS_VERSION_CODE"), out int vCode) && vCode > 0)
        {
            PlayerSettings.Android.bundleVersionCode = vCode;
        }

        string arch = (Environment.GetEnvironmentVariable("ZEUS_ARCH") ?? "arm64").Trim().ToLowerInvariant();
        if (arch == "all")
        {
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        }
        else
        {
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        }

        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSize);
        EditorUserBuildSettings.buildAppBundle = false;

        string outDir = "build/Android";
        Directory.CreateDirectory(outDir);
        string apkPath = Path.Combine(outDir, $"ZeusNRO-{arch}.apk");

        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[ZeusAutoBuild] Build that bai: {report.summary.result}");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[ZeusAutoBuild] Build thanh cong: {apkPath} ({report.summary.totalSize} bytes)");
    }
}
