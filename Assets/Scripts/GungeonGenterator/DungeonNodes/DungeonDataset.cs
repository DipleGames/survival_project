using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


using Room = DungeonRoomNode;

public enum DungeonType
{
    None = 0,
    Earth = 1,
    Wind = 2,
    Water = 3,
    Fire = 4,
    Dark = 5
}

public class DungeonDataset
{
    //마을에서 선택한 던전 타입
    public static DungeonType SelectedDungeonType { get; set; } = DungeonType.None;
    //[!임시!] 던전 타입 클리어 진행도 : DungeonType 참조
    public static int DungeonProgress { get; set; } = 0;

    //던전 전체 지도(graph) : 방 Id를 key로, 방 정보를 value로 저장
    public SortedDictionary<int, Room> DungeonMap = new SortedDictionary<int, Room>();
    //층별로 방 Id를 저장
    public Dictionary<int, List<int>> FloorMap = new Dictionary<int, List<int>>();
    //방 타입별로 방 레이아웃을 저장하고 있음
    public Dictionary<RoomType, DungeonRoomLayout> RoomLayouts { get; set; } = new();

    // 전부 지워버림
    public void Clear()
    {
        DungeonMap.Clear();
        FloorMap.Clear();
        RoomLayouts.Clear();
    }
}
