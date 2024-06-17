using System;
using System.Collections;
using System.Collections.Generic;
using System.Timers;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    TextMeshProUGUI text;
    TimeForTimer timeForTimer;
    float timer;
    void Start() 
    {
        timeForTimer = GameObject.FindAnyObjectByType<TimeForTimer>();
        text = GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        timer = timeForTimer.timer;
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
