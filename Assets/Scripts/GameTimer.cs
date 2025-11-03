using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// GameTimer.cs
public class GameTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;

    private float currentTime;
    private bool isRunning;

    private void Start()
    {
        currentTime = 0f;
        isRunning = true;
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (isRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            timerText.text = $"Time: {currentTime:F2}s";
        }
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }
}
