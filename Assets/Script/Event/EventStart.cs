using UnityEngine;

public class EventStart : MonoBehaviour
{
    [SerializeField] private RoomEnemySpawner roomEnemySpawner;
    private Dialog dialog;
    private GameObject[] enemy;
    [SerializeField] GameObject audioTheme;
    [SerializeField] GameObject playerObj;
    [SerializeField] GameObject aimPosObj;
    [SerializeField] GameObject menuObj;
    [SerializeField] GameObject uiObj;
    [SerializeField] GameObject dialogPrefab;

    private Camera mainCamera;
    private bool stateCam;
    private bool statePlay = false;
    private IPlayerInput playerInput;
    private GameObject dialogBoxInstance;

    private void Awake()
    {
        mainCamera = Camera.main;
        if (roomEnemySpawner == null)
        {
            roomEnemySpawner = Object.FindAnyObjectByType<RoomEnemySpawner>();
        }
        enemy = GameObject.FindGameObjectsWithTag("Enemy");
        dialog = GetComponent<Dialog>();

        // Tim IPlayerInput va khoa toan bo input cua player
        if (playerObj != null)
        {
            playerInput = playerObj.GetComponent<IPlayerInput>();
        }
        if (playerInput == null && aimPosObj != null)
        {
            playerInput = aimPosObj.GetComponentInParent<IPlayerInput>();
        }
        if (playerInput == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerInput = p.GetComponent<IPlayerInput>();
        }

        if (playerInput != null)
        {
            playerInput.IsActive = false;
        }
    }

    private void Start()
    {
        if (mainCamera != null)
        {
            mainCamera.orthographicSize = 3.8f;
        }

        if (audioTheme != null) audioTheme.SetActive(false);
        EventEnemy(true);
    }

    public void Play()
    {
        if (menuObj != null) Destroy(menuObj);

        if (dialogPrefab != null && uiObj != null)
        {
            dialogBoxInstance = Instantiate(dialogPrefab);
            dialogBoxInstance.transform.SetParent(uiObj.transform, false);
        }

        statePlay = true;
    }

    private void Update()
    {
        if (stateCam)
        {
            SetCamera();
        }

        if (statePlay)
        {
            if (dialogBoxInstance == null)
            {
                if (audioTheme != null) audioTheme.SetActive(true);
                FirstEvent();
                statePlay = false;
            }
        }
    }

    private void FirstEvent()
    {
        if (playerInput != null) playerInput.IsActive = true;

        stateCam = true;

        if (roomEnemySpawner != null)
        {
            roomEnemySpawner.SpawnEnemies();
        }
        else
        {
            EventEnemy(false);
        }
    }

    private void SetCamera()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        mainCamera.orthographicSize = Mathf.Lerp(mainCamera.orthographicSize, 8f, 0.8f * Time.deltaTime);
        if (mainCamera.orthographicSize > 7.999f)
        {
            stateCam = false;
        }
    }

    private void EventEnemy(bool state)
    {
        if (enemy == null) return;
        foreach (GameObject e in enemy)
        {
            if (e != null) e.SetActive(!state);
        }
    }
}
