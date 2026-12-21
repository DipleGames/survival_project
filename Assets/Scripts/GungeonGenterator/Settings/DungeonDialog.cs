using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DungeonScript
{
    public string Speaker = "";
    [TextArea(3, 6)]
    public string Script = "";
}

[CreateAssetMenu(
     fileName = "DungeonSettings",
    menuName = "Dungeon/Dungeon Dialog Settings"
)]
public class DungeonDialog : ScriptableObject
{
    public List<DungeonScript> dialog;
}
