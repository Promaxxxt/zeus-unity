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

        string backend = (Environment.GetEnvironmentVariable("ZEUS_BACKEND") ?? "il2cpp").Trim().ToLowerInvariant();
        string arch = (Environment.GetEnvironmentVariable("ZEUS_ARCH") ?? "arm64").Trim().ToLowerInvariant();
        string outTag;

        if (backend == "mono")
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.Mono2x);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7;
            outTag = "mono-armv7";
        }
        else
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSize);
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, Il2CppCompilerConfiguration.Release);
            if (arch == "all")
            {
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
                outTag = "il2cpp-all";
            }
            else
            {
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
                outTag = "il2cpp-arm64";
            }
        }

        EditorUserBuildSettings.buildAppBundle = false;

        string outDir = "build/Android";
        Directory.CreateDirectory(outDir);
        string apkPath = Path.Combine(outDir, $"ZeusNRO-{outTag}.apk");

        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.CompressWithLz4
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

    public static void BuildWindows()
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
            Debug.LogError("[ZeusAutoBuild] Khong tim thay scene nao de build PC!");
            EditorApplication.Exit(1);
            return;
        }

        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1024;
        PlayerSettings.defaultScreenHeight = 600;
        PlayerSettings.resizableWindow = true;

        string outDir = "build/Windows";
        Directory.CreateDirectory(outDir);
        string exePath = Path.Combine(outDir, "NroNats.exe");

        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.CompressWithLz4
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[ZeusAutoBuild] Build PC that bai: {report.summary.result}");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[ZeusAutoBuild] Build PC thanh cong: {exePath} ({report.summary.totalSize} bytes)");
    }

    public static void BuildIOS()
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
            Debug.LogError("[ZeusAutoBuild] Khong tim thay scene nao de build iOS!");
            EditorApplication.Exit(1);
            return;
        }

        if (int.TryParse(Environment.GetEnvironmentVariable("ZEUS_VERSION_CODE"), out int vCode) && vCode > 0)
        {
            PlayerSettings.iOS.buildNumber = vCode.ToString();
        }

        PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        PlayerSettings.iOS.targetOSVersionString = "13.0";
        if (string.IsNullOrEmpty(PlayerSettings.iOS.microphoneUsageDescription))
            PlayerSettings.iOS.microphoneUsageDescription = "NroNats su dung micro cho tinh nang am thanh trong game.";
        if (string.IsNullOrEmpty(PlayerSettings.iOS.cameraUsageDescription))
            PlayerSettings.iOS.cameraUsageDescription = "NroNats su dung camera khi nguoi choi cho phep.";
        if (string.IsNullOrEmpty(PlayerSettings.iOS.locationUsageDescription))
            PlayerSettings.iOS.locationUsageDescription = "NroNats su dung vi tri khi nguoi choi cho phep.";
        PlayerSettings.SetArchitecture(NamedBuildTarget.iOS, 1); // ARM64

        string outDir = "build/iOS";
        Directory.CreateDirectory(outDir);

        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outDir,
            target = BuildTarget.iOS,
            options = BuildOptions.CompressWithLz4
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[ZeusAutoBuild] Build iOS that bai: {report.summary.result}");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[ZeusAutoBuild] Export Xcode iOS thanh cong: {outDir} ({report.summary.totalSize} bytes)");
    }

    public static void BuildWebGL()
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
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;

        string outDir = "build/WebGL";
        Directory.CreateDirectory(outDir);

        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[ZeusAutoBuild] Build WebGL that bai: {report.summary.result}");
            EditorApplication.Exit(1);
            return;
        }
        Debug.Log($"[ZeusAutoBuild] Build WebGL thanh cong: {outDir} ({report.summary.totalSize} bytes)");
    }
}
