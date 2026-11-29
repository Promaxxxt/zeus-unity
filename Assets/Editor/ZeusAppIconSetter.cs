using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class ZeusAppIconSetter : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        // Doi ten app Android thanh NroNats
        PlayerSettings.productName = "NroNats";

        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/zeus_app_icon.png");
        if (icon == null) return;

        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new Texture2D[] { icon }, IconKind.Any);

        int[] sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Android, IconKind.Any);
        if (sizes != null && sizes.Length > 0)
        {
            Texture2D[] icons = new Texture2D[sizes.Length];
            for (int i = 0; i < sizes.Length; i++) icons[i] = icon;
            PlayerSettings.SetIcons(NamedBuildTarget.Android, icons, IconKind.Any);
        }
        Debug.Log("[ZeusAppIconSetter] Applied productName='NroNats' and Super Saiyan Goku APK icon!");
    }
}
