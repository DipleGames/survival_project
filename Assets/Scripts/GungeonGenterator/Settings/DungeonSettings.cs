using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RoomTypeSettings
{
    public RoomType RoomType;

    //[Header("MiniMap Button Sprite")]
    //public Sprite MiniMapSprite;

    [Header("RoomLayout")]
    public DungeonRoomLayout RoomPrefab;

    [Header("Generator Room Chance")]
    public bool UseRoomChance = false;
    [Range(0f, 1f)] public float StartChance = 0f;
    [Range(0f, 1f)] public float IncreaseChance = 0f;

    [Header("Dungeon Room Event")]
    public List<DungeonRoomEvents> SetupRoomEvents = new();
    public List<DungeonRoomEvents> EnterRoomEvents = new();
}

[CreateAssetMenu(
     fileName = "DungeonSettings",
    menuName = "Dungeon/Dungeon Map Settings"
)]
public class DungeonSettings : ScriptableObject
{
    [Header("Dungeon Type")]
    public DungeonType DungeonType;

    [Header("Dungeon Map Setting")]
    [Min(3)]public int Depth = 5;
    [Min(1)]public int Width = 4;
    [Min(1)]public int AntCount = 4;

    public List<RoomTypeSettings> Rooms = new();
    public RoomTypeSettings GetRoomSettings(RoomType roomType)
    {
        return Rooms.Find(room => room.RoomType == roomType);
    }
}
