using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EventStart : MonoBehaviour
{
    Dialog dialog;
    GameObject[] enemy;
    GameObject audioTheme, timer, timeForTimer;
    float cameraSize;
    bool stateCam, statePlay =false;
    void Awake()
    {
        enemy = GameObject.FindGameObjectsWithTag("Enemy");
        dialog = GetComponent<Dialog>();
        GameObject.Find("Player").GetComponent<PlayerMove>().enabled = false;
        GameObject.Find("AimPos").GetComponent<PrefabBullet>().enabled = false;
        GameObject.Find("AimPos").GetComponent<PrefabSkill>().enabled = false;
        timer =  GameObject.Find("Timer");
        timeForTimer = GameObject.FindAnyObjectByType<TimeForTimer>().gameObject;
        audioTheme = GameObject.Find("BackGroundMusic");
    }
    void Start()
    {
        Camera.main.orthographicSize = 3.8f;
        cameraSize = Camera.main.orthographicSize;
        timer.SetActive(false);
        timeForTimer.SetActive(false);
        audioTheme.SetActive(false);
        EventEnemy(true);
    }
    public void Play()
    {
        Destroy(GameObject.Find("Menu"));
        Instantiate(Resources.Load<GameObject>("UI/Dialog/DialogBox")).transform.SetParent(GameObject.Find("UI").transform, false);
        statePlay = true;
    }
    void Update()
    {
        if (stateCam)
        {
            SetCamera();
        }
        if(statePlay)
        {
            if(FindAnyObjectByType<DialogBox>() == null)
            {
                audioTheme.SetActive(true);
                FirstEnvent();
                statePlay = false;
            }
        }
    }
    void FirstEnvent()
    {
        GameObject.Find("Player").GetComponent<PlayerMove>().enabled = true;
        GameObject.Find("AimPos").GetComponent<PrefabBullet>().enabled = true;
        GameObject.Find("AimPos").GetComponent<PrefabSkill>().enabled = true;
        timer.SetActive(true);
        timeForTimer.SetActive(true);
        stateCam = true;
        EventEnemy(false);
    }
    void SetCamera()
    {
        Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, 8f, 0.8f * Time.deltaTime);
        if (Camera.main.orthographicSize > 7.999f)
        {
            stateCam = false;
        }
    }
    void EventEnemy(bool state)
    {
        if (state)
            foreach (GameObject e in enemy)
            {
                e.SetActive(false);
            }
        else
            foreach (GameObject e in enemy)
            {
                e.SetActive(true);
            }
    }
}
