using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
public class EnemySpawnEntry
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField, Range(1, 100)] private int weight = 10;
    [SerializeField] private SpawnMarkerTile.SpawnType targetSpawnType = SpawnMarkerTile.SpawnType.AnyEnemy;

    public GameObject EnemyPrefab => enemyPrefab;
    public int Weight => weight;
    public SpawnMarkerTile.SpawnType TargetSpawnType => targetSpawnType;

    public EnemySpawnEntry() { }

    public EnemySpawnEntry(GameObject prefab, int entryWeight, SpawnMarkerTile.SpawnType spawnType)
    {
        enemyPrefab = prefab;
        weight = entryWeight;
        targetSpawnType = spawnType;
    }
}

[CreateAssetMenu(fileName = "NewRoomEncounter", menuName = "Game/Room System/Room Encounter Data")]
public class RoomEncounterData : ScriptableObject
{
    [Header("Spawn Rules")]
    [SerializeField] private TileBase specificMarkerTile;
    [SerializeField, Min(0)] private int maxEnemies = 3;

    [Header("Enemy Pool")]
    [SerializeField] private List<EnemySpawnEntry> enemyTypes = new List<EnemySpawnEntry>();

    public TileBase SpecificMarkerTile => specificMarkerTile;
    public int MaxEnemies => maxEnemies;
    public IReadOnlyList<EnemySpawnEntry> EnemyTypes => enemyTypes;
    public bool HasEnemies => maxEnemies > 0 && enemyTypes != null && enemyTypes.Count > 0;
}
