using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewRoomPool", menuName = "Game/Room System/Room Pool")]
public class RoomPool : ScriptableObject
{
    [SerializeField] private List<RoomData> rooms = new List<RoomData>();

    public IReadOnlyList<RoomData> Rooms => rooms;

    public RoomData FindBySceneName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return null;

        for (int i = 0; i < rooms.Count; i++)
        {
            RoomData room = rooms[i];
            if (room != null && room.SceneName == sceneName)
            {
                return room;
            }
        }

        return null;
    }
}
