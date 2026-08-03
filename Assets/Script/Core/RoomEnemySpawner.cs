using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RoomEnemySpawner : MonoBehaviour
{
    [Serializable]
    public class EnemySpawnEntry
    {
        public GameObject enemyPrefab;
        [Range(1, 100)] public int weight = 10;
        public SpawnMarkerTile.SpawnType targetSpawnType = SpawnMarkerTile.SpawnType.AnyEnemy;
    }

    [Header("Tilemap Reference")]
    [SerializeField] private Tilemap spawnTilemap;
    [SerializeField] private TileBase specificMarkerTile;
    [SerializeField] private bool autoHideMarkerTilemap = true;

    [Header("Spawn Settings")]
    [SerializeField] private List<EnemySpawnEntry> enemyTypes = new List<EnemySpawnEntry>();
    [SerializeField] private int maxEnemies = 5;
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private Transform enemiesParent;

    private readonly List<Vector3Int> cachedSpawnPositions = new List<Vector3Int>();
    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();
    private readonly List<Vector3Int> availablePositions = new List<Vector3Int>();
    private readonly List<EnemySpawnEntry> validEntries = new List<EnemySpawnEntry>();

    public IReadOnlyList<GameObject> SpawnedEnemies => spawnedEnemies;

    private void Awake()
    {
        if (autoHideMarkerTilemap && spawnTilemap != null)
        {
            TilemapRenderer tileRenderer = spawnTilemap.GetComponent<TilemapRenderer>();
            if (tileRenderer != null)
            {
                tileRenderer.enabled = false;
            }
        }

        ScanSpawnPositions();
    }

    private void Start()
    {
        if (spawnOnStart)
        {
            SpawnEnemies();
        }
    }

    public void ScanSpawnPositions()
    {
        cachedSpawnPositions.Clear();
        if (spawnTilemap == null) return;

        BoundsInt bounds = spawnTilemap.cellBounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (spawnTilemap.HasTile(pos))
                {
                    TileBase tile = spawnTilemap.GetTile(pos);
                    if (specificMarkerTile == null || tile == specificMarkerTile)
                    {
                        cachedSpawnPositions.Add(pos);
                    }
                }
            }
        }
    }

    public void SpawnEnemies()
    {
        if (cachedSpawnPositions.Count == 0)
        {
            ScanSpawnPositions();
            if (cachedSpawnPositions.Count == 0) return;
        }

        if (enemyTypes == null || enemyTypes.Count == 0) return;

        availablePositions.Clear();
        availablePositions.AddRange(cachedSpawnPositions);
        ShuffleList(availablePositions);

        int spawnCount = Mathf.Min(maxEnemies, availablePositions.Count);

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3Int cellPos = availablePositions[i];
            Vector3 worldPos = spawnTilemap.GetCellCenterWorld(cellPos);

            TileBase currentTile = spawnTilemap.GetTile(cellPos);
            SpawnMarkerTile.SpawnType currentTileType = SpawnMarkerTile.SpawnType.AnyEnemy;
            if (currentTile is SpawnMarkerTile markerTile)
            {
                currentTileType = markerTile.spawnType;
            }

            GameObject selectedPrefab = PickEnemyPrefab(currentTileType);
            if (selectedPrefab != null)
            {
                GameObject enemyInstance = Instantiate(selectedPrefab, worldPos, Quaternion.identity, enemiesParent);
                if (!enemyInstance.CompareTag("Enemy"))
                {
                    enemyInstance.tag = "Enemy";
                }
                spawnedEnemies.Add(enemyInstance);
            }
        }
    }

    private GameObject PickEnemyPrefab(SpawnMarkerTile.SpawnType tileType)
    {
        validEntries.Clear();
        int totalWeight = 0;

        foreach (EnemySpawnEntry entry in enemyTypes)
        {
            if (entry.enemyPrefab == null || entry.weight <= 0) continue;

            if (tileType == SpawnMarkerTile.SpawnType.AnyEnemy || 
                entry.targetSpawnType == SpawnMarkerTile.SpawnType.AnyEnemy || 
                entry.targetSpawnType == tileType)
            {
                validEntries.Add(entry);
                totalWeight += entry.weight;
            }
        }

        if (validEntries.Count == 0 || totalWeight == 0) return null;

        int randomWeight = UnityEngine.Random.Range(0, totalWeight);
        int currentSum = 0;

        foreach (EnemySpawnEntry entry in validEntries)
        {
            currentSum += entry.weight;
            if (randomWeight < currentSum)
            {
                return entry.enemyPrefab;
            }
        }

        return validEntries[0].enemyPrefab;
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}
