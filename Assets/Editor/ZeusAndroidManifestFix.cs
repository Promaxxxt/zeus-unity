#if UNITY_ANDROID
using System.IO;
using System.Text.RegularExpressions;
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

        if (!xml.Contains("android.permission.RECORD_AUDIO"))
            xml = xml.Replace("<application", "    <uses-permission android:name=\"android.permission.RECORD_AUDIO\" />\n    <application");
        if (!xml.Contains("android.permission.MODIFY_AUDIO_SETTINGS"))
            xml = xml.Replace("<application", "    <uses-permission android:name=\"android.permission.MODIFY_AUDIO_SETTINGS\" />\n    <application");

        xml = xml.Replace("android:resizeableActivity=\"false\"", "android:resizeableActivity=\"true\"");
        if (!Regex.IsMatch(xml, "<application[^>]*android:resizeableActivity="))
            xml = xml.Replace("<application", "<application android:resizeableActivity=\"true\"");

        xml = Regex.Replace(xml, "<activity\\b([^>]*)>", delegate(Match m)
        {
            string attrs = m.Groups[1].Value;
            if (!attrs.Contains("UnityPlayer")) return m.Value;
            if (!attrs.Contains("android:resizeableActivity="))
                attrs += " android:resizeableActivity=\"true\"";
            if (!attrs.Contains("android:supportsPictureInPicture="))
                attrs += " android:supportsPictureInPicture=\"true\"";
            if (attrs.Contains("android:configChanges=\""))
            {
                attrs = Regex.Replace(attrs, "android:configChanges=\"([^\"]*)\"", delegate(Match cm)
                {
                    string v = cm.Groups[1].Value;
                    string[] keys = new string[] { "screenSize", "smallestScreenSize", "screenLayout", "orientation", "keyboardHidden", "uiMode" };
                    for (int i = 0; i < keys.Length; i++)
                    {
                        if (!v.Contains(keys[i])) v += "|" + keys[i];
                    }
                    return "android:configChanges=\"" + v + "\"";
                });
            }
            return "<activity" + attrs + ">";
        });

        File.WriteAllText(manifestPath, xml);
        Debug.Log("[ZeusAndroidManifestFix] Injected Mic + MultiWindow/PiP flags into AndroidManifest.xml");
    }
}
#endif
