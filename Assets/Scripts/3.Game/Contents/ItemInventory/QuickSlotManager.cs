using System;
using System.Collections.Generic;
using UnityEngine;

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

    internal bool Contains(QuickSlot slot)
    {
        return itemManager != null && IsValidIndex(GetIndex(slot));
    }

    internal bool CanSetItem(ItemInfo item)
    {
        return itemManager != null && ItemRules.CanRegisterQuickSlot(item) &&
            itemManager.GetItemInfo(item.itemId) == item && itemManager.GetItemCount(item.itemId) > 0;
    }

    internal bool TrySetSlotItem(QuickSlot slot, ItemInfo item)
    {
        if (!Contains(slot) || (item != null && !CanSetItem(item)))
            return false;

        WriteValidated(slot, item);
        return true;
    }

    internal void WriteValidated(QuickSlot slot, ItemInfo item)
    {
        int index = GetIndex(slot);
        model.SetItemId(index, item == null ? -1 : item.itemId);
        RefreshSlotAt(index);
    }

    internal bool TrySwap(QuickSlot from, QuickSlot to)
    {
        if (!Contains(from) || !Contains(to) || from == to || !CanSetItem(GetItem(from)))
            return false;

        int first = GetIndex(from);
        int second = GetIndex(to);
        model.Swap(first, second);
        RefreshSlotAt(first);
        RefreshSlotAt(second);
        return true;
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

                if (!CanSetItem(item))
                    continue;

                model.SetItemId(savedSlot.slotIndex, savedSlot.itemId);
            }
        }

        RefreshAllSlots();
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
