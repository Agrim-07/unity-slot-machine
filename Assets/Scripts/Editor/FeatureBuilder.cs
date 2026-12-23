using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Generates the sound files and adds audio and auto-spin to the scene.</summary>
public static class FeatureBuilder
{
    private const int SampleRate = 44100;
    private const string SoundFolder = "Assets/Sounds/";

    public static void Build(Transform canvas, SlotMachine machine)
    {
        BuildAudio(machine);
        BuildAutoSpin(canvas, machine);
    }

    private static void BuildAudio(SlotMachine machine)
    {
        // Spin: eight short ticks in half a second, so it loops evenly.
        AudioClip spin = WriteClip("spin", 0.5f, t => Tone(t % 0.0625f, 900f, 90f) * 0.25f);
        // Reel stop: a low thud.
        AudioClip stop = WriteClip("reel-stop", 0.2f, t => Tone(t, 150f, 25f) * 0.8f);
        // Win: a rising C-E-G-C arpeggio.
        float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
        AudioClip win = WriteClip("win", 0.9f, t =>
        {
            int note = Mathf.Min((int)(t / 0.13f), notes.Length - 1);
            return Tone(t - note * 0.13f, notes[note], 6f) * 0.5f;
        });

        var manager = new GameObject("AudioManager").AddComponent<AudioManager>();
        AudioSource loop = manager.gameObject.AddComponent<AudioSource>();
        AudioSource effects = manager.gameObject.AddComponent<AudioSource>();
        loop.playOnAwake = effects.playOnAwake = false;

        Set(manager, "machine", machine);
        Set(manager, "loopSource", loop);
        Set(manager, "effectSource", effects);
        Set(manager, "spinClip", spin);
        Set(manager, "stopClip", stop);
        Set(manager, "winClip", win);
    }

    private static void BuildAutoSpin(Transform canvas, SlotMachine machine)
    {
        var image = new GameObject("AutoSpinButton", typeof(Image), typeof(Button)).GetComponent<Image>();
        image.transform.SetParent(canvas, false);
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Art/slot_machine_Middle_box.png");
        image.rectTransform.anchoredPosition = new Vector2(765f, -420f);
        image.rectTransform.sizeDelta = new Vector2(360f, 120f);
        // Stay underneath the popup.
        image.transform.SetSiblingIndex(canvas.Find("Popup").GetSiblingIndex());

        var label = new GameObject("Label", typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(image.transform, false);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 36;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
        label.rectTransform.sizeDelta = new Vector2(350f, 100f);

        var autoSpin = image.gameObject.AddComponent<AutoSpin>();
        Set(autoSpin, "machine", machine);
        Set(autoSpin, "button", image.GetComponent<Button>());
        Set(autoSpin, "restartButton", canvas.Find("Restart").GetComponent<Button>());
        Set(autoSpin, "label", label);
    }

    // A sine wave that fades out; "decay" sets how quickly.
    private static float Tone(float time, float frequency, float decay) =>
        Mathf.Sin(2f * Mathf.PI * frequency * time) * Mathf.Exp(-decay * time);

    // Writes a 16-bit mono WAV file and returns it as an imported clip.
    private static AudioClip WriteClip(string name, float seconds, Func<float, float> wave)
    {
        int samples = (int)(seconds * SampleRate);
        string path = SoundFolder + name + ".wav";

        using (var writer = new BinaryWriter(File.Create(path)))
        {
            writer.Write("RIFF".ToCharArray());
            writer.Write(36 + samples * 2);
            writer.Write("WAVEfmt ".ToCharArray());
            writer.Write(16);
            writer.Write((short)1);          // PCM
            writer.Write((short)1);          // mono
            writer.Write(SampleRate);
            writer.Write(SampleRate * 2);    // bytes per second
            writer.Write((short)2);          // bytes per sample
            writer.Write((short)16);         // bits per sample
            writer.Write("data".ToCharArray());
            writer.Write(samples * 2);
            for (int i = 0; i < samples; i++)
            {
                writer.Write((short)(wave(i / (float)SampleRate) * short.MaxValue));
            }
        }

        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
