using UnityEngine;

public class QuickSlotController : MonoBehaviour
{
    private ItemActionController actions;

    private void Awake()
    {
        actions = GetComponentInParent<ItemActionController>(true);
    }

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
        if (actions == null || actions.QuickSlots == null)
            return;

        for (int i = 0; i < slotKeys.Length; i++)
        {
            KeyCode keypadKey =
                (KeyCode)((int)KeyCode.Keypad1 + i);

            if (Input.GetKeyDown(slotKeys[i]) ||
                Input.GetKeyDown(keypadKey))
            {
                TryUseSlot(actions.QuickSlots.GetSlot(i));
                return;
            }
        }
    }

    public void TryUseSlot(QuickSlot slot)
    {
        actions?.TryUseQuickSlot(slot);
    }
}
