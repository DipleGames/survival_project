using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ItemInfo
{
    public int ID;
    public string Name;
    public string Item_Type;
    public string Acquisition_Method;
    public int Max_Count;
    public int isConsumable;

    public int itemId => ID;
    public string itemName => Name;
    public int maxCount => Max_Count;

    public int itemType => Item_Type switch
    {
        "Weapon" => (int)ItemType.Weapon,
        "Tool" => (int)ItemType.Tool,
        "Consumable" => (int)ItemType.Consumable,
        "Common" => (int)ItemType.Common,
        _ => -1
    };

    [NonSerialized] public ItemDetails details;
    public string effect => details?.effect ?? "";
    public string decription => details?.description ?? "";
}

[Serializable]
public class ItemDetails
{
    public int id;
    public int legacyIcon;
    public string effect;
    public string description;
    public Source[] sources;
    public Cost[] materials;

    [Serializable]
    public class Source
    {
        public int source;
        public int seconds;
    }

    [Serializable]
    public class Cost
    {
        public int type;
        public int count;
    }
}

// 기존 StartTitle 컴포넌트와 연결을 유지한다. 로드에는 씬 인스턴스가 필요 없다.
public class ItemData : MonoBehaviour
{
    [Serializable]
    private class Table
    {
        public ItemInfo[] items;
    }

    [Serializable]
    private class ExtraTable
    {
        public ItemDetails[] details;
    }

    public static ItemInfo[] LoadTable()
    {
        TextAsset file = Resources.Load<TextAsset>("Data/ItemTable");

        if (file == null)
            throw new FileNotFoundException("Resources/Data/ItemTable.json");

        ItemInfo[] items = JsonUtility.FromJson<Table>(file.text)?.items;

        if (items == null || items.Length == 0)
            throw new InvalidDataException("ItemTable.items가 비어 있습니다.");

        Dictionary<int, ItemInfo> index = new();

        foreach (ItemInfo item in items)
        {
            if (item == null || item.ID <= 0 || item.itemType < 0 || item.Max_Count < 1 ||
                string.IsNullOrWhiteSpace(item.Name) || string.IsNullOrWhiteSpace(item.Acquisition_Method) ||
                (item.isConsumable != 0 && item.isConsumable != 1) || index.ContainsKey(item.ID))
            {
                throw new InvalidDataException($"아이템 행 오류 또는 ID 중복 {item?.ID}");
            }

            index.Add(item.ID, item);
        }

        TextAsset extra = Resources.Load<TextAsset>("Data/ItemDetails");

        if (extra == null)
            return items;

        ItemDetails[] details = JsonUtility.FromJson<ExtraTable>(extra.text)?.details;

        if (details == null)
            throw new InvalidDataException("ItemDetails.details를 확인하세요.");

        foreach (ItemDetails detail in details)
        {
            if (detail == null || !index.TryGetValue(detail.id, out ItemInfo item) || item.details != null)
                throw new InvalidDataException($"상세 데이터 ID 오류 {detail?.id}");

            item.details = detail;
        }

        return items;
    }

    // 이전 ID와 새 ID가 같은 숫자여도 서로 다른 아이템일 수 있다.
    public static Sprite LoadIcon(int id)
    {
        Sprite sprite = Resources.Load<Sprite>($"ItemV2/{id}");

        if (sprite != null)
            return sprite;

        ItemInfo item = ItemManager.Instance?.GetItemInfo(id);
        int legacyId = item?.details?.legacyIcon ?? 0;

        if (legacyId > 0)
            return Resources.Load<Sprite>($"Item/{legacyId}");

        return Resources.Load<Sprite>("ItemV2/Unknown");
    }
}
