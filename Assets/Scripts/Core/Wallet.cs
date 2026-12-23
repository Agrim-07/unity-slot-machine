using System;

/// <summary>Tracks the player's credits and the selected bet.</summary>
public class Wallet
{
    private static readonly int[] BetOptions = { 10, 50, 100 };
    private readonly int startingCredits;
    private int betIndex;

    public Wallet(int startingCredits)
    {
        this.startingCredits = startingCredits;
        Credits = startingCredits;
    }

    /// <summary>Raised whenever the credits or the bet change, so the UI can refresh.</summary>
    public event Action Changed;

    public int Credits { get; private set; }
    public int Bet => BetOptions[betIndex];
    public bool CanAffordBet => Credits >= Bet;
    public bool IsOutOfCredits => Credits < BetOptions[0];
    public bool CanIncreaseBet => betIndex < BetOptions.Length - 1;
    public bool CanDecreaseBet => betIndex > 0;

    public void IncreaseBet() => SetBetIndex(betIndex + 1);
    public void DecreaseBet() => SetBetIndex(betIndex - 1);

    /// <summary>Takes the bet from the credits. Returns false if there are not enough.</summary>
    public bool TryPlaceBet()
    {
        if (!CanAffordBet)
        {
            return false;
        }

        Credits -= Bet;
        Changed?.Invoke();
        return true;
    }

    public void AddWinnings(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Credits += amount;
        Changed?.Invoke();
    }

    public void Reset()
    {
        Credits = startingCredits;
        betIndex = 0;
        Changed?.Invoke();
    }

    private void SetBetIndex(int index)
    {
        betIndex = Math.Max(0, Math.Min(index, BetOptions.Length - 1));
        Changed?.Invoke();
    }
}
