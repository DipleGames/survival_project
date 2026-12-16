
using System;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    [SerializeField] private ItemInventory itemInventory;
    private readonly Dictionary<EquipmentSlotType, int> equippedItems = new();

    public int EquippedItemId => GetEquippedItemId(EquipmentSlotType.Weapon);

    public bool HasEquippedItem => IsEquipped(EquipmentSlotType.Weapon);

    private ItemManager itemManager;
    public event Action OnEquipmentChanged;

    //private readonly Dictionary<int, int> durabilityByItemId = new(); //내구도
    private EquipmentItemInstance equippedInstance;


    // 장착 가능한 아이템 타입을 정의, WeaponData를 참조해 무기 장착 여부를 확인
    [Header("Weapon Data")]
    [SerializeField] private WeaponEquipment[] weapons;

    private WeaponEquipment equippedWeapon; // WeaponData를 참조하는 무기 장착 스크립트, 현재 장착된 무기 정보를 저장
    public WeaponData EquippedWeaponData => equippedWeapon == null ? null : equippedWeapon.Data;



    private void Start()
    {
        itemManager = ItemManager.Instance;

        // 아이템 매니저에 있는 아이템 증감 이벤트 구독
        if(itemManager != null)
        {
            itemManager.OnItemCountChanged += HandleItemCountChanged;
        }
    }

    private void OnDestroy()
    {
        if (itemManager != null)
        {
            itemManager.OnItemCountChanged -= HandleItemCountChanged;
        }
    }

    private void HandleItemCountChanged(int itemId, int count)
    {
        if (count <= 0)
        {
            OnItemRemoved(itemId);
        }
    }
    // 아이템이 어느 슬롯에 장착되는지 반환
    public EquipmentSlotType GetSlotType(ItemInfo item)
    {
        if (item == null)
            return EquipmentSlotType.None;

        ItemType type = (ItemType)item.itemType;

        // 기존 Weapon 타입은 자동으로 무기 슬롯 사용
        if (type == ItemType.Weapon)
            return EquipmentSlotType.Weapon;

        switch (item.equipmentSlotType)
        {
            case EquipmentSlotType.Mining:
            case EquipmentSlotType.Logging:
            case EquipmentSlotType.Fishing:

                // 생활 도구는 Tool 타입만 허용
                if (type == ItemType.Tool)
                    return item.equipmentSlotType;

                break;

            case EquipmentSlotType.Seed:

                // 씨앗으로 지정한 아이템
                return EquipmentSlotType.Seed;
        }

        return EquipmentSlotType.None;
    }


    // Tool, Weapon 장착 가능 여부 확인
    public bool CanEquipItem(ItemInfo item)
    {
        return GetSlotType(item) != EquipmentSlotType.None;
    }
    // 해당슬롯에 장착 가능한 아이템인지 확인
    public bool CanEquipItem(ItemInfo item, EquipmentSlotType slotType)
    {
        if (item == null)
            return false;

        if (slotType == EquipmentSlotType.None)
            return false;

        return GetSlotType(item) == slotType;
    }
    

    // 특정 슬롯에 장착가능한 아이템 ID 반환
    public int GetEquippedItemId(EquipmentSlotType slotType)
    {
        if (equippedItems.TryGetValue(slotType, out int itemId))
        {
            return itemId;
        }

        return -1;
    }
    // 특정 슬롯의 장착 여부 확인
    public bool IsEquipped(EquipmentSlotType slotType)
    {
        return GetEquippedItemId(slotType) >= 0;
    }
    // 특정 슬롯에 장착된 아이템 정보 반환
    public ItemInfo GetEquippedItem(EquipmentSlotType slotType)
    {
        int itemId = GetEquippedItemId(slotType);

        if (itemId < 0 || itemManager == null)
            return null;

        return itemManager.GetItemInfo(itemId);
    }

    // 아이템 장착 및 교체
    
    public bool EquipItem(ItemInfo item)
    {
        EquipmentSlotType slotType = GetSlotType(item);

        return EquipItem(item, slotType);
    }
    public bool EquipItem(
    ItemInfo item,
    EquipmentSlotType slotType)
    {
        if (itemManager == null)
            itemManager = ItemManager.Instance;

        // 1. 아이템 및 매니저 확인
        if (item == null || itemManager == null)
            return false;

        // 등록된 아이템 데이터 사용
        item = itemManager.GetItemInfo(item.itemId);

        // 2. 해당 슬롯에 장착 가능한지 확인
        if (!CanEquipItem(item, slotType))
        {
            Debug.Log("해당 슬롯에 장착할 수 없는 아이템입니다.");
            return false;
        }

        // 3. 실제 보유 여부 확인
        if (itemManager.GetItemCount(item.itemId) <= 0)
            return false;

        // 4. 이미 같은 아이템이 장착된 경우
        if (GetEquippedItemId(slotType) == item.itemId)
            return false;

        // 5. 무기 슬롯인 경우 기존 무기 시스템 사용
        if (slotType == EquipmentSlotType.Weapon)
        {
            WeaponEquipment nextWeapon = FindWeapon(item.itemId);

            EquipmentItemInstance nextInstance = null;

            if (nextWeapon != null)
            {
                nextInstance =
                    itemManager.GetAvailableEquipmentInstance(item.itemId);

                if (nextInstance == null)
                {
                    Debug.Log("사용 가능한 장비 인스턴스가 없습니다.");
                    return false;
                }
            }

            equippedWeapon = nextWeapon;
            equippedInstance = nextInstance;
        }

        // 6. 해당 슬롯의 아이템 ID 저장
        equippedItems[slotType] = item.itemId;

        // 7. 무기가 변경된 경우에만 스탯 갱신
        if (slotType == EquipmentSlotType.Weapon)
        {
            RefreshPlayerStats();
        }

        // 8. 장착 UI 갱신
        OnEquipmentChanged?.Invoke();

        Debug.Log($"장착 성공 : {slotType} / {item.itemName}");

        return true;
    }

    // 장착 해제
    public void UnequipItem()
    {
        UnequipItem(EquipmentSlotType.Weapon);
    }
    public void UnequipItem(EquipmentSlotType slotType)
    {
        if (!equippedItems.Remove(slotType))
            return;

        // 무기 슬롯 해제 시 기존 무기 데이터 초기화
        if (slotType == EquipmentSlotType.Weapon)
        {
            equippedWeapon = null;
            equippedInstance = null;

            RefreshPlayerStats();
        }

        OnEquipmentChanged?.Invoke();

        Debug.Log($"장착 해제 : {slotType}");
    }

    // 장착된 아이템 정보 반환
    public ItemInfo GetEquippedItem()
    {
        return GetEquippedItem(EquipmentSlotType.Weapon);
    }
    public void LoadEquipment(PlayerSaveData data)
    {
        itemManager = ItemManager.Instance;

        if (itemManager == null || data == null)
            return;

        // 이전 장착 정보 초기화
        equippedItems.Clear();

        equippedWeapon = null;
        equippedInstance = null;

        // 기존 무기 인스턴스 복원
        if (weapons != null)
        {
            foreach (WeaponEquipment weapon in weapons)
            {
                if (weapon == null || weapon.Data == null)
                    continue;

                itemManager.RestoreEquipmentInstances(
                    weapon.InventoryItemId,
                    weapon.Data.MaxDurability
                );
            }
        }
        // 슬롯별 장착 정보 복원
        RestoreSlot(data.equippedItemId,EquipmentSlotType.Weapon);
        RestoreSlot(data.miningItemId,EquipmentSlotType.Mining);
        RestoreSlot(data.loggingItemId,EquipmentSlotType.Logging);
        RestoreSlot(data.fishingItemId,EquipmentSlotType.Fishing);
        RestoreSlot(data.seedItemId,EquipmentSlotType.Seed);
        RefreshPlayerStats();
        OnEquipmentChanged?.Invoke();
    }

    private void RestoreSlot(int itemId,EquipmentSlotType slotType)
    {
        if (itemId < 0)
            return;

        ItemInfo item = itemManager.GetItemInfo(itemId);

        if (item == null)
            return;

        EquipItem(item, slotType);
    }

    // 장착된 아이템이 제거되면 해제
    public void OnItemRemoved(int itemId)
    {
        if (itemManager != null &&
            itemManager.GetItemCount(itemId) > 0)
        {
            return;
        }

        ItemInfo item = itemManager?.GetItemInfo(itemId);

        EquipmentSlotType slotType = GetSlotType(item);

        if (slotType == EquipmentSlotType.None)
            return;

        if (GetEquippedItemId(slotType) == itemId)
        {
            UnequipItem(slotType);
        }
    }
    private WeaponEquipment FindWeapon(int itemId)
    {
        if (weapons == null)
            return null;

        foreach (WeaponEquipment weapon in weapons)
        {
            if (weapon == null)
                continue;

            if (weapon.InventoryItemId == itemId)
                return weapon;
        }

        return null;
    }

    //장착된 무기의 BaseDamage를 플레이어의 AttackPower 보너스로 적용
    public IEnumerable<Stat> GetEquipmentBonuses()
    {
        if (EquippedWeaponData == null)
            return Array.Empty<Stat>();

        return new[]
        {
            new Stat
            {
                  type = StatType.AttackPower, value = EquippedWeaponData.BaseDamage
            }
        };
    }

    //Player의 스탯을 장착된 무기의 보너스를 합산하여 갱신
    private void RefreshPlayerStats()
    {
        Player player = FindObjectOfType<Player>();

        if (player == null)
            return;

        player.ApplyEquipmentStats(GetEquipmentBonuses());

        Debug.Log($"[EquipmentManager] 최종 공격력: " + $"{player.Status.GetStat(StatType.AttackPower)}");
    }


    public int GetCurrentDurability()
    {
        if (equippedInstance == null)
            return 0;

        return equippedInstance.CurrentDurability; //생성된 인스턴스의 내구도를 반환
    }

    public float GetDurabilityNormalized()
    {
        if (equippedInstance  == null || EquippedWeaponData == null || EquippedWeaponData.MaxDurability <= 0)
            return 0f;

        return (float)equippedInstance.CurrentDurability / EquippedWeaponData.MaxDurability;
    }

    public void ConsumeDurability(int amount)
    {
        if (equippedInstance == null || amount <= 0)
            return;

        // 1. 현재 장착한 장비 인스턴스의 내구도 감소
        equippedInstance.ConsumeDurability(amount);

        // 2. 내구도 0 도달 시 장비 파괴
        if (equippedInstance.IsBroken)
        {
            int brokenItemId = equippedInstance.ItemId;
            string brokenInstanceId = equippedInstance.InstanceId;

            // 개별 인스턴스 제거 및 보유 수량 1 감소
            if (!itemManager.RemoveEquipmentInstance(brokenInstanceId))
                return;

            Debug.Log($"아이템 파괴: {brokenItemId}, {brokenInstanceId}");

            // 장착 해제 및 플레이어 스탯 복원
            UnequipItem();

            // 일반 인벤토리 UI 갱신
            itemInventory.RefreshInventory();


            // 아이템 제거 자체는 퀵슬롯 매니저쪽에 있고, 장비아이템은 추후 다른방향으로 처리 예정
/*            // 마지막 아이템이 파괴되었다면 퀵슬롯에서도 제거
            if (itemManager.GetItemCount(brokenItemId) == 0)
            {
                QuickSlot.ClearItemFromAll(brokenItemId);
            }*/

            return;
        }

        // 3. 남은 내구도를 장착 UI에 반영
        OnEquipmentChanged?.Invoke();
    }

#if UNITY_EDITOR
    [ContextMenu("Test/내구도 50 감소")]
    private void TestConsumeDurability()
    {
        if (equippedInstance == null)
            return;

        EquipmentItemInstance testInstance = equippedInstance;
        int maxDurability = EquippedWeaponData.MaxDurability;

        ConsumeDurability(50);

        Debug.Log(
            $"인스턴스 ID: {testInstance.InstanceId}, " + $"남은 내구도: {testInstance.CurrentDurability} / " +  $"{maxDurability}"
        );
    }
#endif
}
