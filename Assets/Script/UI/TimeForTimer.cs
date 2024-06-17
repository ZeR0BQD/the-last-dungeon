using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeForTimer : MonoBehaviour
{
    public float timer = 0f;
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }
    void Update()
    {
        timer += Time.deltaTime;
    }
}
