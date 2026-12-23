using System.Collections.Generic;
using UnityEngine;

// GameSceneUI에 하나만 배치. 아이템 수량은 ItemManager에서만 변경한다.
[DisallowMultipleComponent]
public class ItemActionController : MonoBehaviour
{
    [SerializeField] private ItemInventory inventory;
    [SerializeField] private QuickSlotManager quickSlots;
    [SerializeField] private EquipmentManager equipment;
    [SerializeField] private ItemUseController itemUse;

    public EquipmentManager Equipment => equipment;
    public QuickSlotManager QuickSlots => quickSlots;

    private void Awake()
    {
        if (inventory == null || quickSlots == null || equipment == null || itemUse == null)
        {
            Debug.LogError("ItemActionController의 Inspector 참조를 확인하세요.", this);
            enabled = false;
        }
    }

    private ItemManager Items => ItemManager.Instance;

    private bool Ready => isActiveAndEnabled && Items != null && Items.IsInitialized;

    private ItemInfo GetOwned(int itemId)
    {
        if (!Ready || Items.GetItemCount(itemId) <= 0)
            return null;

        return Items.GetItemInfo(itemId);
    }

    // 종류별 슬롯 수와 정수 범위 확인. 수량 제한은 기존 인벤토리 정책 유지
    private bool CanAdd(ItemInfo item, int count)
    {
        if (item == null || count <= 0 || count > int.MaxValue - Items.GetItemCount(item.itemId))
            return false;

        return inventory.CanStore(item) && equipment.CanCreateInstance(item);
    }

    public bool TryAddItem(int itemId, int count = 1)
    {
        if (!Ready)
            return false;

        ItemInfo item = Items.GetItemInfo(itemId);

        if (!CanAdd(item, count))
            return false;

        AddValidated(item, count);
        return true;
    }

    private void AddValidated(ItemInfo item, int count)
    {
        WeaponData data = equipment.GetWeaponData(item);

        if (data == null)
        {
            Items.AddItem(item.itemId, count);
            return;
        }

        // AddEquipmentInstance 내부에서 이미 수량이 증가한다.
        for (int i = 0; i < count; i++)
            Items.AddEquipmentInstance(item.itemId, data.MaxDurability);
    }

    public bool TryMoveInventory(ItemInvenSlot from, ItemInvenSlot to)
    {
        if (!Ready || from == null || to == null || from.inventory != inventory || to.inventory != inventory)
            return false;

        return inventory.TryMoveItem(from, to);
    }

    public bool TrySetQuickSlot(QuickSlot slot, ItemInfo item)
    {
        if (!Ready)
            return false;

        if (item == null)
            return quickSlots.TrySetSlotItem(slot, null);

        ItemInfo owned = GetOwned(item.itemId);
        return owned != null && quickSlots.TrySetSlotItem(slot, owned);
    }

    public bool TryEquip(int itemId)
    {
        ItemInfo item = GetOwned(itemId);
        return item != null && equipment.EquipItem(item, ItemRules.GetSlotType(item));
    }

    public bool TryEquip(int itemId, EquipmentSlotType slot)
    {
        ItemInfo item = GetOwned(itemId);
        return item != null && equipment.EquipItem(item, slot);
    }

    public bool TryUnequip(EquipmentSlotType slot)
    {
        if (!Ready || !equipment.IsEquipped(slot))
            return false;

        equipment.UnequipItem(slot);
        return true;
    }

    // 일반 아이템 사용. 장착 가능한 아이템은 해당 슬롯에 장착한다.
    public bool TryUse(int itemId)
    {
        ItemInfo item = GetOwned(itemId);

        if (ItemRules.CanEquipItem(item))
            return TryEquip(itemId);

        return Time.timeScale != 0f && ItemRules.CanConsume(item) && itemUse.TryUseConsumable(item);
    }

    public bool TryUseQuickSlot(QuickSlot slot)
    {
        if (!Ready || Time.timeScale == 0f)
            return false;

        ItemInfo item = quickSlots.GetItem(slot);

        if (!ItemRules.CanRegisterQuickSlot(item))
            return false;

        return TryUse(item.itemId);
    }

    public bool TryDropOnQuickSlot(GameObject source, QuickSlot target)
    {
        if (!Ready || source == null || !quickSlots.Contains(target))
            return false;

        if (source.TryGetComponent(out QuickSlot quick))
            return quickSlots.TrySwap(quick, target);

        if (source.TryGetComponent(out ItemInvenSlot from) && from.inventory == inventory && from.ItemInfo != null)
            return TrySetQuickSlot(target, from.ItemInfo);

        return false;
    }

    public bool TryDropOnEquipment(GameObject source, EquipmentSlotType target)
    {
        if (!Ready || source == null)
            return false;

        if (source.TryGetComponent(out EquipmentListItemUI row) && row.ItemInfo != null)
            return TryEquip(row.ItemInfo.itemId, target);

        if (source.TryGetComponent(out ItemInvenSlot from) && from.inventory == inventory && from.ItemInfo != null)
            return TryEquip(from.ItemInfo.itemId, target);

        return false;
    }

    // 제작은 모든 재료의 총 소모량과 결과물 공간을 먼저 확인한다.
    public bool TryCraft(Item recipe, int count)
    {
        if (!Ready || recipe == null || !Items.itemDatas.Contains(recipe) || recipe.NeedMaterials.Count == 0)
            return false;

        ItemInfo output = Items.GetItemInfo(recipe.ItemId);

        if (!CanAdd(output, count))
            return false;

        Dictionary<int, int> costs = new();

        foreach (var pair in recipe.NeedMaterials)
        {
            if (!Items.idByMaterialType.TryGetValue(pair.Key, out int id) || pair.Value <= 0)
                return false;

            costs.TryGetValue(id, out int previous);
            long total = previous + (long)pair.Value * count;

            if (total > Items.GetItemCount(id) || equipment.GetWeaponData(Items.GetItemInfo(id)) != null)
                return false;

            costs[id] = (int)total;
        }

        if (!Items.TrySpendMaterials(costs))
            return false;

        AddValidated(output, count);
        return true;
    }
}
