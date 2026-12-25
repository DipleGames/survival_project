using System.Collections.Generic;
using System.Collections.ObjectModel;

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
    //씬 전환 및 진행도 데이터
    public static DungeonType SelectedDungeonType { get; set; } = DungeonType.None;
    public static int DungeonStage { get; set; } = 0;

    //현재 던전 정보
    public DungeonType CurrentDungeonType { get; }
    public int CurrentRoomId { get; private set; }
    public int BossRoomId { get; }

    //던전 맵 데이터
    public IReadOnlyDictionary<int, Room> DungeonMap { get; }
    public IReadOnlyDictionary<int, ReadOnlyCollection<int>> FloorMap { get; }
    public IReadOnlyDictionary<RoomType, DungeonRoomLayout> RoomLayouts { get; }

    //던전 데이터 초기화
    public DungeonDataset(DungeonType dungeonType, DungeonGenerator generator)
    {
        //현재 던전 정보 초기화
        CurrentDungeonType = dungeonType;
        CurrentRoomId = generator.StartId;
        BossRoomId = generator.BossId;

        //던전 전체 지도 초기화
        DungeonMap = new ReadOnlyDictionary<int, Room>(generator.DungeonMap);

        //층별 방 ID 읽기 전용 처리
        Dictionary<int, ReadOnlyCollection<int>> floors = new();

        foreach (var floor in generator.FloorMap) { floors.Add(floor.Key, floor.Value.AsReadOnly()); }
        FloorMap = new ReadOnlyDictionary<int, ReadOnlyCollection<int>>(floors);

        //방 타입별 레이아웃 초기화
        RoomLayouts = new ReadOnlyDictionary<RoomType, DungeonRoomLayout>(generator.RoomLayouts);
    }

    //현재 방 ID 갱신
    internal void setCurrentRoomId(int roomId) { CurrentRoomId = roomId; }
}
