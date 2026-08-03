using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "NewSpawnMarkerTile", menuName = "2D/Tiles/Spawn Marker Tile")]
public class SpawnMarkerTile : Tile
{
    public enum SpawnType
    {
        AnyEnemy,
        MeleeOnly,
        RangedOnly,
        BossOnly
    }

    public SpawnType spawnType = SpawnType.AnyEnemy;
}
