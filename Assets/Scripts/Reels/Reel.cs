using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One reel. "position" is measured in symbols: as it grows the strip moves down,
/// and a whole number means a symbol sits exactly in the middle of the window.
/// </summary>
public class Reel : MonoBehaviour
{
    [SerializeField] private Image[] cells;
    [SerializeField] private float symbolSpacing = 100f;
    [SerializeField] private float maxSpeed = 14f;          // symbols per second
    [SerializeField] private float acceleration = 35f;
    [SerializeField] private float stopDistance = 6f;       // symbols used to slow down
    [SerializeField] private float bounce = 0.18f;          // overshoot, in symbols
    [SerializeField] private float bounceTime = 0.18f;

    private IReadOnlyList<SymbolData> strip;
    private float position;
    private float speed;
    private bool isSpinning;

    /// <summary>Raised when the reel lands on its symbol.</summary>
    public event Action Stopped;

    public void Initialise(IReadOnlyList<SymbolData> symbols, int startIndex)
    {
        strip = symbols;
        position = startIndex;
        Draw();
    }

    public void StartSpin()
    {
        speed = 0f;
        isSpinning = true;
    }

    private void Update()
    {
        if (!isSpinning)
        {
            return;
        }

        speed = Mathf.MoveTowards(speed, maxSpeed, acceleration * Time.deltaTime);
        position += speed * Time.deltaTime;
        Draw();
    }

    /// <summary>Slows down and stops with the chosen symbol in the middle.</summary>
    public IEnumerator StopOn(int symbolIndex)
    {
        while (speed < maxSpeed)
        {
            yield return null;
        }

        int target = Mathf.CeilToInt(position + stopDistance);
        while (target % strip.Count != symbolIndex)
        {
            target++;
        }

        // Keep spinning until the braking point, so every reel brakes over the same distance.
        while (position < target - stopDistance)
        {
            yield return null;
        }
        isSpinning = false;

        // Ease out to just past the target. The duration makes the starting speed match the spin.
        float from = position;
        float overshoot = target + bounce;
        float distance = overshoot - from;
        float duration = 2f * distance / maxSpeed;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float remaining = 1f - t / duration;
            position = from + distance * (1f - remaining * remaining);
            Draw();
            yield return null;
        }

        Stopped?.Invoke();    // on impact, so the sound matches

        // Settle back onto the target.
        for (float t = 0f; t < bounceTime; t += Time.deltaTime)
        {
            position = Mathf.SmoothStep(overshoot, target, t / bounceTime);
            Draw();
            yield return null;
        }

        position = target % strip.Count;    // exact alignment, and keeps the number small
        speed = 0f;
        Draw();
    }

    // The cells are re-used: each shows one of the symbols around the current position.
    private void Draw()
    {
        int centre = Mathf.FloorToInt(position);
        for (int i = 0; i < cells.Length; i++)
        {
            int index = centre + i - cells.Length / 2;
            int wrapped = ((index % strip.Count) + strip.Count) % strip.Count;
            cells[i].sprite = strip[wrapped].Sprite;
            cells[i].rectTransform.anchoredPosition = new Vector2(0f, (index - position) * symbolSpacing);
        }
    }
}

