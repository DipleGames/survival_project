using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DungeonRoomButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txt_RoomId;
    private int roomId;
    private Button button;

    public void SetId(int _id)
    {
        roomId = _id;

        if (button == null) button = GetComponent<Button>();

        //TMP 텍스트 초기화
        if (txt_RoomId != null) txt_RoomId.text = "";

        //방 타입에 따른 버튼 스프라이트 변경
        RoomType roomType = DungeonManager.Instance.getDungeonRoom(roomId).RoomType;
        button.image.sprite = DungeonUIManager.Instance.GetButtonSprite(roomType);

        //버튼 클릭 이벤트 등록
        button.onClick.RemoveListener(OnClickButton);
        button.onClick.AddListener(OnClickButton);
    }

    private void OnClickButton()
    {
        var manager = DungeonManager.Instance;
        if (manager == null) return;

        manager.MoveTo(roomId);
    }
}