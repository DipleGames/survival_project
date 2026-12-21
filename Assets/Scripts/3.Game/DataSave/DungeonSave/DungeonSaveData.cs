using System;
using System.Collections.Generic;

/*
    None = 0    //던전 타입이 없는 경우로 저장하지 않는 타입

    Earth   = 1
    Wind    = 2
    Water   = 3
    Fire    = 4
    Dark    = 5
 */

[Serializable]
public class DungeonSaveData
{
    //던전 클리어 진행도
    public int DungeonStage = 0;
}