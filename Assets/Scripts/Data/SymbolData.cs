using UnityEngine;

/// <summary>Data for one reel symbol. Stored as an asset so it can be tuned without code changes.</summary>
[CreateAssetMenu(menuName = "Slot Machine/Symbol")]
public class SymbolData : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite sprite;
    [Tooltip("Winnings for three of this symbol, as a multiple of the bet.")]
    [SerializeField, Min(1)] private int payoutMultiplier = 1;

    public string DisplayName => displayName;
    public Sprite Sprite => sprite;
    public int PayoutMultiplier => payoutMultiplier;
}
