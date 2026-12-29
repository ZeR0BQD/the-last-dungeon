using UnityEngine;

/// <summary>
/// Attached to tracked enemy instances so RoomEnemyTracker is notified exactly once
/// whether the enemy dies via TakeDamage.OnDied or is destroyed directly.
/// </summary>
public class EnemyLifeReporter : MonoBehaviour
{
    private IRoomEnemyTracker tracker;
    private TakeDamage takeDamage;
    private bool hasReported;

    public void Initialize(IRoomEnemyTracker enemyTracker)
    {
        if (tracker != null && !ReferenceEquals(tracker, enemyTracker))
        {
            Unsubscribe();
        }

        tracker = enemyTracker;
        hasReported = false;

        if (takeDamage == null)
        {
            takeDamage = GetComponent<TakeDamage>();
        }

        if (takeDamage != null)
        {
            takeDamage.OnDied -= HandleDied;
            takeDamage.OnDied += HandleDied;
        }
    }

    private void OnDestroy()
    {
        ReportOnce();
        Unsubscribe();
    }

    private void HandleDied()
    {
        ReportOnce();
        Unsubscribe();
    }

    private void ReportOnce()
    {
        if (hasReported) return;
        hasReported = true;
        tracker?.UnregisterEnemy(gameObject);
    }

    private void Unsubscribe()
    {
        if (takeDamage != null)
        {
            takeDamage.OnDied -= HandleDied;
        }
    }
}
