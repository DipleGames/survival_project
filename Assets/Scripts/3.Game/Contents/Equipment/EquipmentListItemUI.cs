using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentListItemUI : MonoBehaviour,
    IPointerClickHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("아이템 UI")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text countText;

    [Header("장착 표시")]
    [SerializeField] private GameObject equippedMark;

    private ItemInfo itemInfo;

    private EquipmentManager equipmentManager;

    private ItemInventoryDrag dragSlot;

    public ItemInfo ItemInfo => itemInfo;

    // 아이템 정보 설정
    public void Setup(
        ItemInfo item,
        int count,
        EquipmentManager manager,
        ItemInventoryDrag drag)
    {
        itemInfo = item;
        equipmentManager = manager;
        dragSlot = drag;

        itemIcon.sprite =
            Resources.Load<Sprite>($"Item/{item.itemId}");

        itemIcon.enabled = itemIcon.sprite != null;

        if (itemNameText != null)
        {
            itemNameText.text = item.itemName;
        }

        if (countText != null)
        {
            countText.text = count > 1
                ? $"x{count}"
                : "";
        }

        RefreshEquippedMark();
    }

    // 장착 여부 표시
    public void RefreshEquippedMark()
    {
        if (itemInfo == null || equippedMark == null)
            return;

        EquipmentSlotType slotType =
            equipmentManager.GetSlotType(itemInfo);

        int equippedId =
            equipmentManager.GetEquippedItemId(slotType);

        equippedMark.SetActive(
            equippedId == itemInfo.itemId
        );
    }

    // 우클릭 자동 장착
    public void OnPointerClick(PointerEventData eventData)
    {
        if (itemInfo == null)
            return;

        if (eventData.button ==
            PointerEventData.InputButton.Right)
        {
            equipmentManager.EquipItem(itemInfo);
        }
    }

    // 드래그 시작
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (itemInfo == null)
            return;

        dragSlot.itemInfo = itemInfo;

        dragSlot.GetComponentInChildren<Image>(true).sprite =
            itemIcon.sprite;

        dragSlot.gameObject.SetActive(true);

        OnDrag(eventData);
    }

    // 드래그 아이콘 이동
    public void OnDrag(PointerEventData eventData)
    {
        if (itemInfo == null)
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
}