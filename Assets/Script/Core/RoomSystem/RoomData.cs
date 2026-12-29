using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "NewRoomData", menuName = "Game/Room System/Room Data")]
public class RoomData : ScriptableObject
{
#if UNITY_EDITOR
    [Header("Scene Reference (Editor Only)")]
    [SerializeField] private SceneAsset sceneAsset;
#endif

    [Header("Identity & Labels")]
    [SerializeField] private string sceneName;
    [SerializeField] private RoomType roomType = RoomType.Combat;
    [SerializeField] private RoomTag tags = RoomTag.None;

    [Header("Pool Selection Rules")]
    [SerializeField] private int minDepth = 0;
    [SerializeField] private int maxDepth = 99;
    [SerializeField, Range(1, 100)] private int weight = 10;
    [SerializeField] private bool allowRepeat = false;

    public string SceneName => sceneName;
    public RoomType RoomType => roomType;
    public RoomTag Tags => tags;
    public int MinDepth => minDepth;
    public int MaxDepth => maxDepth;
    public int Weight => weight;
    public bool AllowRepeat => allowRepeat;

    public bool HasAllTags(RoomTag requiredTags)
    {
        return requiredTags == RoomTag.None || (tags & requiredTags) == requiredTags;
    }

    public bool IsValidAtDepth(int depth)
    {
        return depth >= minDepth && depth <= maxDepth;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (sceneAsset != null && sceneName != sceneAsset.name)
        {
            sceneName = sceneAsset.name;
        }

        if (maxDepth < minDepth)
        {
            maxDepth = minDepth;
        }
    }
#endif
}
