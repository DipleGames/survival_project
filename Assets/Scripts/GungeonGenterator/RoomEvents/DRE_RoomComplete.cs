using System.Collections;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DRE_RoomComplete",
    menuName = "Dungeon/Dungeon Room Event/Complete"
)]
public class DRE_RoomComplete : DungeonRoomEvents
{
    public override IEnumerator Execute()
    {
        DungeonManager.Instance.RoomComplete();
        yield break;
    }
}