using System.Collections.Generic;

public readonly struct RoomSelectionContext
{
    public readonly IReadOnlyList<RoomData> Pool;
    public readonly ICollection<RoomData> VisitedRooms;
    public readonly RoomData CurrentRoom;
    public readonly RoomType TargetType;
    public readonly RoomTag RequiredTags;
    public readonly int Depth;
    public readonly bool AllowRepeatWhenExhausted;

    public RoomSelectionContext(
        IReadOnlyList<RoomData> pool,
        ICollection<RoomData> visitedRooms,
        RoomData currentRoom,
        RoomType targetType,
        RoomTag requiredTags,
        int depth,
        bool allowRepeatWhenExhausted)
    {
        Pool = pool;
        VisitedRooms = visitedRooms;
        CurrentRoom = currentRoom;
        TargetType = targetType;
        RequiredTags = requiredTags;
        Depth = depth;
        AllowRepeatWhenExhausted = allowRepeatWhenExhausted;
    }
}

public interface IRoomSelectionStrategy
{
    RoomData SelectNext(in RoomSelectionContext context);
}
