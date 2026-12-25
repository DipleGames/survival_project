using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DunegonButtonSettings
{
    public RoomType RoomType;
    [Header("Button Sprites")]
    [SerializeField] public Sprite BtnSprite;
}

[CreateAssetMenu(
     fileName = "DungeonUIButtonSettings",
    menuName = "Dungeon/Dungeon UI Settings"
)]
public class DungeonUISettings : ScriptableObject
{
    public List<DunegonButtonSettings> BtnSprites = new();
    public DunegonButtonSettings GetBtnSprites(RoomType roomType)
    {
        return BtnSprites.Find(room => room.RoomType == roomType);
    }
}
