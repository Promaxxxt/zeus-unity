using UnityEditor;

public class ZeusTexImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (assetPath.Contains("Assets/Resources/res/"))
        {
            TextureImporter ti = (TextureImporter)assetImporter;
            ti.isReadable = true;
            ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Compressed;
            ti.npotScale = TextureImporterNPOTScale.None;
        }
    }
}
