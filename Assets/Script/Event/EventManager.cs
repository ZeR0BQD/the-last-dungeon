using UnityEngine;
using UnityEngine.SceneManagement;

public class EventManager : MonoBehaviour
{
    private PlayerHeal playerHeal;
    private IRoomDirector roomDirector;
    private IRoomEnemyTracker enemyTracker;
    private GameObject cachedUI;
    private GameObject pausePrefab;
    private GameObject endGamePrefab;
    private GameObject pauseInstance;

    private bool isGameOver;
    private bool isBossRoom;

    private void Awake()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerHeal = playerObj.GetComponent<PlayerHeal>();

        cachedUI = GameObject.Find("UI");
        pausePrefab = Resources.Load<GameObject>("Prefab/Event/PauseGame");
        endGamePrefab = Resources.Load<GameObject>("Prefab/Event/EndGame");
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

        if (enemyTracker != null)
        {
            enemyTracker.OnAllEnemiesDefeated -= HandleAllEnemiesDefeated;
        }
    }

    private void Start()
    {
        ServiceLocator.TryGet(out roomDirector);
        ServiceLocator.TryGet(out enemyTracker);

        isBossRoom = roomDirector != null && roomDirector.IsBossRoom;

        if (enemyTracker != null)
        {
            enemyTracker.OnAllEnemiesDefeated += HandleAllEnemiesDefeated;
            if (isBossRoom && enemyTracker.IsRoomCleared)
            {
                TriggerGameOver();
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseInstance == null && pausePrefab != null && cachedUI != null)
            {
                pauseInstance = Instantiate(pausePrefab);
                pauseInstance.transform.SetParent(cachedUI.transform, false);
            }
        }
    }

    private void HandleAllEnemiesDefeated()
    {
        if (!isGameOver && isBossRoom)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (endGamePrefab != null && cachedUI != null)
        {
            Instantiate(endGamePrefab).transform.SetParent(cachedUI.transform, false);
        }
    }

    public void Quit()
    {
        Time.timeScale = 1.0f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Replay()
    {
        Time.timeScale = 1.0f;

        if (roomDirector == null)
        {
            ServiceLocator.TryGet(out roomDirector);
        }

        if (roomDirector != null)
        {
            roomDirector.RestartRun();
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
    }

    public void UnPause()
    {
        Time.timeScale = 1f;
        if (pauseInstance == null)
        {
            pauseInstance = GameObject.Find("PauseGame(Clone)");
        }

        if (pauseInstance != null)
        {
            Destroy(pauseInstance);
            pauseInstance = null;
        }
    }
}
