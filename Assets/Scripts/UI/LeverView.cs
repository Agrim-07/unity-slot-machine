using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The side lever: a click starts a spin and shows the lever pulled down.</summary>
public class LeverView : MonoBehaviour
{
    [SerializeField] private SlotMachine machine;
    [SerializeField] private Button button;
    [SerializeField] private Image lever;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite downSprite;
    [SerializeField] private float pulledTime = 0.3f;

    private void Start()
    {
        button.onClick.AddListener(Pull);
    }

    private void Pull()
    {
        if (machine.TrySpin())
        {
            StartCoroutine(Animate());
        }
    }

    private IEnumerator Animate()
    {
        lever.sprite = downSprite;
        yield return new WaitForSeconds(pulledTime);
        lever.sprite = upSprite;
    }
}
