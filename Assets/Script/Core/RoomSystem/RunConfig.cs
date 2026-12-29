using UnityEngine;

[CreateAssetMenu(fileName = "NewRunConfig", menuName = "Game/Room System/Run Config")]
public class RunConfig : ScriptableObject
{
    [Header("Room Setup")]
    [SerializeField] private RoomData startRoom;
    [SerializeField] private RoomPool roomPool;

    [Header("Progression")]
    [Tooltip("So phong Combat can vuot qua truoc khi cua mo toi phong Boss.")]
    [SerializeField, Min(0)] private int combatRoomsBeforeBoss = 2;
    [SerializeField] private bool allowRepeatWhenExhausted = true;

    [Header("Tag Filters (Optional)")]
    [SerializeField] private RoomTag requiredCombatTags = RoomTag.None;
    [SerializeField] private RoomTag requiredBossTags = RoomTag.None;

    public RoomData StartRoom => startRoom;
    public RoomPool RoomPool => roomPool;
    public int CombatRoomsBeforeBoss => combatRoomsBeforeBoss;
    public bool AllowRepeatWhenExhausted => allowRepeatWhenExhausted;
    public RoomTag RequiredCombatTags => requiredCombatTags;
    public RoomTag RequiredBossTags => requiredBossTags;
}
