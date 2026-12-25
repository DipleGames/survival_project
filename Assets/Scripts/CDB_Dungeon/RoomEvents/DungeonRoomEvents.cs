using System.Collections;
using UnityEngine;

public abstract class DungeonRoomEvents : ScriptableObject
{
    public virtual IEnumerator Execute() { yield break; }
}