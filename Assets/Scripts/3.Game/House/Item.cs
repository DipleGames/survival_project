using System;
using System.Collections.Generic;
using UnityEngine;

public enum MaterialType
{
    Wood,
    Bamboo,
    BlackWood,
    Branch,
    Fruit,
    BetterFruit,
    BestFruit,
    Fish,
    HighFish,
    SilkFish,
    Patch,
    Vodka,
    Rope,
    Bottle,
    Flour,
    Salt,
    SeeSalt,
    Soil,
    Mud,
    Stick,
    WaterBottle,

    Rock,
    Count
}

public enum ItemType
{
    Facility = 0, // 기존 씬에 등록된 설치물 데이터와 호환
    Consumable = 1,
    Tool = 2,
    Material = 3,
    Piece = 4,
    Weapon = 5,
    Common = 6
}

public enum Acquisition
{
    CraftTable, CampFire, Logging, Bush, Fishing, FishPot, Item
}

public class Item
{

    /// <summary>
    /// XXXXXX
    /// ^^    : 01 = 아이템
    ///   ^^  : 아이템 종류 구분
    /// </summary>
    public int ItemId { get; }
    public string ItemName { get; }
    public ItemType Type { get; }
    public Dictionary<MaterialType, int> NeedMaterials { get; }
    public int ImageId { get; }
    public List<Acquisition> AcquisitionList { get; }
    public Dictionary<Acquisition, int> takeTimeByAcquisition { get; }
    public float CreateTime { get; }
    public bool IsConsumable { get; }
    public string ItemEffect {  get; }
    public string Description { get; }

    public Item(ItemInfo info)
    {
        ItemId = info.itemId;
        ItemName = info.itemName;
        ImageId = info.itemId;
        Type = (ItemType)info.itemType;
        IsConsumable = info.isConsumable == 1;
        ItemEffect = info.effect.Replace("\\n", "\n");
        Description = info.decription;

        NeedMaterials = new();
        AcquisitionList = new();
        takeTimeByAcquisition = new();

        // 기존 획득 경로와 제작 재료는 용도 분류와 별도이다.
        if (info.details?.sources != null)
        {
            foreach (var entry in info.details.sources)
            {
                Acquisition source = (Acquisition)entry.source;
                AcquisitionList.Add(source);
                takeTimeByAcquisition.Add(source, entry.seconds);
            }
        }

        if (info.details?.materials != null)
        {
            foreach (var cost in info.details.materials)
                NeedMaterials.Add((MaterialType)cost.type, cost.count);
        }
    }
}
