using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MonsterSpawnData
{
    public GameObject MonsterPrefab;
    [Min(0)] public int FixedSpawnCount = 0;
    [Min(1)] public int SpawnWeight = 1;
}

[CreateAssetMenu(
     fileName = "DungeonRoomEvent",
    menuName = "Dungeon/Dungeon Room Event/Spawn Monster"
)]
public class DRE_SpawnMonster : DungeonRoomEvents
{
    [Min(1)] public int MonsterCountMin = 1;
    [Min(1)] public int MonsterCountMax = 1;
    public List<MonsterSpawnData> MonsterSpawnList = new();

    //기본값은 일반 몬스터
    protected virtual bool IsBoss => false;

    public override IEnumerator Execute()
    {
        DungeonManager manager = DungeonManager.Instance;
        if(manager == null) yield break;

        DungeonMonsterSpawn spawner = manager.GetMonsterSpawner().GetComponent<DungeonMonsterSpawn>();
        if(spawner == null) yield break;

        //현재 방 타입의 스포너 위치 적용
        RoomType roomType = manager.getDungeonRoom(manager.CurrentRoomId).RoomType;
        spawner.UpdateMonsterSpawner(roomType, this, IsBoss);

        yield break;
    }
}