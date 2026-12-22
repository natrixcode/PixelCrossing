using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MatchTimer : MonoBehaviour
{
    [SerializeField, Min(1f)] private float matchDuration = 240f;
    [SerializeField] private float timeRemaining;

    public float TimeRemaining => timeRemaining;
    public event Action TimeExpired;

    private bool running;

    private void Awake()
    {
        timeRemaining = matchDuration;
        running = true;
    }

    private void Update()
    {
        if (!running)
            return;

        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);

        if (timeRemaining <= 0f)
        {
            running = false;
            TimeExpired?.Invoke();
        }
    }

    public void StopTimer()
    {
        running = false;
    }
}