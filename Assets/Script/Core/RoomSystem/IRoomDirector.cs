using System;

public interface IRoomDirector
{
    RoomData CurrentRoom { get; }
    int CombatRoomsCleared { get; }
    int TargetCombatRooms { get; }
    bool IsBossRoom { get; }
    RunConfig ActiveConfig { get; }

    event Action<RoomData> OnRoomChanged;

    RoomData ResolveNextRoom();
    void TransitionTo(RoomData destination);
    void RestartRun();
}
