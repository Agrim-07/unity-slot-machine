using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows credits, bet and results, and handles the bet and restart buttons.</summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] private SlotMachine machine;
    [SerializeField] private Text creditsText;
    [SerializeField] private Text betText;
    [SerializeField] private Text messageText;
    [SerializeField] private Button decreaseButton;
    [SerializeField] private Button increaseButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private GameObject popup;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    // Start runs after every Awake, so the machine's wallet already exists.
    private void Start()
    {
        decreaseButton.onClick.AddListener(machine.Wallet.DecreaseBet);
        increaseButton.onClick.AddListener(machine.Wallet.IncreaseBet);
        restartButton.onClick.AddListener(() => popup.SetActive(true));
        yesButton.onClick.AddListener(Restart);
        noButton.onClick.AddListener(() => popup.SetActive(false));

        machine.Wallet.Changed += Refresh;
        machine.SpinStarted += OnSpinStarted;
        machine.SpinFinished += OnSpinFinished;

        popup.SetActive(false);
        messageText.text = "Pull the lever!";
        Refresh();
    }

    private void Refresh()
    {
        Wallet wallet = machine.Wallet;
        creditsText.text = $"CREDITS\n{wallet.Credits}";
        betText.text = $"BET\n{wallet.Bet}";

        bool idle = !machine.IsSpinning;
        decreaseButton.interactable = idle && wallet.CanDecreaseBet;
        increaseButton.interactable = idle && wallet.CanIncreaseBet;
        restartButton.interactable = idle;

        if (idle && !wallet.CanAffordBet)
        {
            messageText.text = wallet.IsOutOfCredits ? "Out of credits" : "Lower your bet";
        }
    }

    private void OnSpinStarted()
    {
        messageText.text = "Good luck!";
        Refresh();
    }

    private void OnSpinFinished(int winnings)
    {
        messageText.text = winnings > 0 ? $"YOU WIN {winnings}!" : "Try again";
        Refresh();

        if (machine.Wallet.IsOutOfCredits)
        {
            popup.SetActive(true);
        }
    }

    private void Restart()
    {
        popup.SetActive(false);
        messageText.text = "Pull the lever!";
        machine.Wallet.Reset();
    }
}
