using System.Collections.Generic;

public enum RoomType
{
    Start,
    Normal,
    Shop,
    Treasure,
    Elite,
    Boss,
}

public sealed class DungeonRoomNode
{
    //현재 방의 위치 (층수 * 100 + 인덱스)

    public int RoomId { get; }                          //방 ID
    public RoomType RoomType { get; private set; }      //방 타입
    public bool IsComplete { get; private set; }        //방 클리어 여부
    private readonly HashSet<int> neighbors = new();    //방 연결
    private bool IsGenerated;                           //생성 완료 여부

    //연결된 방 ID만 공개하고 원본 집합은 내부에서 관리
    public IEnumerable<int> Neighbors
    {
        get { foreach (int roomId in neighbors) yield return roomId; }
    }

    public DungeonRoomNode(int _Id, RoomType _type = RoomType.Normal)
    {
        RoomId = _Id;
        RoomType = _type;
    }

    //방 타입 설정
    internal void SetRoomType(RoomType roomType)
    {
        if (IsGenerated) return;
        RoomType = roomType;
    }

    //방 연결
    internal void AddNeighbor(int neighborId)
    {
        if (IsGenerated || RoomId == neighborId) return;
        neighbors.Add(neighborId);
    }

    //해당 방과 연결되어 있는지 확인
    public bool HasNeighbor(int roomId){ return neighbors.Contains(roomId); }

    //생성 완료 후 방 타입과 연결 정보 변경 제한
    internal void CompleteGeneration(){ IsGenerated = true; }

    //방 클리어 처리
    internal void RoomComplete(){ IsComplete = true; }
}
