using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds the panels, buttons and popup around the machine.</summary>
public static class UiBuilder
{
    private const string ArtFolder = "Assets/UI/Art/";

    public static void Build(Transform canvas, SlotMachine machine)
    {
        var manager = new GameObject("UIManager").AddComponent<UIManager>();
        Set(manager, "machine", machine);

        BuildPaytable(canvas);

        Set(manager, "creditsText", Panel(canvas, "Credits", new Vector2(765f, 260f)));
        Set(manager, "betText", Panel(canvas, "Bet", new Vector2(765f, 60f)));
        Set(manager, "decreaseButton", SpriteButton(canvas, "BetDown", "slot_machine_buttons-04.png",
            "left", new Vector2(680f, -100f), new Vector2(130f, 130f), true));
        Set(manager, "increaseButton", SpriteButton(canvas, "BetUp", "slot_machine_buttons-03.png",
            "right", new Vector2(850f, -100f), new Vector2(130f, 130f), true));
        Set(manager, "messageText", Label(canvas, "Message", new Vector2(765f, -270f),
            new Vector2(360f, 140f), 44));
        Set(manager, "restartButton", SpriteButton(canvas, "Restart", "slot_machine_buttons-02.png",
            "close", new Vector2(860f, 450f), new Vector2(120f, 120f), true));

        BuildPopup(canvas, manager);
    }

    private static void BuildPaytable(Transform canvas)
    {
        Image panel = Picture(canvas, "Paytable", Load("popup.png"), new Vector2(-695f, 0f), new Vector2(500f, 700f));
        Label(panel.transform, "Title", new Vector2(0f, 230f), new Vector2(400f, 60f), 40).text = "3 IN A ROW PAYS";

        var table = AssetDatabase.LoadAssetAtPath<PayoutTable>("Assets/Data/PayoutTable.asset");
        float y = 120f;
        foreach (SymbolData symbol in table.Symbols.OrderByDescending(s => s.PayoutMultiplier))
        {
            for (int i = 0; i < 3; i++)
            {
                Picture(panel.transform, symbol.DisplayName, symbol.Sprite,
                    new Vector2(-150f + i * 70f, y), new Vector2(66f, 66f));
            }
            Label(panel.transform, symbol.DisplayName + " Pays", new Vector2(125f, y), new Vector2(170f, 60f), 34)
                .text = $"BET x{symbol.PayoutMultiplier}";
            y -= 100f;
        }
    }

    private static void BuildPopup(Transform canvas, UIManager manager)
    {
        // A dark full-screen layer that also blocks clicks on the game behind it.
        Image shade = Picture(canvas, "Popup", null, Vector2.zero, new Vector2(6000f, 6000f));
        shade.color = new Color(0f, 0f, 0f, 0.7f);
        shade.raycastTarget = true;

        Image box = Picture(shade.transform, "Box", Load("popup.png"), Vector2.zero, new Vector2(760f, 420f));
        Label(box.transform, "Question", new Vector2(0f, 75f), new Vector2(700f, 120f), 48).text =
            "Restart with fresh credits?";

        Set(manager, "yesButton", SpriteButton(box.transform, "Yes", "Yes_No_Btn.png",
            "yes", new Vector2(-170f, -90f), new Vector2(300f, 115f), false));
        Set(manager, "noButton", SpriteButton(box.transform, "No", "Yes_No_Btn.png",
            "no", new Vector2(170f, -90f), new Vector2(300f, 115f), false));
        Set(manager, "popup", shade.gameObject);
    }

    private static Text Panel(Transform parent, string name, Vector2 position)
    {
        Image box = Picture(parent, name + " Box", Load("slot_machine_Middle_box.png"), position, new Vector2(360f, 170f));
        return Label(box.transform, name + " Text", Vector2.zero, new Vector2(340f, 150f), 46);
    }

    private static Button SpriteButton(Transform parent, string name, string file, string prefix,
        Vector2 position, Vector2 size, bool hasDisabled)
    {
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(ArtFolder + file).OfType<Sprite>().ToArray();
        Sprite State(string state) => sprites.First(s => s.name == $"{prefix}_{state}");

        Image image = Picture(parent, name, State("normal"), position, size);
        image.raycastTarget = true;

        var button = image.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState
        {
            highlightedSprite = State("hover"),
            pressedSprite = State("pressed"),
            disabledSprite = hasDisabled ? State("disabled") : null
        };
        return button;
    }

    private static Image Picture(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.sprite = sprite;
        image.raycastTarget = false;
        image.rectTransform.anchoredPosition = position;
        image.rectTransform.sizeDelta = size;
        return image;
    }

    private static Text Label(Transform parent, string name, Vector2 position, Vector2 size, int fontSize)
    {
        var text = new GameObject(name, typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(parent, false);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        text.rectTransform.anchoredPosition = position;
        text.rectTransform.sizeDelta = size;
        return text;
    }

    private static Sprite Load(string file) => AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + file);

    private static void Set(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

