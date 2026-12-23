using UnityEngine;

/// <summary>Plays sounds in response to the machine's events.</summary>
public class AudioManager : MonoBehaviour
{
    [SerializeField] private SlotMachine machine;
    [SerializeField] private AudioSource loopSource;
    [SerializeField] private AudioSource effectSource;
    [SerializeField] private AudioClip spinClip;
    [SerializeField] private AudioClip stopClip;
    [SerializeField] private AudioClip winClip;

    private void Start()
    {
        loopSource.clip = spinClip;
        loopSource.loop = true;

        machine.SpinStarted += loopSource.Play;
        machine.ReelStopped += () => effectSource.PlayOneShot(stopClip);
        machine.SpinFinished += OnSpinFinished;
    }

    private void OnSpinFinished(int winnings)
    {
        loopSource.Stop();
        if (winnings > 0)
        {
            effectSource.PlayOneShot(winClip);
        }
    }
}
