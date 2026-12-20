using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private Text timeText;

    public void UpdateTimerUI(float remainingTime)
    {
        if (remainingTime == 0) return;
        
        float minutes = Mathf.FloorToInt(remainingTime / 60);
        float seconds = Mathf.FloorToInt(remainingTime % 60);
        
        timeText.text = string.Format("{0}:{1:00}", minutes, seconds);
    }
}
