using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class RoomEnemyTracker : MonoBehaviour, IRoomEnemyTracker
{
    [SerializeField] private bool scanExistingEnemiesOnStart = true;

    private readonly HashSet<GameObject> aliveEnemies = new HashSet<GameObject>();
    private int pendingSpawnerCount;
    private bool hasBroadcastClear;
    private bool isInitialized;

    public int AliveEnemyCount => aliveEnemies.Count;
    public int PendingSpawnerCount => pendingSpawnerCount;
    public bool IsRoomCleared => aliveEnemies.Count == 0 && pendingSpawnerCount == 0;

    public event Action<int> OnAliveCountChanged;
    public event Action OnAllEnemiesDefeated;

    private void Awake()
    {
        ServiceLocator.Register<IRoomEnemyTracker>(this);
    }

    private void Start()
    {
        if (scanExistingEnemiesOnStart)
        {
            GameObject[] existingEnemies = GameObject.FindGameObjectsWithTag("Enemy");
            for (int i = 0; i < existingEnemies.Length; i++)
            {
                RegisterEnemy(existingEnemies[i]);
            }
        }

        isInitialized = true;
        EvaluateClearState();
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<IRoomEnemyTracker>(this);
    }

    public void RegisterPendingSpawner()
    {
        pendingSpawnerCount++;
        hasBroadcastClear = false;
    }

    public void MarkSpawnerCompleted()
    {
        if (pendingSpawnerCount > 0)
        {
            pendingSpawnerCount--;
        }

        EvaluateClearState();
    }

    public void RegisterEnemy(GameObject enemy)
    {
        if (enemy == null) return;

        if (aliveEnemies.Add(enemy))
        {
            hasBroadcastClear = false;

            if (!enemy.TryGetComponent(out EnemyLifeReporter reporter))
            {
                reporter = enemy.AddComponent<EnemyLifeReporter>();
            }
            reporter.Initialize(this);

            OnAliveCountChanged?.Invoke(aliveEnemies.Count);
        }
    }

    public void UnregisterEnemy(GameObject enemy)
    {
        if (enemy == null) return;

        if (aliveEnemies.Remove(enemy))
        {
            OnAliveCountChanged?.Invoke(aliveEnemies.Count);
            EvaluateClearState();
        }
    }

    private void EvaluateClearState()
    {
        if (!isInitialized) return;

        if (aliveEnemies.Count == 0 && pendingSpawnerCount == 0 && !hasBroadcastClear)
        {
            hasBroadcastClear = true;
            OnAllEnemiesDefeated?.Invoke();
        }
    }
}
