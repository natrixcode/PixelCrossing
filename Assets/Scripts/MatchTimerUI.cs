using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class MatchTimerUI : MonoBehaviour
{
    [SerializeField] private MatchTimer matchTimer;

    private TMP_Text timerText;

    private void Awake()
    {
        timerText = GetComponent<TMP_Text>();
    }

    private void LateUpdate()
    {
        int totalSeconds = Mathf.CeilToInt(matchTimer.TimeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes}:{seconds:00}";
    }
}
