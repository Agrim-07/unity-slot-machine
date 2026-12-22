using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

/// <summary>Slices the company's button sheets into one sprite per button state.</summary>
public static class ButtonSheetSlicer
{
    private const string ArtFolder = "Assets/UI/Art/";
    private const int CellSize = 256;

    // Order of the states on the sheets, from top to bottom.
    private static readonly string[] States = { "normal", "hover", "pressed", "disabled" };

    [MenuItem("Tools/Slot Machine/Slice Button Sheets")]
    public static void SliceAll()
    {
        SliceColumn("slot_machine_buttons-02.png", "close");
        SliceColumn("slot_machine_buttons-03.png", "right");
        SliceColumn("slot_machine_buttons-04.png", "left");
        SliceYesNo();
        AssetDatabase.SaveAssets();
    }

    private static void SliceColumn(string file, string prefix)
    {
        var rects = new Dictionary<string, Rect>();
        for (int i = 0; i < States.Length; i++)
        {
            // Unity measures from the bottom, so the top state has the highest y.
            float y = (States.Length - 1 - i) * CellSize;
            rects.Add(prefix + "_" + States[i], new Rect(0, y, CellSize, CellSize));
        }
        Slice(file, rects);
    }

    private static void SliceYesNo()
    {
        // Measured from the art. This sheet has no disabled state.
        float[] rowY = { 465, 274, 83 };
        var rects = new Dictionary<string, Rect>();
        for (int i = 0; i < rowY.Length; i++)
        {
            rects.Add("yes_" + States[i], new Rect(70, rowY[i], 371, 142));
            rects.Add("no_" + States[i], new Rect(548, rowY[i], 371, 142));
        }
        Slice("Yes_No_Btn.png", rects);
    }

    private static void Slice(string file, Dictionary<string, Rect> rects)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(ArtFolder + file);
        importer.spriteImportMode = SpriteImportMode.Multiple;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();

        // Reuse existing IDs so that running this again keeps button references intact.
        var oldIds = provider.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);
        SpriteRect[] sprites = rects.Select(pair => new SpriteRect
        {
            name = pair.Key,
            rect = pair.Value,
            alignment = SpriteAlignment.Center,
            pivot = new Vector2(0.5f, 0.5f),
            spriteID = oldIds.TryGetValue(pair.Key, out GUID id) ? id : GUID.Generate()
        }).ToArray();

        provider.SetSpriteRects(sprites);
        provider.GetDataProvider<ISpriteNameFileIdDataProvider>()
            .SetNameFileIdPairs(sprites.Select(s => new SpriteNameFileIdPair(s.name, s.spriteID)));
        provider.Apply();
        importer.SaveAndReimport();

        Debug.Log($"Sliced {file}: {sprites.Length} sprites");
    }
}
