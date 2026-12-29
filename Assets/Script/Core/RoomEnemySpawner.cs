using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RoomEnemySpawner : MonoBehaviour
{
    [Header("Tilemap Reference")]
    [SerializeField] private Tilemap spawnTilemap;
    [SerializeField] private bool autoHideMarkerTilemap = true;

    [Header("Encounter Config (ScriptableObject)")]
    [SerializeField] private RoomEncounterData encounterData;

    [Header("Spawn Lifecycle")]
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private bool registerAsPendingUntilSpawn = true;
    [SerializeField] private Transform enemiesParent;

    private readonly List<Vector3Int> cachedSpawnPositions = new List<Vector3Int>();
    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();
    private readonly List<Vector3Int> availablePositions = new List<Vector3Int>();
    private readonly List<EnemySpawnEntry> validEntries = new List<EnemySpawnEntry>();

    private IRoomEnemyTracker enemyTracker;
    private bool isPendingRegistered;

    public IReadOnlyList<GameObject> SpawnedEnemies => spawnedEnemies;
    public RoomEncounterData EncounterData => encounterData;
    public Tilemap SpawnTilemap => spawnTilemap;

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
        TryRegisterPending();
    }

    private void Start()
    {
        if (enemyTracker == null)
        {
            TryRegisterPending();
        }

        if (spawnOnStart)
        {
            SpawnEnemies();
        }
    }

    private void OnDestroy()
    {
        CompletePendingIfNeeded();
    }

    public void SetEncounter(RoomEncounterData data)
    {
        encounterData = data;
    }

    public void SetSpawnTilemap(Tilemap tilemap)
    {
        spawnTilemap = tilemap;
        ScanSpawnPositions();
    }

    public void ScanSpawnPositions()
    {
        cachedSpawnPositions.Clear();
        if (spawnTilemap == null) return;

        TileBase specificMarker = encounterData != null ? encounterData.SpecificMarkerTile : null;
        BoundsInt bounds = spawnTilemap.cellBounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!spawnTilemap.HasTile(pos)) continue;

                TileBase tile = spawnTilemap.GetTile(pos);
                if (specificMarker == null || tile == specificMarker)
                {
                    cachedSpawnPositions.Add(pos);
                }
            }
        }
    }

    public void SpawnEnemies()
    {
        if (cachedSpawnPositions.Count == 0)
        {
            ScanSpawnPositions();
            if (cachedSpawnPositions.Count == 0)
            {
                CompletePendingIfNeeded();
                return;
            }
        }

        if (encounterData == null || !encounterData.HasEnemies)
        {
            CompletePendingIfNeeded();
            return;
        }

        if (enemyTracker == null)
        {
            ServiceLocator.TryGet(out enemyTracker);
        }

        availablePositions.Clear();
        availablePositions.AddRange(cachedSpawnPositions);
        ShuffleList(availablePositions);

        int spawnCount = Mathf.Min(encounterData.MaxEnemies, availablePositions.Count);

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
            if (selectedPrefab == null) continue;

            GameObject enemyInstance = Instantiate(selectedPrefab, worldPos, Quaternion.identity, enemiesParent);
            if (!enemyInstance.CompareTag("Enemy"))
            {
                enemyInstance.tag = "Enemy";
            }

            spawnedEnemies.Add(enemyInstance);
            enemyTracker?.RegisterEnemy(enemyInstance);
        }

        CompletePendingIfNeeded();
    }

    private void TryRegisterPending()
    {
        if (isPendingRegistered || !registerAsPendingUntilSpawn) return;
        if (encounterData == null || !encounterData.HasEnemies || cachedSpawnPositions.Count == 0) return;

        if (ServiceLocator.TryGet(out enemyTracker))
        {
            enemyTracker.RegisterPendingSpawner();
            isPendingRegistered = true;
        }
    }

    private void CompletePendingIfNeeded()
    {
        if (!isPendingRegistered) return;
        isPendingRegistered = false;
        enemyTracker?.MarkSpawnerCompleted();
    }

    private GameObject PickEnemyPrefab(SpawnMarkerTile.SpawnType tileType)
    {
        validEntries.Clear();
        IReadOnlyList<EnemySpawnEntry> entries = encounterData.EnemyTypes;
        int totalWeight = 0;

        for (int i = 0; i < entries.Count; i++)
        {
            EnemySpawnEntry entry = entries[i];
            if (entry == null || entry.EnemyPrefab == null || entry.Weight <= 0) continue;

            if (tileType == SpawnMarkerTile.SpawnType.AnyEnemy ||
                entry.TargetSpawnType == SpawnMarkerTile.SpawnType.AnyEnemy ||
                entry.TargetSpawnType == tileType)
            {
                validEntries.Add(entry);
                totalWeight += entry.Weight;
            }
        }

        if (validEntries.Count == 0 || totalWeight == 0) return null;

        int randomWeight = Random.Range(0, totalWeight);
        int currentSum = 0;

        for (int i = 0; i < validEntries.Count; i++)
        {
            currentSum += validEntries[i].Weight;
            if (randomWeight < currentSum)
            {
                return validEntries[i].EnemyPrefab;
            }
        }

        return validEntries[0].EnemyPrefab;
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}
