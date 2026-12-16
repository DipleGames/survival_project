using UnityEngine;

public class QuickSlotController : MonoBehaviour
{
    [SerializeField] private QuickSlotManager quickSlotManager;
    [SerializeField] private ItemUseController itemUseController;
    [SerializeField] private EquipmentManager equipmentManager;

    // 퀵슬롯 단축키 설정, 1~6번 키에 해당하는 퀵슬롯 사용
    private static readonly KeyCode[] slotKeys =
    {
        KeyCode.Alpha1,
        KeyCode.Alpha2,
        KeyCode.Alpha3,
        KeyCode.Alpha4,
        KeyCode.Alpha5,
        KeyCode.Alpha6
    };

    private void Update()
    {
        if (quickSlotManager == null)
            return;

        for (int i = 0; i < slotKeys.Length; i++)
        {
            KeyCode keypadKey =
                (KeyCode)((int)KeyCode.Keypad1 + i);

            if (Input.GetKeyDown(slotKeys[i]) ||
                Input.GetKeyDown(keypadKey))
            {
                TryUseSlot(quickSlotManager.GetSlot(i));
                return;
            }
        }
    }

    public void TryUseSlot(QuickSlot slot)
    {
        if(Time.timeScale == 0f)
            return;
        if (slot == null || slot.ItemInfo == null)
            return;

        ItemInfo item = slot.ItemInfo;
        ItemType type = (ItemType)item.itemType;

        // 장착 가능한 아이템 확인
        if (equipmentManager.CanEquipItem(item))
        {
            // 아이템에 해당하는 슬롯 종류 확인
            EquipmentSlotType slotType =
                equipmentManager.GetSlotType(item);

            // 해당 슬롯에 기존 장착 중인 아이템
            ItemInfo previousItem =
                equipmentManager.GetEquippedItem(slotType);

            // 장착 성공 시 교환
            if (equipmentManager.EquipItem(item, slotType))
            {
                slot.SetItem(previousItem);
            }

            return;
        }

        // 소비 아이템은 별도 처리
        if (type == ItemType.Consumable)
        {
            itemUseController.TryUseConsumable(item);
        }
    }
}