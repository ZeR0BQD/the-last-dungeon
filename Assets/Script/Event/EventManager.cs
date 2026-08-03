using UnityEngine;
using UnityEngine.SceneManagement;

public class EventManager : MonoBehaviour
{
    private PlayerHeal playerHeal;

    private bool isGameOver = false;
    private bool isLastScene;

    private void Awake()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerHeal = playerObj.GetComponent<PlayerHeal>();
    }

    private void OnEnable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnDied += TriggerGameOver;
        }
    }

    private void OnDisable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnDied -= TriggerGameOver;
        }
    }

    private void Start()
    {
        isLastScene = CheckCountScene();
    }

    private void Update()
    {
        if (!isGameOver && isLastScene && GameObject.FindGameObjectWithTag("Enemy") == null)
        {
            TriggerGameOver();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameObject.Find("PauseGame(Clone)") == null)
            {
                GameObject uiObj = GameObject.Find("UI");
                GameObject pausePrefab = Resources.Load<GameObject>("Prefab/Event/PauseGame");
                if (pausePrefab != null && uiObj != null)
                {
                    Instantiate(pausePrefab).transform.SetParent(uiObj.transform, false);
                }
            }
        }
    }

    private void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        GameObject uiObj = GameObject.Find("UI");
        GameObject endGamePrefab = Resources.Load<GameObject>("Prefab/Event/EndGame");
        if (endGamePrefab != null && uiObj != null)
        {
            Instantiate(endGamePrefab).transform.SetParent(uiObj.transform, false);
        }
    }

    private bool CheckCountScene()
    {
        int currentCount = SceneManager.GetActiveScene().buildIndex;
        int lastCount = SceneManager.sceneCountInBuildSettings - 1;
        return lastCount == currentCount;
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit");
    }

    public void Replay()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(0);
    }

    public void Pause()
    {
        Time.timeScale = 0f;
    }

    public void UnPause()
    {
        Time.timeScale = 1f;
        GameObject pauseClone = GameObject.Find("PauseGame(Clone)");
        if (pauseClone != null)
        {
            Destroy(pauseClone);
        }
    }
}
