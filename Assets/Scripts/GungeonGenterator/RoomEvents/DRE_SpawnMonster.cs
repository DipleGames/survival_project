using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MonsterSpawnData
{
    public GameObject MonsterPrefab;
    [Min(0)] public int FixedSpawnCount = 0;
    [Min(0)] public int SpawnWeight = 0;
}

[CreateAssetMenu(
     fileName = "DungeonRoomEvent",
    menuName = "Dungeon/Dungeon Room Event/Spawn Monster"
)]
public class DRE_SpawnMonster : DungeonRoomEvents
{
    [Min(0)] public int MonsterCountMin = 0;
    [Min(0)] public int MonsterCountMax = 0;
    public List<MonsterSpawnData> MonsterSpawnList = new();

    //기본값은 일반 몬스터
    protected virtual bool IsBoss => false;

    public override IEnumerator Execute()
    {
        DungeonManager manager = DungeonManager.Instance;
        if (manager == null) yield break;

        //몬스터 스포너 확인
        DungeonMonsterSpawn spawner = manager.GetMonsterSpawner();
        if (spawner == null){ Debug.LogError("DungeonMonsterSpawn을 찾을 수 없습니다."); yield break; }

        //몬스터 생성
        spawner.SpawnMonsters(this, IsBoss);

        //생존 몬스터가 없을 경우 예외 처리
        if (!manager.HasAliveMonster)
        {
            Debug.LogError($"[{name}] 몬스터가 생성되지 않았습니다. 스폰 설정을 확인해주세요.");
            manager.RoomComplete();
        }
    }
}