using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class MazeTileAssetCreator
{
    private const int TextureSize = 32;
    private const string Root = "Assets/Art/Maze";

    [MenuItem("Tools/Maze Runner/Create Starter Maze Tiles")]
    private static void CreateStarterTiles()
    {
        string[] outputPaths =
        {
            Root + "/Sprites/Wall.png",
            Root + "/Sprites/Pellet.png",
            Root + "/Sprites/AlarmBarrier.png",
            Root + "/Tiles/WallTile.asset",
            Root + "/Tiles/PelletTile.asset",
            Root + "/Tiles/AlarmBarrierTile.asset"
        };

        bool willOverwrite = false;
        foreach (string assetPath in outputPaths)
            if (File.Exists(ToFullPath(assetPath)))
            {
                willOverwrite = true;
                break;
            }

        if (willOverwrite && !EditorUtility.DisplayDialog(
                "Replace starter maze tiles?",
                "One or more starter tile assets already exist. Recreating them will replace those assets.",
                "Replace",
                "Cancel"))
            return;

        EnsureFolder("Assets/Art");
        EnsureFolder(Root);
        EnsureFolder(Root + "/Sprites");
        EnsureFolder(Root + "/Tiles");

        Sprite wallSprite = CreateSprite("Wall", WallPixel);
        Sprite pelletSprite = CreateSprite("Pellet", PelletPixel);
        Sprite barrierSprite = CreateSprite("AlarmBarrier", BarrierPixel);

        Tile wallTile = CreateTile("WallTile", wallSprite);
        CreateTile("PelletTile", pelletSprite);
        CreateTile("AlarmBarrierTile", barrierSprite);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = wallTile;
        EditorGUIUtility.PingObject(wallTile);
        Debug.Log("Created starter maze sprites and Tile assets under Assets/Art/Maze.");
    }

    private static Sprite CreateSprite(string assetName, Func<int, int, Color> pixelColor)
    {
        var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        for (int y = 0; y < TextureSize; y++)
        for (int x = 0; x < TextureSize; x++)
            texture.SetPixel(x, y, pixelColor(x, y));
        texture.Apply();

        string path = Root + "/Sprites/" + assetName + ".png";
        File.WriteAllBytes(ToFullPath(path), texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
            throw new InvalidOperationException("Unity did not create a texture importer for " + path);

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = TextureSize;
        importer.filterMode = FilterMode.Point;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
            throw new InvalidOperationException("Unity could not load the generated sprite at " + path);
        return sprite;
    }

    private static Tile CreateTile(string assetName, Sprite sprite)
    {
        string path = Root + "/Tiles/" + assetName + ".asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, path);
        }

        tile.sprite = sprite;
        tile.colliderType = Tile.ColliderType.None;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    private static Color WallPixel(int x, int y)
    {
        bool edge = x < 3 || y < 3 || x >= TextureSize - 3 || y >= TextureSize - 3;
        return edge ? new Color(0.28f, 0.53f, 0.95f) : new Color(0.08f, 0.2f, 0.58f);
    }

    private static Color PelletPixel(int x, int y)
    {
        float distance = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
        if (distance > 11f)
            return Color.clear;
        if (distance > 8.5f)
            return new Color(0.75f, 0.42f, 0.08f);
        if (x < 14 && y > 17 && distance < 3.5f)
            return new Color(1f, 1f, 0.78f);
        return new Color(1f, 0.82f, 0.25f);
    }

    private static Color BarrierPixel(int x, int y)
    {
        bool stripe = (x + y) % 12 < 6;
        return stripe ? new Color(0.95f, 0.16f, 0.08f) : new Color(0.2f, 0.04f, 0.04f);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string folderName = Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, folderName);
    }

    private static string ToFullPath(string assetPath)
    {
        return Path.Combine(Directory.GetCurrentDirectory(), assetPath);
    }
}
