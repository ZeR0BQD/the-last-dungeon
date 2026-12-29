using UnityEngine;

public class Portal : MonoBehaviour
{
    [Header("Runtime Info (Auto-assigned by RoomDirector)")]
    [SerializeField] private RoomData assignedRoom;

    private SpriteRenderer sprite;
    private IRoomDirector roomDirector;
    private IRoomEnemyTracker enemyTracker;
    private float animTimer;
    private float alpha;
    private float alphaDir = 1f;
    private bool isRoomCleared;
    private bool hasTriggeredTransition;

    public RoomData AssignedRoom => assignedRoom;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        ServiceLocator.TryGet(out roomDirector);
        ServiceLocator.TryGet(out enemyTracker);

        if (assignedRoom == null && roomDirector != null)
        {
            assignedRoom = roomDirector.ResolveNextRoom();
        }

        if (enemyTracker != null)
        {
            enemyTracker.OnAliveCountChanged += HandleAliveCountChanged;
            enemyTracker.OnAllEnemiesDefeated += HandleAllEnemiesDefeated;
            isRoomCleared = enemyTracker.IsRoomCleared;
        }
        else
        {
            Debug.LogWarning("[Portal] Khong tim thay IRoomEnemyTracker trong scene.");
            isRoomCleared = true;
        }

        if (isRoomCleared)
        {
            SetAlpha(0f);
        }
    }

    private void OnDestroy()
    {
        if (enemyTracker != null)
        {
            enemyTracker.OnAliveCountChanged -= HandleAliveCountChanged;
            enemyTracker.OnAllEnemiesDefeated -= HandleAllEnemiesDefeated;
        }
    }

    private void Update()
    {
        if (!isRoomCleared)
        {
            UpdateGlowingEffect();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (hasTriggeredTransition || !collision2D.gameObject.CompareTag("Player")) return;

        if (!isRoomCleared) return;

        if (roomDirector == null)
        {
            ServiceLocator.TryGet(out roomDirector);
        }

        if (assignedRoom == null && roomDirector != null)
        {
            assignedRoom = roomDirector.ResolveNextRoom();
        }

        if (roomDirector != null && assignedRoom != null)
        {
            hasTriggeredTransition = true;
            roomDirector.TransitionTo(assignedRoom);
        }
        else
        {
            Debug.LogWarning("[Portal] Chua co RoomDirector hoac RoomData dich de chuyen phong.");
        }
    }

    private void HandleAliveCountChanged(int aliveCount)
    {
        if (aliveCount > 0)
        {
            isRoomCleared = false;
        }
    }

    private void HandleAllEnemiesDefeated()
    {
        isRoomCleared = true;
        SetAlpha(0f);
    }

    private void UpdateGlowingEffect()
    {
        animTimer += Time.deltaTime;
        if (animTimer > 0.1f)
        {
            if (alpha >= 0.3f) alphaDir = -1f;
            else if (alpha <= 0f) alphaDir = 1f;

            animTimer = 0f;
            SetAlpha(alpha);
            alpha += 0.02f * alphaDir;
        }
    }

    private void SetAlpha(float a)
    {
        if (sprite != null)
        {
            Color color = sprite.color;
            color.a = a;
            sprite.color = color;
        }
    }
}
