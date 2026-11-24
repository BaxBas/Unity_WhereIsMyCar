using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class TimerScript : MonoBehaviour
{
    public Text finalTimeText;
    private Stopwatch m_timer;

    private void Start() => m_timer = Stopwatch.StartNew();

    private void Update()
    {
        if (m_timer == null || !m_timer.IsRunning) return; // stop updating once frozen
        finalTimeText.text = GetFormattedTime();
    }

    public void StopTimer()
    {
        if (m_timer == null) return;
        m_timer.Stop();
        finalTimeText.text = GetFormattedTime(); // show the exact final value
    }

    public void ResetTimer() => m_timer = Stopwatch.StartNew();

    public TimeSpan GetElapsed() => m_timer != null ? m_timer.Elapsed : TimeSpan.Zero;

    public string GetFormattedTime() => string.Format("{0:hh\\:mm\\:ss\\.ff}", GetElapsed());
}