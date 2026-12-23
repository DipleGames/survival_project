using System.Collections.Generic;
using UnityEngine;
using System;

public class ItemManager : Singleton<ItemManager>
{
    [Header("Item Data")]
    private readonly Dictionary<int, ItemInfo> byId = new();
    public Dictionary<int, int> haveItems = new();
    public event Action<int, int> OnItemCountChanged; // 아이템 수량 변경 시 호출되는 이벤트
    public List<Item> itemDatas = new();

    [SerializeField] private List<EquipmentItemInstance> equipmentInstances = new(); //장착 아이템 인스턴스 목록을 생성함

    [Header("Material Data")]
    public Dictionary<MaterialType, int> haveMaterials = new();

    public Dictionary<MaterialType, int> idByMaterialType = new()
    {
        { MaterialType.Wood, 2030001 }, { MaterialType.Bamboo, 2030005 },
        { MaterialType.BlackWood, 2030006 }, { MaterialType.Branch, 2030004 },
        { MaterialType.Fruit, 2010021 }, { MaterialType.BetterFruit, 2010022 },
        { MaterialType.BestFruit, 2010023 }, { MaterialType.Fish, 2010009 },
        { MaterialType.HighFish, 2010019 }, { MaterialType.SilkFish, 2010020 },
        { MaterialType.Patch, 2030007 }, { MaterialType.Vodka, 2030008 },
        { MaterialType.Rope, 2030009 }, { MaterialType.Bottle, 2030010 },
        { MaterialType.Salt, 1030003 }, { MaterialType.SeeSalt, 1030004 },
        { MaterialType.Stick, 1030001 }, { MaterialType.WaterBottle, 1030002 },
        { MaterialType.Rock, 2030003 }
    };

    public static Dictionary<int, MaterialType> materialTypeById = new();

    public Dictionary<Acquisition, string> aquisitionName = new()
    {
        { Acquisition.CraftTable, "제작대" }, { Acquisition.Logging, "벌목" },
        { Acquisition.Fishing, "낚시" }, { Acquisition.Bush, "채집" },
        { Acquisition.FishPot, "통발" }, { Acquisition.CampFire, "모닥불" },
        { Acquisition.Item, "아이템 사용" }
    };

    [Header("Debug")]
    [SerializeField] private bool giveTestItemsOnStart;

    private bool _initialized;
    public bool IsInitialized => _initialized;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        Initialize();
        DebugHaveItems();
    }

    // 개별 장비 생성 및 인벤토리 수량 증가
    public EquipmentItemInstance AddEquipmentInstance(
        int itemId, int maxDurability)
    {
        EquipmentItemInstance instance =
            new EquipmentItemInstance(itemId, maxDurability);

        equipmentInstances.Add(instance);
        AddItem(itemId, 1);

        return instance;
    }

    // 고유 ID를 기반으로 장비 인스턴스 조회
    public EquipmentItemInstance GetEquipmentInstance(string instanceId)
    {
        return equipmentInstances.Find(
            item => item.InstanceId == instanceId);
    }

    // 특정 ItemId의 사용 가능한 장비 인스턴스를 조회
    public EquipmentItemInstance GetAvailableEquipmentInstance(int itemId)
    {
        return equipmentInstances.Find(
            item => item.ItemId == itemId && !item.IsBroken);
    }

    // 개별 장비 제거 및 인벤토리 수량 감소
    public bool RemoveEquipmentInstance(string instanceId)
    {
        EquipmentItemInstance instance = GetEquipmentInstance(instanceId);

        if (instance == null)
            return false;

        // 보유 수량 차감 성공 시 인스턴스 제거
        if (!TryRemoveItem(instance.ItemId, 1))
            return false;

        equipmentInstances.Remove(instance);

        return true;
    }

    public bool Initialize()
    {
        if (_initialized)
            return true;

        try
        {
            ItemInfo[] rows = ItemData.LoadTable();
            byId.Clear();
            itemDatas.Clear();

            foreach (ItemInfo info in rows)
            {
                byId.Add(info.itemId, info);
                itemDatas.Add(new Item(info));
            }

            InitializeMaterialMapping();

            foreach (Item recipe in itemDatas)
            {
                foreach (var cost in recipe.NeedMaterials)
                {
                    if (cost.Value <= 0 || !idByMaterialType.TryGetValue(cost.Key, out int id) || !byId.ContainsKey(id))
                        throw new InvalidOperationException($"제작 재료 오류 {recipe.ItemId} / {cost.Key}");
                }
            }
        }
        catch (Exception e)
        {
            byId.Clear();
            itemDatas.Clear();
            Debug.LogError($"아이템 테이블 초기화 실패 {e.Message}", this);
            return false;
        }

        _initialized = true;

#if UNITY_EDITOR
        if (giveTestItemsOnStart)
            GiveTestItems();
#endif

        return true;
    }

    /// <summary>
    /// MaterialType에서 아이템 ID로 가는 매핑의 역방향 Dictionary를 구성한다.
    /// </summary>
    private void InitializeMaterialMapping()
    {
        materialTypeById.Clear();

        foreach (var pair in idByMaterialType)
            materialTypeById[pair.Value] = pair.Key;
    }

    /// <summary>
    /// 아이템 ID로 원본 아이템 정보를 조회한다.
    /// </summary>
    public ItemInfo GetItemInfo(int itemId)
    {
        return byId.TryGetValue(itemId, out ItemInfo info) ? info : null;
    }

    /// <summary>
    /// 보유 수량을 조회한다. 보유하지 않은 아이템은 0을 반환한다.
    /// </summary>
    public int GetItemCount(int itemId)
    {
        return haveItems.TryGetValue(itemId, out int count) ? count : 0;
    }

    /// <summary>
    /// 지정한 아이템을 보유 목록에 추가한다.
    /// </summary>
    public void AddItem(int itemId, int count)
    {
        if (count <= 0)
            return;

        if (!byId.ContainsKey(itemId))
        {
            Debug.LogWarning($"[ItemManager] 등록되지 않은 아이템 ID: {itemId}", this);
            return;
        }

        haveItems[itemId] = GetItemCount(itemId) + count;

        // 수량 증가 알림
        OnItemCountChanged?.Invoke(itemId, haveItems[itemId]);
    }

/*    public bool UseItem(int itemId, int count)
    {
        if (count <= 0)
            return false;
        if (!byId.ContainsKey(itemId))
        {
            Debug.LogWarning($"[ItemManager] 등록되지 않은 아이템 ID: {itemId}", this);
            return false;
        }
        if (GetItemCount(itemId) < count)
        {
            Debug.LogWarning($"[ItemManager] 아이템 ID: {itemId}의 보유 수량이 부족합니다.", this);
            return false;
        }
        return TryRemoveItem(itemId, count);
    }*/

    /// <summary>
    /// 보유 수량이 충분하면 차감하고 true를 반환한다.
    /// </summary>
    public bool TryRemoveItem(int itemId, int count)
    {
        if (count <= 0 || GetItemCount(itemId) < count)
            return false;

        int remaining = GetItemCount(itemId) - count;

        if (remaining == 0)
            haveItems.Remove(itemId);
        else
            haveItems[itemId] = remaining;

        // 수량 감소 알림
        OnItemCountChanged?.Invoke(itemId, remaining);
        return true;
    }

    // 모든 비용을 검증하고 일괄 차감한 뒤 수량 이벤트를 전달한다.
    internal bool TrySpendMaterials(Dictionary<int, int> costs)
    {
        if (costs == null || costs.Count == 0)
            return false;

        foreach (var pair in costs)
        {
            if (pair.Value <= 0 || GetItemCount(pair.Key) < pair.Value)
                return false;
        }

        foreach (var pair in costs)
        {
            int remaining = GetItemCount(pair.Key) - pair.Value;

            if (remaining == 0)
                haveItems.Remove(pair.Key);
            else
                haveItems[pair.Key] = remaining;
        }

        foreach (int id in costs.Keys)
            OnItemCountChanged?.Invoke(id, GetItemCount(id));

        return true;
    }

    [ContextMenu("보유 아이템 확인")]
    public void DebugHaveItems()
    {
        Debug.Log($"현재 보유 아이템 종류: {haveItems.Count}개");

        foreach (var item in haveItems)
        {
            ItemInfo info = GetItemInfo(item.Key);
            string itemName = info != null ? info.itemName : "알 수 없는 아이템";

            Debug.Log($"아이템: {itemName} / ID: {item.Key} / 수량: {item.Value}");
        }
    }

#if UNITY_EDITOR
    /// <summary>
    /// 에디터 테스트용 아이템 지급. 최초 초기화 시 한 번만 실행된다.
    /// </summary>
    private void GiveTestItems()
    {
        EquipmentManager equipment = FindObjectOfType<EquipmentManager>(true);

        foreach (ItemInfo item in byId.Values)
        {
            WeaponData weapon = equipment != null ? equipment.GetWeaponData(item) : null;

            if (weapon != null)
                AddEquipmentInstance(item.itemId, weapon.MaxDurability);
            else
                AddItem(item.itemId, Mathf.Min(item.maxCount, 3));
        }
    }
#endif

    // Load
    public void RestoreEquipmentInstances(int itemId, int maxDurability)
    {
        equipmentInstances.RemoveAll(instance => instance.ItemId == itemId);

        int count = GetItemCount(itemId);
        for (int i = 0; i < count; i++)
            equipmentInstances.Add(new EquipmentItemInstance(itemId, maxDurability));
    }

    public bool RestoreItems(List<ItemStackSaveData> savedItems)
    {
        if (!Initialize())
            return false;

        if (savedItems == null)
        {
            Debug.LogError("저장된 아이템 목록이 없습니다.");
            return false;
        }

        // 기존 수량과 합쳐지지 않도록 초기화
        haveItems.Clear();

        foreach (var item in savedItems)
        {
            if (item == null)
                continue;

            AddItem(item.itemId, item.count);
        }

        return true;
    }
}
