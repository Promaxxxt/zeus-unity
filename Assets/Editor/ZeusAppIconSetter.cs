using System.IO;
using System.Text;
using System.Xml;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
#if UNITY_ANDROID
using UnityEditor.Android;
#endif

public class ZeusAppIconSetter : IPreprocessBuildWithReport
#if UNITY_ANDROID
    , IPostGenerateGradleAndroidProject
#endif
{
    const string Asset = "Assets/Resources/zeus_app_icon.png";
    const string Tag = "[NroNatsIcon] ";
    public int callbackOrder => 1500;

    public void OnPreprocessBuild(BuildReport report)
    {
        PlayerSettings.productName = "NroNats";
        bool android = report.summary.platform == BuildTarget.Android;
        if (android && !File.Exists(Asset))
            throw new BuildFailedException(Tag + "Missing " + Asset);

        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(Asset);
        if (android && icon == null)
        {
            AssetDatabase.ImportAsset(Asset, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            icon = AssetDatabase.LoadAssetAtPath<Texture2D>(Asset);
        }
        if (icon == null)
        {
            if (android) throw new BuildFailedException(Tag + "Cannot import " + Asset);
            return;
        }

        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new Texture2D[] { icon }, IconKind.Any);
#if UNITY_ANDROID
        if (!android) return;
        SetSingleLayerIcons(AndroidPlatformIconKind.Legacy, icon);
        SetSingleLayerIcons(AndroidPlatformIconKind.Round, icon);
        Debug.Log(Tag + "Source " + Asset + " " + icon.width + "x" + icon.height);
#endif
    }

#if UNITY_ANDROID
    static void SetSingleLayerIcons(PlatformIconKind kind, Texture2D icon)
    {
        var slots = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
        if (slots == null || slots.Length == 0) return;
        foreach (var slot in slots) slot.SetTexture(icon, 0);
        PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, slots);
    }

    const string AndroidNs = "http://schemas.android.com/apk/res/android";
    const string LauncherIcon = "@mipmap/nronats_launcher";
    const string Resource = "nronats_launcher";

    static void Bind(XmlElement element)
    {
        element.SetAttribute("icon", AndroidNs, LauncherIcon);
        element.SetAttribute("roundIcon", AndroidNs, LauncherIcon);
    }

    static string ResourceFile(string main, string folder, string name)
    {
        string dir = Path.Combine(main, "res", folder);
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, name);
    }

    // Use the original PNG for the launcher, independently of Unity's cached
    // icon GUID and imported texture format. Only touch generated Gradle files.
    public void OnPostGenerateGradleAndroidProject(string path)
    {
        var library = new DirectoryInfo(path);
        string root = library.Name == "unityLibrary" ? library.Parent.FullName : library.FullName;
        string main = Path.Combine(root, "launcher", "src", "main");
        string manifest = Path.Combine(main, "AndroidManifest.xml");
        if (!File.Exists(manifest))
            throw new BuildFailedException(Tag + "Launcher manifest missing: " + manifest);

        byte[] png = File.ReadAllBytes(Asset);
        if (png.Length < 33 || png[0] != 137 || png[1] != 80 || png[2] != 78 || png[3] != 71 ||
            png[4] != 13 || png[5] != 10 || png[6] != 26 || png[7] != 10)
            throw new BuildFailedException(Tag + "Invalid PNG or Git LFS pointer: " + Asset);

        var doc = new XmlDocument { XmlResolver = null };
        doc.Load(manifest);
        var app = doc.SelectSingleNode("/manifest/application") as XmlElement;
        if (app == null) throw new BuildFailedException(Tag + "Launcher application element missing.");
        Bind(app);
        var ns = new XmlNamespaceManager(doc.NameTable);
        ns.AddNamespace("a", AndroidNs);
        foreach (XmlElement activity in app.SelectNodes(
            "*[self::activity or self::activity-alias][intent-filter/category[@a:name='android.intent.category.LAUNCHER']]", ns))
            Bind(activity);

        File.WriteAllBytes(ResourceFile(main, "mipmap-nodpi", Resource + ".png"), png);
        File.WriteAllBytes(ResourceFile(main, "drawable-nodpi", "nronats_art.png"), png);
        // Fit the original square artwork into the central 72dp of a 108dp adaptive layer.
        const string adaptive =
            "<adaptive-icon xmlns:android=\"" + AndroidNs + "\">\n" +
            "  <background><shape android:shape=\"rectangle\"><solid android:color=\"#21142B\"/></shape></background>\n" +
            "  <foreground><inset android:inset=\"16.67%\" android:drawable=\"@drawable/nronats_art\"/></foreground>\n" +
            "</adaptive-icon>\n";
        File.WriteAllText(ResourceFile(main, "mipmap-anydpi-v26", Resource + ".xml"),
                          adaptive, new UTF8Encoding(false));
        doc.Save(manifest);
        doc.Load(manifest);
        var saved = (XmlElement)doc.SelectSingleNode("/manifest/application");
        if (saved.GetAttribute("icon", AndroidNs) != LauncherIcon ||
            saved.GetAttribute("roundIcon", AndroidNs) != LauncherIcon)
            throw new BuildFailedException(Tag + "Could not bind the launcher icon.");
        Debug.Log(Tag + "Launcher ready: legacy, round, adaptive; " + png.Length + " PNG bytes.");
    }
#endif
}
