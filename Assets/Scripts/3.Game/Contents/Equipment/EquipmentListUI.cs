using System.Collections.Generic;
using UnityEngine;

public class EquipmentListUI : MonoBehaviour
{
    private ItemActionController actions;
    private EquipmentManager equipmentManager;

    [Header("참조")]
    [SerializeField] private Transform content;
    [SerializeField] private EquipmentListItemUI itemPrefab;
    [SerializeField] private ItemInventoryDrag dragSlot;

    [Header("빈 목록 안내")]
    [SerializeField] private GameObject emptyText;

    private ItemManager itemManager;

    // 생성한 UI 재사용
    private readonly List<EquipmentListItemUI> slots = new();

    private bool started;

    private void Start()
    {
        started = true;
        Connect();
    }

    private void OnEnable()
    {
        if (started)
        {
            Connect();
        }
    }

    private void Connect()
    {
        actions = GetComponentInParent<ItemActionController>(true);
        equipmentManager = actions?.Equipment;

        if (equipmentManager == null)
            return;

        itemManager = ItemManager.Instance;

        if (itemManager == null)
            return;

        if (!itemManager.Initialize())
            return;

        itemManager.OnItemCountChanged += HandleItemCountChanged;
        equipmentManager.OnEquipmentChanged += RefreshEquippedMarks;

        RefreshList();
    }

    private void OnDisable()
    {
        if (itemManager != null)
        {
            itemManager.OnItemCountChanged -= HandleItemCountChanged;
        }

        if (equipmentManager != null)
        {
            equipmentManager.OnEquipmentChanged -= RefreshEquippedMarks;
        }
    }

    // 아이템 수량 변경 시 목록 갱신
    private void HandleItemCountChanged(int itemId, int count)
    {
        ItemInfo item = itemManager.GetItemInfo(itemId);

        if (ItemRules.CanEquipItem(item))
        {
            RefreshList();
        }
    }

    // 보유 중인 장착 가능 아이템만 표시
    public void RefreshList()
    {
        if (itemManager == null)
            return;

        List<ItemInfo> availableItems = new();

        foreach (var pair in itemManager.haveItems)
        {
            int itemId = pair.Key;
            int count = pair.Value;

            // 보유 수량 확인
            if (count <= 0)
                continue;

            ItemInfo item = itemManager.GetItemInfo(itemId);

            if (item == null)
                continue;

            // 장착 가능 여부 확인
            if (!ItemRules.CanEquipItem(item))
                continue;

            availableItems.Add(item);
        }

        // 무기 → 채광 → 벌목 → 농사 → 낚시 순서 정렬
        availableItems.Sort((a, b) =>
        {
            int result = ItemRules.GetSlotOrder(a).CompareTo(ItemRules.GetSlotOrder(b));

            if (result != 0)
                return result;

            return a.itemId.CompareTo(b.itemId);
        });

        int index = 0;

        foreach (ItemInfo item in availableItems)
        {
            // UI가 부족한 경우에만 생성
            if (index >= slots.Count)
            {
                EquipmentListItemUI newSlot = Instantiate(itemPrefab, content);

                slots.Add(newSlot);
            }

            EquipmentListItemUI slot = slots[index];

            slot.gameObject.SetActive(true);
            slot.Setup(item, itemManager.GetItemCount(item.itemId), actions, dragSlot);

            index++;
        }

        // 남은 UI 비활성화
        for (int i = index; i < slots.Count; i++)
        {
            slots[i].gameObject.SetActive(false);
        }

        if (emptyText != null)
        {
            emptyText.SetActive(index == 0);
        }
    }

    // 장착 여부 표시만 갱신
    private void RefreshEquippedMarks()
    {
        foreach (EquipmentListItemUI slot in slots)
        {
            if (slot.gameObject.activeSelf)
            {
                slot.RefreshEquippedMark();
            }
        }
    }
}
