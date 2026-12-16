using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class QuickSlotManager : MonoBehaviour
{
    [SerializeField] private QuickSlot[] quickSlots;

    private ItemManager itemManager;
    private QuickSlotModel model;

    private void Awake()
    {
        model = new QuickSlotModel(quickSlots.Length);
    }

    private void Start()
    {
        itemManager = ItemManager.Instance;

        if (itemManager == null || !itemManager.Initialize())
        {
            Debug.LogError("ItemManager를 초기화할 수 없습니다.", this);
            enabled = false;
            return;
        }

        itemManager.OnItemCountChanged += HandleItemCountChanged;
        RefreshAllSlots();
    }

    private void OnDestroy()
    {
        if (itemManager != null)
            itemManager.OnItemCountChanged -= HandleItemCountChanged;
    }
    // 유효한 인덱스인지 확인
    private bool IsValidIndex(int index)
    {
        return model != null && index >= 0 && index < model.Count;
    }

    // 슬롯 UI에 해당하는 번호 조회
    private int GetIndex(QuickSlot slot)
    {
        return slot == null ? -1 : Array.IndexOf(quickSlots, slot);
    }
    // 인덱스에 해당하는 슬롯 UI 조회
    public QuickSlot GetSlot(int index)
    {
        return IsValidIndex(index) ? quickSlots[index] : null;
    }

    // 퀵슬롯에서 자신의 등록정보를 조회하는데 사용
    public ItemInfo GetItem(QuickSlot slot)
    {
        return GetItem(GetIndex(slot));
    }
    // 인덱스에 해당하는 등록정보 조회
    private ItemInfo GetItem(int index)
    {
        if (!IsValidIndex(index) || itemManager == null)
            return null;

        int itemId = model.GetItemId(index);

        return itemId == -1 ? null : itemManager.GetItemInfo(itemId);
    }

    // 외부에서 슬롯 등록 변경 요청
    public void SetSlotItem(QuickSlot slot, ItemInfo item)
    {
        int index = GetIndex(slot);

        if (!IsValidIndex(index) || itemManager == null)
            return;

        if (item != null)
        {
            // 임시 처리 : 무기 아이템 퀵슬롯 등록 제한
            if ((ItemType)item.itemType == ItemType.Weapon)
                return;

            if (itemManager.GetItemInfo(item.itemId) == null || itemManager.GetItemCount(item.itemId) <= 0)
                return;
        }

        // 원본 데이터를 먼저 변경
        model.SetItemId(index, item != null ? item.itemId : -1);

        // 변경된 데이터를 화면에 반영
        RefreshSlotAt(index);
    }
    // 외부에서 슬롯 갱신 요청시
    public void RefreshSlot(QuickSlot slot)
    {
        int index = GetIndex(slot);

        if (IsValidIndex(index))
            RefreshSlotAt(index);
    }
    // 슬롯 갱신
    private void RefreshSlotAt(int index)
    {
        QuickSlot slot = quickSlots[index];
        if (slot == null)
            return;

        ItemInfo item = GetItem(index);
        int count = item == null ? 0 : itemManager.GetItemCount(item.itemId);

        slot.Render(item, count);
    }
    // 전체슬롯 갱신
    private void RefreshAllSlots()
    {
        for (int i = 0; i < model.Count; i++)
            RefreshSlotAt(i);
    }
    // 아이템 수량 변경 이벤트 처리
    private void HandleItemCountChanged(int itemId, int remaining)
    {
        for (int i = 0; i < model.Count; i++)
        {
            if (model.GetItemId(i) != itemId)
                continue;

            if (remaining <= 0)
                model.SetItemId(i, -1);

            RefreshSlotAt(i);
        }
    }

    // 저장 정보는 UI가 아닌 Model에서 가져오기
    public List<QuickSlotSaveData> CallQuickSlotData()
    {
        var data = new List<QuickSlotSaveData>();

        for (int i = 0; i < model.Count; i++)
        {
            data.Add(new QuickSlotSaveData
            {
                slotIndex = i,
                itemId = model.GetItemId(i)
            });
        }

        return data;
    }

    public void LoadQuickSlotData(List<QuickSlotSaveData> data)
    {
        if (itemManager == null)
            return;

        model.Clear();

        if (data != null)
        {
            foreach (QuickSlotSaveData savedSlot in data)
            {
                if (savedSlot == null || !IsValidIndex(savedSlot.slotIndex) || savedSlot.itemId == -1)
                    continue;

                ItemInfo item = itemManager.GetItemInfo(savedSlot.itemId);

                if (item == null || itemManager.GetItemCount(savedSlot.itemId) <= 0)
                    continue;

                // 임시 처리 : 무기 아이템 퀵슬롯 복원 제한
                if ((ItemType)item.itemType == ItemType.Weapon)
                    continue;

                model.SetItemId(savedSlot.slotIndex, savedSlot.itemId);
            }
        }

        RefreshAllSlots();
    }

    public void HandleDrop(QuickSlot targetSlot, PointerEventData eventData)
    {
        int targetIndex = GetIndex(targetSlot);

        if (!IsValidIndex(targetIndex) || itemManager == null || eventData.pointerDrag == null)
            return;

        // 장착 슬롯 → 퀵슬롯
        EquipmentSlotUI fromEquipment =
            eventData.pointerDrag.GetComponent<EquipmentSlotUI>();

        if (fromEquipment != null)
        {
            EquipmentManager equipmentManager =
                fromEquipment.EquipmentManager;

            if (equipmentManager == null)
                return;

            // 드래그를 시작한 장착 슬롯 종류
            EquipmentSlotType slotType =
                fromEquipment.SlotType;

            ItemInfo equippedItem =
                equipmentManager.GetEquippedItem(slotType);

            if (equippedItem == null)
                return;

            // 임시 처리 : 장착 중인 무기는 퀵슬롯으로 이동 불가
            if ((ItemType)equippedItem.itemType == ItemType.Weapon)
                return;

            ItemInfo previousItem = GetItem(targetIndex);

            // 퀵슬롯에 기존 아이템이 있는 경우
            if (previousItem != null)
            {
                // 같은 장착 슬롯에 들어갈 수 있는 경우만 교환
                if (!equipmentManager.EquipItem(
                    previousItem,
                    slotType))
                {
                    return;
                }
            }
            else
            {
                equipmentManager.UnequipItem(slotType);
            }

            SetSlotItem(targetSlot, equippedItem);

            return;
        }

        // 퀵슬롯 → 퀵슬롯
        QuickSlot fromQuick = eventData.pointerDrag.GetComponent<QuickSlot>();

        if (fromQuick != null)
        {
            int fromIndex = GetIndex(fromQuick);

            if (!IsValidIndex(fromIndex) || fromIndex == targetIndex || model.GetItemId(fromIndex) == -1)
                return;

            model.Swap(fromIndex, targetIndex);

            RefreshSlotAt(fromIndex);
            RefreshSlotAt(targetIndex);
            return;
        }

        // 인벤토리 → 퀵슬롯
        ItemInvenSlot fromInventory = eventData.pointerDrag.GetComponent<ItemInvenSlot>();

        if (fromInventory != null && fromInventory.ItemInfo != null)
            SetSlotItem(targetSlot, fromInventory.ItemInfo);
    }
}

// Model: UI 컴포넌트를 참조하지 않고 등록 정보만 보관
public class QuickSlotModel
{
    private readonly int[] itemIds;

    public int Count => itemIds.Length;

    public QuickSlotModel(int count)
    {
        itemIds = new int[count];
        Clear();
    }

    public int GetItemId(int index)
    {
        return itemIds[index];
    }

    public void SetItemId(int index, int itemId)
    {
        itemIds[index] = itemId;
    }

    public void Swap(int first, int second)
    {
        (itemIds[first], itemIds[second]) = (itemIds[second], itemIds[first]);
    }

    public void Clear()
    {
        for (int i = 0; i < itemIds.Length; i++)
            itemIds[i] = -1;
    }
}