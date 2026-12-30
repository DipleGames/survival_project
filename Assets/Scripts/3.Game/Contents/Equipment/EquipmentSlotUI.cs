using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentSlotUI : MonoBehaviour,
    IDropHandler,IPointerClickHandler,IBeginDragHandler,IDragHandler,IEndDragHandler
{
    [Header("슬롯 설정")]
    [SerializeField] private EquipmentSlotType slotType;

    private ItemActionController actions;
    private EquipmentManager equipmentManager;

    [Header("참조")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private ItemInventoryDrag dragSlot;
    [Header("슬롯 배경")]
    [SerializeField] private Sprite equippedBackground;
    private Image slotBackground;

    [Header("무기 내구도")]
    [SerializeField] private GameObject durabilityBar;
    [SerializeField] private Image durabilityFill;

    public EquipmentSlotType SlotType => slotType;

    private void Awake()
    {
        slotBackground = GetComponent<Image>();
    }
    private void OnEnable()
    {
        actions = GetComponentInParent<ItemActionController>(true);
        equipmentManager = actions?.Equipment;

        if (equipmentManager == null)
            return;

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
        actions?.TryDropOnEquipment(eventData.pointerDrag, slotType);
    }

    // 드래그 시작
    public void OnBeginDrag(PointerEventData eventData)
    {
        ItemInfo item = equipmentManager.GetEquippedItem(slotType);

        if (item == null)
            return;

        dragSlot.itemInfo = item;
        // 비활성화된 자식 오브젝트의 Image 컴포넌트도 가져오기 위해 true 전달
        dragSlot.GetComponentInChildren<Image>(true).sprite = ItemData.LoadIcon(item.itemId);
        dragSlot.gameObject.SetActive(true);

        OnDrag(eventData);
    }

    // 드래그 아이콘 이동
    public void OnDrag(PointerEventData eventData)
    {
        if (!equipmentManager.IsEquipped(slotType))
            return;

        RectTransform dragRect = dragSlot.GetComponent<RectTransform>();

        RectTransform parentRect = dragRect.parent as RectTransform;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            parentRect,eventData.position,eventData.pressEventCamera,out Vector3 worldPos))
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
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            actions?.TryUnequip(slotType);
        }
    }

    // 슬롯 UI 갱신
    public void RefreshUI()
    {
        ItemInfo item = equipmentManager.GetEquippedItem(slotType);

        // 장착 여부에 따른 슬롯 배경 변경
        slotBackground.overrideSprite = item != null ? equippedBackground : null;

        // 아이템 이미지
        itemIcon.sprite = item == null ? null : ItemData.LoadIcon(item.itemId);

        itemIcon.enabled = itemIcon.sprite != null;

        // 무기 슬롯에만 내구도 표시
        bool showDurability =
            slotType == EquipmentSlotType.Weapon && equipmentManager.EquippedWeaponData != null;

        if (durabilityBar != null)
        {
            durabilityBar.SetActive(showDurability);
        }

        if (showDurability && durabilityFill != null)
        {
            durabilityFill.fillAmount = equipmentManager.GetDurabilityNormalized();
        }
    }
}
