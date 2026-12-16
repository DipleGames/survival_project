using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
     fileName = "DungeonRoomEvent",
    menuName = "Dungeon/Dungeon Room Event/Preset/Debug"
)]
public class DRE_DebugLog : DungeonRoomEvents
{
    public string Text;
    public override IEnumerator Execute()
    {
        Debug.LogWarning(Text);
        yield break;
    }
}
