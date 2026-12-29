using System;
using UnityEngine;

/// <summary>
/// Tracks living enemies and pending spawn sources (zones/waves) in the active room.
/// Broadcasts OnAllEnemiesDefeated only when AliveEnemyCount == 0 AND PendingSpawnerCount == 0.
/// </summary>
public interface IRoomEnemyTracker
{
    int AliveEnemyCount { get; }
    int PendingSpawnerCount { get; }
    bool IsRoomCleared { get; }

    event Action<int> OnAliveCountChanged;
    event Action OnAllEnemiesDefeated;

    void RegisterPendingSpawner();
    void MarkSpawnerCompleted();
    void RegisterEnemy(GameObject enemy);
    void UnregisterEnemy(GameObject enemy);
}
