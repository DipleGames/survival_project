using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("장비 탭 - 무기, 채광, 벌목, 농사, 낚시, 전체")]
    [SerializeField] private Button[] tabButtons = new Button[6];
    [SerializeField] private ScrollRect scrollView;

    // 저장용 enum 번호와 화면에 표시하는 순서가 다르다.
    private static readonly EquipmentSlotType[] tabTypes =
    {
        EquipmentSlotType.Weapon,
        EquipmentSlotType.Mining,
        EquipmentSlotType.Logging,
        EquipmentSlotType.Farming,
        EquipmentSlotType.Fishing,
        EquipmentSlotType.None // 전체
    };

    private int selectedTab;
    private ItemManager itemManager;

    // 생성한 UI 재사용
    private readonly List<EquipmentListItemUI> slots = new();

    private bool started;

    private void Awake()
    {
        if (tabButtons == null || tabButtons.Length != tabTypes.Length ||
            System.Array.Exists(tabButtons, button => button == null))
        {
            Debug.LogWarning("장비 탭 버튼 6개를 확인하세요.", this);
            selectedTab = tabTypes.Length - 1;
            return;
        }

        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => SelectTab(index));
        }

        RefreshTabButtons();
    }

    private void SelectTab(int index)
    {
        selectedTab = index;
        RefreshTabButtons();
        RefreshList();

        if (scrollView != null)
        {
            scrollView.StopMovement();
            Canvas.ForceUpdateCanvases();
            scrollView.verticalNormalizedPosition = 1f;
        }
    }

    private void RefreshTabButtons()
    {
        for (int i = 0; i < tabButtons.Length; i++)
            tabButtons[i].interactable = i != selectedTab;
    }

    private bool MatchesTab(ItemInfo item)
    {
        EquipmentSlotType slot = ItemRules.GetSlotType(item);
        EquipmentSlotType filter = tabTypes[selectedTab];

        return slot != EquipmentSlotType.None &&
            (filter == EquipmentSlotType.None || slot == filter);
    }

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

        if (MatchesTab(item))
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

            // 현재 탭에 해당하는 장비만 표시
            if (!MatchesTab(item))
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
