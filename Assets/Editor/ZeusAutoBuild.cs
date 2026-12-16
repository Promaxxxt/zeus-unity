using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ZeusAutoBuild
{
    private static void EnsureVfxAssetsImported()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        string[] dirs = {
            "Assets/Resources/res/x1/DanhHieu", "Assets/Resources/res/x2/DanhHieu", "Assets/Resources/res/x3/DanhHieu", "Assets/Resources/res/x4/DanhHieu",
            "Assets/Resources/res/x1/HonCot", "Assets/Resources/res/x2/HonCot", "Assets/Resources/res/x3/HonCot", "Assets/Resources/res/x4/HonCot",
            "Assets/Resources/res/x1/ZeusUI", "Assets/Resources/res/x2/ZeusUI", "Assets/Resources/res/x3/ZeusUI", "Assets/Resources/res/x4/ZeusUI",
            "Assets/Resources/res/x1/VoHon", "Assets/Resources/res/x2/VoHon", "Assets/Resources/res/x3/VoHon", "Assets/Resources/res/x4/VoHon",
            "Assets/Resources/res/x1/ParallaxBg", "Assets/Resources/res/x2/ParallaxBg", "Assets/Resources/res/x3/ParallaxBg", "Assets/Resources/res/x4/ParallaxBg"
        };
        int forced = 0;
        foreach (string d in dirs)
        {
            if (!Directory.Exists(d)) continue;
            string[] files = Directory.GetFiles(d, "*.png", SearchOption.AllDirectories);
            foreach (string f in files)
            {
                string ap = f.Replace("\\", "/");
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(ap) == null)
                {
                    AssetDatabase.ImportAsset(ap, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                    forced++;
                }
            }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        string vfxRes = File.Exists("Assets/Resources/res/x4/DanhHieu/dh_1_f0.png") ? "res/x4" : "res/x2";
        int okDh = 0, okHc = 0;
        for (int i = 0; i < 12; i++)
        {
            if (Resources.Load<Texture2D>(vfxRes + "/DanhHieu/dh_1_f" + i) != null) okDh++;
            if (Resources.Load<Texture2D>(vfxRes + "/HonCot/hc_1_f" + i) != null) okHc++;
        }
        Debug.Log("[ZeusAutoBuild] VFX Import Check: forced=" + forced + " dh_1=" + okDh + "/12 hc_1=" + okHc + "/12");
        int okPx = 0;
        for (int i = 0; i < 4; i++)
        {
            if (Resources.Load<Texture2D>(vfxRes + "/ParallaxBg/sd_gate/L" + i) != null) okPx++;
            if (Resources.Load<Texture2D>(vfxRes + "/ParallaxBg/sd_divinecore/L" + i) != null) okPx++;
        }
        if (Resources.Load<Texture2D>(vfxRes + "/ParallaxBg/sd_fx/fg_divinecore") != null) okPx++;
        Debug.Log("[ZeusAutoBuild] ParallaxBg Check: " + okPx + "/9");
        if (okDh < 12 || okHc < 8 || okPx < 9)
        {
            Debug.LogError("[ZeusAutoBuild] THIEU FRAME VFX! Dung build ngay.");
            EditorApplication.Exit(1);
        }
    }

    private static void EnsureSfxAssetsImported()
    {
        string sfxDir = "Assets/Resources/ZeusSfx";
        if (!Directory.Exists(sfxDir))
        {
            Debug.LogError("[ZeusAutoBuild] KHONG THAY THU MUC " + sfxDir);
            EditorApplication.Exit(1);
            return;
        }
        string[] wavs = Directory.GetFiles(sfxDir, "*.wav", SearchOption.TopDirectoryOnly);
        int imported = 0;
        foreach (string f in wavs)
        {
            string ap = f.Replace("\\", "/");
            AssetDatabase.ImportAsset(ap, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            AudioImporter ai = AssetImporter.GetAtPath(ap) as AudioImporter;
            if (ai != null)
            {
                ai.forceToMono = true;
                ai.loadInBackground = false;
                AudioImporterSampleSettings s = ai.defaultSampleSettings;
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.PCM;
                ai.defaultSampleSettings = s;
                ai.SetOverrideSampleSettings("Android", s);
                ai.SaveAndReimport();
                imported++;
            }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        string[] required = {
            "vh_sfx_1_vankiem", "vh_sfx_2_heavy_slam", "vh_sfx_3_hammer_combo",
            "vh_sfx_4_rabbit_claw", "vh_sfx_5_shadow_sword", "vh_sfx_6_cuubao_angel",
            "vh_sfx_7_beast_roar"
        };
        int ok = 0;
        foreach (string r in required)
        {
            AudioClip c = Resources.Load<AudioClip>("ZeusSfx/" + r);
            if (c != null) ok++;
            else Debug.LogError("[ZeusAutoBuild] THIEU SFX: ZeusSfx/" + r);
        }
        Debug.Log("[ZeusAutoBuild] SFX Check: imported=" + imported + " loaded=" + ok + "/7");
        if (ok < 7)
        {
            Debug.LogError("[ZeusAutoBuild] THIEU AM THANH VO HON! Dung build ngay.");
            EditorApplication.Exit(1);
        }
    }

    public static void BuildAndroid()
    {
        EnsureVfxAssetsImported();
        EnsureSfxAssetsImported();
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
        EnsureVfxAssetsImported();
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
        EnsureVfxAssetsImported();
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
        EnsureVfxAssetsImported();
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
