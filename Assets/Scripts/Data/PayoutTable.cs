using System.Collections.Generic;
using UnityEngine;

/// <summary>The symbols in play and the rule that decides how much a result pays.</summary>
[CreateAssetMenu(menuName = "Slot Machine/Payout Table")]
public class PayoutTable : ScriptableObject
{
    [SerializeField] private SymbolData[] symbols;

    public IReadOnlyList<SymbolData> Symbols => symbols;

    /// <summary>Returns the winnings. A win needs the same symbol on every reel.</summary>
    public int Evaluate(IReadOnlyList<SymbolData> result, int bet)
    {
        if (result == null || result.Count == 0)
        {
            return 0;
        }

        for (int i = 1; i < result.Count; i++)
        {
            if (result[i] != result[0])
            {
                return 0;
            }
        }

        return bet * result[0].PayoutMultiplier;
    }
}
