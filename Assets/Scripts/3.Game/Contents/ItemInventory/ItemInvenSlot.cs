
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemInvenSlot : MonoBehaviour,
    IBeginDragHandler,IDragHandler,IEndDragHandler,IDropHandler,IPointerClickHandler
{
    [SerializeField] Image itemImage;
    [SerializeField] TextMeshProUGUI itemCount;

    GameObject dragSlot;
    ItemInfo itemInfo;
    // 외부에서 itemInfo 값을 읽을 수 있게 하는 프로퍼티
    // 퀵슬롯에서 드래그&드랍시 발생하는 오류 체크
    public ItemInfo ItemInfo => itemInfo;

    [HideInInspector] public ItemInventory inventory;

    public void SetSlot(ItemInfo itemInfo)
    {
        this.itemInfo = itemInfo;

        itemImage.gameObject.SetActive(itemInfo != null);
        itemCount.gameObject.SetActive(itemInfo != null);

        if (itemInfo != null)
        {
            itemImage.sprite = ItemData.LoadIcon(itemInfo.itemId);
            itemCount.text = $"x {ItemManager.Instance.haveItems[itemInfo.itemId]}";
        }
    }

    public void SetDescription()
    {
        if (itemInfo != null)
        {
            inventory.SetItemDescription(itemInfo);
        }
    }

    // 인벤토리에서 우클릭으로 장착 또는 소비
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right && itemInfo != null)
            GetComponentInParent<ItemActionController>(true)?.TryUse(itemInfo.itemId);
    }

    public void OnDrop(PointerEventData eventData)
    {
        ItemInvenSlot from = eventData.pointerDrag?.GetComponent<ItemInvenSlot>();

        if (from != null)
            GetComponentInParent<ItemActionController>(true)?.TryMoveInventory(from, this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (itemInfo == null)return;

        if (dragSlot == null)dragSlot = inventory.DragSlot;

        dragSlot.GetComponent<ItemInventoryDrag>().itemInfo = itemInfo;
        dragSlot.GetComponentInChildren<Image>().sprite = itemImage.sprite;
        dragSlot.gameObject.SetActive(true);
    }

    // 인벤토리 슬롯에서 아이템을 드래그할 때 ItemInventory의 MoveDragSlot()을 호출
    public void OnDrag(PointerEventData eventData)
    {
        if (itemInfo == null) return;

        inventory.MoveDragSlot(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // 슬롯 데이터가 변경되더라도 드래그 UI는 반드시 종료
        if (dragSlot != null)
        {
            dragSlot.SetActive(false);
        }
    }

}
