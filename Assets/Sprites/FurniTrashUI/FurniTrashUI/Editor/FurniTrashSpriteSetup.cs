using UnityEditor;
using UnityEngine;
using System.IO;

public static class FurniTrashSpriteSetup
{
    [MenuItem("Tools/FurniTrash/Configure UI Sprites")]
    static void Configure()
    {
        const string folder = "Assets/Sprites/FurniTrashUI/FurniTrashUI/Sprites";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            Debug.LogError("Expected " + folder);
            return;
        }
        int count = 0;
        foreach (string id in AssetDatabase.FindAssets("t:Texture2D", new[] {folder}))
        {
            string path = AssetDatabase.GUIDToAssetPath(id);
            if (!path.EndsWith(".png")) continue;
            string n = Path.GetFileNameWithoutExtension(path);
            var t = (TextureImporter)AssetImporter.GetAtPath(path);
            t.textureType = TextureImporterType.Sprite;
            t.spriteImportMode = SpriteImportMode.Single;
            t.spritePixelsPerUnit = 100;
            t.filterMode = FilterMode.Point;
            t.mipmapEnabled = false;
            t.textureCompression = TextureImporterCompression.Uncompressed;
            t.alphaIsTransparency = true;
            t.npotScale = TextureImporterNPOTScale.None;
            int border = n == "Panel" ? 4 :
                n == "Inset" || n == "Track" || n.StartsWith("Slot") ||
                n.StartsWith("Action") || n.StartsWith("Square") || n.StartsWith("Close") ? 3 : 0;
            t.spriteBorder = Vector4.one * border;
            t.SaveAndReimport();
            count++;
        }
        Debug.Log("Configured " + count + " FurniTrash UI sprites.");
    }
}
