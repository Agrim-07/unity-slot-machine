using UnityEditor;

/// <summary>
/// Applies 2D sprite settings to game art the first time it is imported.
/// Later manual changes, such as slicing, are left untouched.
/// </summary>
public class ArtImportSettings : AssetPostprocessor
{
    private const string ArtFolder = "Assets/UI/Art/";

    private void OnPreprocessTexture()
    {
        TextureImporter importer = (TextureImporter)assetImporter;

        if (!assetPath.StartsWith(ArtFolder) || !importer.importSettingsMissing)
        {
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
