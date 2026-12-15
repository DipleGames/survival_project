using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuickSlot : MonoBehaviour,
    IDropHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IPointerClickHandler
{
    [SerializeField] private Image itemImage;
    [SerializeField] private ItemInventoryDrag dragSlot;
    [SerializeField] private QuickSlotManager quickSlotManager;
    [SerializeField] private Image slotBackground;
    [SerializeField] private QuickSlotController quickSlotController;
    [SerializeField] private TMP_Text quantityText;

    // 실제 등록 정보는 관리자에게 조회
    public ItemInfo ItemInfo =>
        quickSlotManager != null
            ? quickSlotManager.GetItem(this)
            : null;

    // 등록 변경은 관리자에게 요청
    public void SetItem(ItemInfo item)
    {
        if (quickSlotManager != null)
            quickSlotManager.SetSlotItem(this, item);
    }

    // 화면 표시만 담당
    public void Render(ItemInfo item, int count)
    {
        itemImage.sprite = item == null
            ? null
            : Resources.Load<Sprite>($"Item/{item.itemId}");

        itemImage.enabled = item != null;

        slotBackground.color = item == null
            ? Color.white
            : new Color(0.85f, 0.7f, 0.5f, 1f);

        if (quantityText != null)
        {
            bool showQuantity = item != null && count >= 2;

            quantityText.gameObject.SetActive(showQuantity);

            if (showQuantity)
                quantityText.text = count.ToString();
        }
    }

    // 기존 호출부에서 갱신을 요청할 때 사용
    public void RefreshQuantity()
    {
        if (quickSlotManager != null)
            quickSlotManager.RefreshSlot(this);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (quickSlotManager != null)
            quickSlotManager.HandleDrop(this, eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        ItemInfo item = ItemInfo;

        if (item == null || dragSlot == null)
            return;

        dragSlot.itemInfo = item;
        dragSlot.GetComponentInChildren<Image>().sprite =
            itemImage.sprite;

        dragSlot.gameObject.SetActive(true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ItemInfo == null || dragSlot == null)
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

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragSlot != null)
            dragSlot.DeleteDragData();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right &&
            quickSlotController != null)
        {
            quickSlotController.TryUseSlot(this);
        }
    }
}