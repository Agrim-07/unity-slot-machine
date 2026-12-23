using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>Builds the game scene from the art, so the layout is repeatable.</summary>
public static class SceneBuilder
{
    // Reel window positions inside the 816x624 machine art. Adjust here if needed.
    private const float ReelLeft = 229f, ReelSpacing = 130f, ReelTop = 246f;
    private const float ReelWidth = 108f, ReelHeight = 210f;
    private static readonly Vector2 MachineSize = new Vector2(816f, 624f);

    [MenuItem("Tools/Slot Machine/Build Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camera.tag = "MainCamera";
        camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camera.GetComponent<Camera>().backgroundColor = Color.black;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        Image background = NewImage("Background", canvas.transform, "bg_gradient");
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        background.rectTransform.sizeDelta = Vector2.zero;

        var machineRoot = new GameObject("Machine", typeof(RectTransform)).GetComponent<RectTransform>();
        machineRoot.SetParent(canvas.transform, false);
        machineRoot.sizeDelta = MachineSize;
        machineRoot.localScale = Vector3.one * 1.6f;

        FullLayer("ReelBacks", machineRoot, "slot-machine5");

        GameObject prefab = CreateReelPrefab();
        var reels = new Reel[3];
        for (int i = 0; i < reels.Length; i++)
        {
            var reel = (GameObject)PrefabUtility.InstantiatePrefab(prefab, machineRoot);
            reel.name = $"Reel {i + 1}";
            Place(reel.GetComponent<RectTransform>(), ReelLeft + i * ReelSpacing, ReelTop, ReelWidth, ReelHeight);
            reels[i] = reel.GetComponent<Reel>();
        }

        FullLayer("Cabinet", machineRoot, "slot-machine4");
        Image leverImage = FullLayer("Lever", machineRoot, "slot-machine2");

        // Invisible click area over the lever.
        Image hitArea = NewImage("LeverButton", machineRoot, null);
        hitArea.color = Color.clear;
        hitArea.raycastTarget = true;
        Place(hitArea.rectTransform, 670f, 295f, 100f, 280f);
        Button button = hitArea.gameObject.AddComponent<Button>();

        var machine = new GameObject("SlotMachine").AddComponent<SlotMachine>();
        Set(machine, "payoutTable", AssetDatabase.LoadAssetAtPath<PayoutTable>("Assets/Data/PayoutTable.asset"));
        SetArray(machine, "reels", reels);

        var lever = hitArea.gameObject.AddComponent<LeverView>();
        Set(lever, "machine", machine);
        Set(lever, "button", button);
        Set(lever, "lever", leverImage);
        Set(lever, "upSprite", LoadSprite("slot-machine2"));
        Set(lever, "downSprite", LoadSprite("slot-machine3"));

        UiBuilder.Build(canvas.transform, machine); FeatureBuilder.Build(canvas.transform, machine); Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
        UseNewInputSystem();
        AssetDatabase.SaveAssets();
        Debug.Log("RESULT scene built");
    }

    private static GameObject CreateReelPrefab()
    {
        var root = new GameObject("Reel", typeof(RectTransform), typeof(RectMask2D));
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(ReelWidth, ReelHeight);

        var cells = new Image[5];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = NewImage($"Cell {i}", root.transform, null);
            cells[i].rectTransform.sizeDelta = new Vector2(96f, 96f);
        }
        SetArray(root.AddComponent<Reel>(), "cells", cells);

        Directory.CreateDirectory("Assets/Prefabs");
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/Reel.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static Sprite LoadSprite(string name) =>
        AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/UI/Art/{name}.png");

    private static Image NewImage(string name, Transform parent, string sprite)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.raycastTarget = false;
        if (sprite != null) image.sprite = LoadSprite(sprite);
        return image;
    }

    private static Image FullLayer(string name, Transform parent, string sprite)
    {
        Image image = NewImage(name, parent, sprite);
        image.rectTransform.sizeDelta = MachineSize;
        return image;
    }

    // Positions a rectangle using top-left pixel coordinates, as measured on the art.
    private static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
    }

    private static void Set(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetArray(Object target, string field, Object[] values)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty list = serialized.FindProperty(field);
        list.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // 1 = Input System package. Takes effect the next time the Editor starts.
    private static void UseNewInputSystem()
    {
        var settings = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        settings.FindProperty("activeInputHandler").intValue = 1;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }
}



