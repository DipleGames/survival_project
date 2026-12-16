using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentSlotUI : MonoBehaviour,
    IDropHandler,
    IPointerClickHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("슬롯 설정")]
    [SerializeField] private EquipmentSlotType slotType;

    [Header("참조")]
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private Image itemIcon;
    [SerializeField] private ItemInventoryDrag dragSlot;

    [Header("무기 내구도")]
    [SerializeField] private GameObject durabilityBar;
    [SerializeField] private Image durabilityFill;

    public EquipmentManager EquipmentManager => equipmentManager;

    public EquipmentSlotType SlotType => slotType;

    private void OnEnable()
    {
        equipmentManager.OnEquipmentChanged += RefreshUI;

        RefreshUI();
    }

    private void OnDisable()
    {
        if (equipmentManager != null)
        {
            equipmentManager.OnEquipmentChanged -= RefreshUI;
        }
    }

    // 다른 슬롯에서 드래그한 아이템 받기
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
            return;

        GameObject dragged = eventData.pointerDrag;

        // 장비 리스트 → 장착 슬롯
        EquipmentListItemUI fromList =
            dragged.GetComponent<EquipmentListItemUI>();

        if (fromList != null)
        {
            equipmentManager.EquipItem(
                fromList.ItemInfo,
                slotType
            );

            return;
        }

        // 퀵슬롯 → 장착 슬롯
        QuickSlot fromQuick =
            dragged.GetComponent<QuickSlot>();

        if (fromQuick != null)
        {
            ItemInfo previousItem =
                equipmentManager.GetEquippedItem(slotType);

            if (equipmentManager.EquipItem(
                fromQuick.ItemInfo,
                slotType))
            {
                fromQuick.SetItem(previousItem);
            }

            return;
        }

        // 일반 인벤토리 → 장착 슬롯
        ItemInvenSlot fromInventory =
            dragged.GetComponent<ItemInvenSlot>();

        if (fromInventory != null)
        {
            equipmentManager.EquipItem(
                fromInventory.ItemInfo,
                slotType
            );
        }
    }

    // 드래그 시작
    public void OnBeginDrag(PointerEventData eventData)
    {
        ItemInfo item =
            equipmentManager.GetEquippedItem(slotType);

        if (item == null)
            return;

        dragSlot.itemInfo = item;

        dragSlot.GetComponentInChildren<Image>(true).sprite =
            Resources.Load<Sprite>($"Item/{item.itemId}");

        dragSlot.gameObject.SetActive(true);

        OnDrag(eventData);
    }

    // 드래그 아이콘 이동
    public void OnDrag(PointerEventData eventData)
    {
        if (!equipmentManager.IsEquipped(slotType))
            return;

        RectTransform dragRect =
            dragSlot.GetComponent<RectTransform>();

        RectTransform parentRect =
            dragRect.parent as RectTransform;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 worldPos))
        {
            dragRect.position = worldPos;
        }
    }

    // 드래그 종료
    public void OnEndDrag(PointerEventData eventData)
    {
        dragSlot.gameObject.SetActive(false);
        dragSlot.itemInfo = null;
    }

    // 우클릭 장착 해제
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button ==
            PointerEventData.InputButton.Right)
        {
            equipmentManager.UnequipItem(slotType);
        }
    }

    // 슬롯 UI 갱신
    public void RefreshUI()
    {
        ItemInfo item =
            equipmentManager.GetEquippedItem(slotType);

        // 아이템 이미지
        itemIcon.sprite = item == null
            ? null
            : Resources.Load<Sprite>($"Item/{item.itemId}");

        itemIcon.enabled = itemIcon.sprite != null;

        // 무기 슬롯에만 내구도 표시
        bool showDurability =
            slotType == EquipmentSlotType.Weapon &&
            equipmentManager.EquippedWeaponData != null;

        if (durabilityBar != null)
        {
            durabilityBar.SetActive(showDurability);
        }

        if (showDurability && durabilityFill != null)
        {
            durabilityFill.fillAmount =
                equipmentManager.GetDurabilityNormalized();
        }
    }
}