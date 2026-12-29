using UnityEngine;

/// <summary>
/// Optional trigger zone for area-based spawning.
/// Pair with a RoomEnemySpawner (spawnOnStart = false, registerAsPendingUntilSpawn = true)
/// so the room portal stays locked until the player enters and defeats this zone's enemies.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class EnemySpawnZone : MonoBehaviour
{
    [SerializeField] private RoomEnemySpawner spawner;
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && hasTriggered) return;
        if (!other.CompareTag("Player")) return;
        if (spawner == null) return;

        hasTriggered = true;
        spawner.SpawnEnemies();
    }
}
