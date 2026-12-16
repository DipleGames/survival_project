using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
     fileName = "DungeonRoomEvent",
    menuName = "Dungeon/Dungeon Room Event/Spawn Boss"
)]
public class DRE_SpawnBoss : DRE_SpawnMonster
{
    protected override bool IsBoss => true;
}