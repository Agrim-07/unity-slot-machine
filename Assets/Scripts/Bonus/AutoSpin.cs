using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Bonus feature: spins several times in a row until stopped or out of credits.</summary>
public class AutoSpin : MonoBehaviour
{
    [SerializeField] private SlotMachine machine;
    [SerializeField] private Button button;
    [SerializeField] private Button restartButton;
    [SerializeField] private Text label;
    [SerializeField] private int spinCount = 10;
    [SerializeField] private float pauseBetweenSpins = 0.9f;

    private Coroutine routine;

    private void Start()
    {
        button.onClick.AddListener(Toggle);
        restartButton.onClick.AddListener(Stop);    // never keep spinning behind the popup
        ShowIdleLabel();
    }

    private void Toggle()
    {
        if (routine == null)
        {
            routine = StartCoroutine(Run());
        }
        else
        {
            Stop();
        }
    }

    // A spin already in progress still finishes and pays out; only the next one is cancelled.
    private void Stop()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }
        ShowIdleLabel();
    }

    private IEnumerator Run()
    {
        // If a manual spin is running, wait for it first.
        yield return new WaitWhile(() => machine.IsSpinning);

        for (int left = spinCount; left > 0; left--)
        {
            if (!machine.TrySpin())
            {
                break;
            }

            label.text = $"STOP ({left - 1} left)";
            yield return new WaitWhile(() => machine.IsSpinning);
            yield return new WaitForSeconds(pauseBetweenSpins);
        }

        routine = null;
        ShowIdleLabel();
    }

    private void ShowIdleLabel()
    {
        label.text = $"AUTO SPIN x{spinCount}";
    }
}
