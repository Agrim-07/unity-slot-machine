using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Creates the symbol and payout assets, then checks the odds and the RNG.</summary>
public static class GameDataBuilder
{
    private const string DataFolder = "Assets/Data";

    [MenuItem("Tools/Slot Machine/Build Game Data")]
    public static void Build()
    {
        Directory.CreateDirectory(DataFolder);
        AssetDatabase.Refresh();

        SymbolData[] symbols =
        {
            CreateSymbol("Seven", "slot-symbol1", 25),
            CreateSymbol("Cherry", "slot-symbol2", 8),
            CreateSymbol("Bell", "slot-symbol3", 12),
            CreateSymbol("BAR", "slot-symbol4", 18)
        };

        PayoutTable table = LoadOrCreate<PayoutTable>("PayoutTable");
        var serialized = new SerializedObject(table);
        SerializedProperty list = serialized.FindProperty("symbols");
        list.arraySize = symbols.Length;
        for (int i = 0; i < symbols.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = symbols[i];
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();

        Report(table);
    }

    private static SymbolData CreateSymbol(string name, string spriteFile, int multiplier)
    {
        SymbolData symbol = LoadOrCreate<SymbolData>(name);
        var serialized = new SerializedObject(symbol);
        serialized.FindProperty("displayName").stringValue = name;
        serialized.FindProperty("sprite").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/UI/Art/{spriteFile}.png");
        serialized.FindProperty("payoutMultiplier").intValue = multiplier;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return symbol;
    }

    private static T LoadOrCreate<T>(string name) where T : ScriptableObject
    {
        string path = $"{DataFolder}/{name}.asset";
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }

    // Tries every possible three-reel result to get the exact odds, then samples the RNG.
    private static void Report(PayoutTable table)
    {
        int count = table.Symbols.Count;
        int wins = 0;
        int paid = 0;
        foreach (SymbolData a in table.Symbols)
        foreach (SymbolData b in table.Symbols)
        foreach (SymbolData c in table.Symbols)
        {
            int win = table.Evaluate(new[] { a, b, c }, 1);
            paid += win;
            if (win > 0) wins++;
        }

        float total = count * count * count;
        Debug.Log($"RESULT return {paid / total:P1}, hit rate {wins / total:P1}");

        var random = new SecureRandomService();
        var tally = new int[count];
        for (int i = 0; i < 40000; i++)
        {
            tally[random.Next(count)]++;
        }
        Debug.Log($"RESULT rng tally {string.Join(", ", tally)}");
    }
}
