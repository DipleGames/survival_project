using System.Collections;
using UnityEngine;

public abstract class DungeonIntroEvent : ScriptableObject
{
    public abstract IEnumerator Execute();
}
