using System;
using System.Collections;
using UnityEngine;

/// <summary>Runs a spin: takes the bet, picks the result, stops the reels and pays out.</summary>
public class SlotMachine : MonoBehaviour
{
    [SerializeField] private PayoutTable payoutTable;
    [SerializeField] private Reel[] reels;
    [SerializeField] private int startingCredits = 1000;
    [SerializeField] private float spinTime = 1f;
    [SerializeField] private float reelStopDelay = 0.4f;

    private IRandomService random;

    public event Action SpinStarted;
    public event Action ReelStopped;
    public event Action<int> SpinFinished;      // passes the winnings, 0 for a loss

    public Wallet Wallet { get; private set; }
    public bool IsSpinning { get; private set; }

    private void Awake()
    {
        Wallet = new Wallet(startingCredits);
        random = new SecureRandomService();

        foreach (Reel reel in reels)
        {
            reel.Initialise(payoutTable.Symbols, random.Next(payoutTable.Symbols.Count));
            reel.Stopped += () => ReelStopped?.Invoke();
        }
    }

    /// <summary>Starts a spin unless one is running or the bet cannot be paid.</summary>
    public bool TrySpin()
    {
        if (IsSpinning || !Wallet.TryPlaceBet())
        {
            return false;
        }

        StartCoroutine(Spin(Wallet.Bet));
        return true;
    }

    private IEnumerator Spin(int bet)
    {
        IsSpinning = true;

        // The result is decided before the animation; the reels only display it.
        var indices = new int[reels.Length];
        var result = new SymbolData[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            indices[i] = random.Next(payoutTable.Symbols.Count);
            result[i] = payoutTable.Symbols[indices[i]];
            reels[i].StartSpin();
        }
        SpinStarted?.Invoke();

        yield return new WaitForSeconds(spinTime);

        // Stop from left to right.
        var stops = new Coroutine[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            stops[i] = StartCoroutine(reels[i].StopOn(indices[i]));
            yield return new WaitForSeconds(reelStopDelay);
        }
        foreach (Coroutine stop in stops)
        {
            yield return stop;
        }

        int winnings = payoutTable.Evaluate(result, bet);
        Wallet.AddWinnings(winnings);
        IsSpinning = false;

        Debug.Log($"Win: {winnings}   Credits: {Wallet.Credits}");
        SpinFinished?.Invoke(winnings);
    }
}
