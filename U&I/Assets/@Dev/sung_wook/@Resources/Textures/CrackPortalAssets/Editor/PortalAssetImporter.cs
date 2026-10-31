using System;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

// Put the complete CrackPortalAssets folder inside Assets, then run the menu.
public static class PortalAssetImporter
{
    [MenuItem("Tools/Crack Portal/Prepare Images")]
    public static void PrepareImages()
    {
        string[] matches = AssetDatabase.FindAssets("PortalAssetImporter t:MonoScript");
        if (matches.Length == 0) return;
        string script = AssetDatabase.GUIDToAssetPath(matches[0]);
        string folder = System.IO.Path.GetDirectoryName(
            System.IO.Path.GetDirectoryName(script)).Replace('\\', '/');

        Import(folder + "/PortalMask.png", false);
        Import(folder + "/PortalEdge.png", false);
        Import(folder + "/CrackFrames.png", true);
        Debug.Log("Portal images prepared. Expand CrackFrames.png to assign Crack_01 through Crack_04.");
    }

    private static void Import(string path, bool sheet)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("Missing portal image: " + path);
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = sheet ? SpriteImportMode.Multiple : SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.filterMode = FilterMode.Point;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = 2048;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spritePivot = new Vector2(0.5f, 0.5f);
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();

        if (!sheet) return;

        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        int w = texture.width / 2;
        int h = texture.height / 2;
        var factories = new SpriteDataProviderFactories();
        factories.Init();
        var provider = factories.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();
        var previous = provider.GetSpriteRects();
        var rects = new SpriteRect[4];
        for (int i = 0; i < 4; i++)
        {
            string name = "Crack_0" + (i + 1);
            var existing = Array.Find(previous, r => r.name == name);
            rects[i] = new SpriteRect
            {
                name = name,
                rect = new Rect((i % 2) * w, (1 - i / 2) * h, w, h),
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f),
                spriteID = existing != null ? existing.spriteID : GUID.Generate()
            };
        }
        provider.SetSpriteRects(rects);
        var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (names != null)
            names.SetNameFileIdPairs(Array.ConvertAll(rects,
                r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        provider.Apply();
        importer.SaveAndReimport();
    }
}
