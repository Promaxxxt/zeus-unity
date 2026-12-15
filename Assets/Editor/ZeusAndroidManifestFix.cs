#if UNITY_ANDROID
using System.IO;
using UnityEditor.Android;
using UnityEngine;

public class ZeusAndroidManifestFix : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 999;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
        if (!File.Exists(manifestPath))
        {
            Debug.LogWarning("[ZeusAndroidManifestFix] AndroidManifest.xml not found at: " + manifestPath);
            return;
        }

        string xml = File.ReadAllText(manifestPath);
        bool changed = false;

        if (!xml.Contains("android.permission.RECORD_AUDIO"))
        {
            xml = xml.Replace("<application", "    <uses-permission android:name=\"android.permission.RECORD_AUDIO\" />\n    <application");
            changed = true;
        }
        if (!xml.Contains("android.permission.MODIFY_AUDIO_SETTINGS"))
        {
            xml = xml.Replace("<application", "    <uses-permission android:name=\"android.permission.MODIFY_AUDIO_SETTINGS\" />\n    <application");
            changed = true;
        }

        if (changed)
        {
            File.WriteAllText(manifestPath, xml);
            Debug.Log("[ZeusAndroidManifestFix] Injected RECORD_AUDIO & MODIFY_AUDIO_SETTINGS into AndroidManifest.xml");
        }
        else
        {
            Debug.Log("[ZeusAndroidManifestFix] RECORD_AUDIO already present in AndroidManifest.xml");
        }
    }
}
#endif
