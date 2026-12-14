using System;
using System.Collections.Generic;

/*
    None = 0    //던전 타입이 없는 경우로 저장하지 않는 타입

    Earth   = 1
    Wind    = 2
    Water   = 3
    Fire    = 4
    Dark    = 5

    DungeonType의 enum 값이 1(Earth), 2(Wind), 3(Water)인 던전을 클리어 했다는 의미
    {
        "dungeon": {"completedDungeons": [1, 2, 3]}
    }
 */

[Serializable]
public class DungeonSaveData
{
    // 클리어한 던전 타입 목록
    public List<DungeonType> completedDungeons = new();
}