using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [SerializeField] private float timeRemaining = 200f;
    [SerializeField] private TMP_Text timerText;
    public bool isRunning = true;

    private void Update()
    {
        if (!isRunning) return;

        if (timeRemaining > 0f)
        {
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            UpdateDisplay(timeRemaining);
        }
        else
        {
            isRunning = false;
            // Trigger end-of-timer logic here
        }
    }

    private void UpdateDisplay(float value)
    {
        if (timerText == null) return;
        int minutes = Mathf.FloorToInt(value / 60f);
        int seconds = Mathf.FloorToInt(value % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}


