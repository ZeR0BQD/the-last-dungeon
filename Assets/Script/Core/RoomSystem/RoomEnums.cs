using System;

public enum RoomType
{
    Start = 0,
    Combat = 1,
    Elite = 2,
    Treasure = 3,
    Shop = 4,
    Boss = 5
}

[Flags]
public enum RoomTag
{
    None = 0,
    Goblin = 1 << 0,
    Undead = 1 << 1,
    Small = 1 << 2,
    Large = 1 << 3,
    Outdoor = 1 << 4,
    Indoor = 1 << 5
}
