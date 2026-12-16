using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DungeonRoomEvents : ScriptableObject
{
    public virtual IEnumerator Execute() { yield break; }
}