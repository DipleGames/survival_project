using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class DungeonMapView : MonoBehaviour
{
    [Header("Dungeon Map Room Buttons")]
    [SerializeField] private Transform FloorContainer;
    [SerializeField] private GameObject Floor;
    [SerializeField] private GameObject Btn_Room;
    [SerializeField] private GameObject Btn_EmptyRoom;

    [Header("Dungeon Map Line")]
    [SerializeField] private Transform LinesContainer;
    [SerializeField] private GameObject LinePrefab;
    [SerializeField] private float lineWidth = 48f; // 선 두께

    [Header("Dungeon Map UI")]
    [SerializeField] private CanvasGroup mapCanvasGroup;

    //미니맵 생성 완료 여부
    public bool IsReady { get; private set; }

    //UI - 방 번호랑 실제 버튼 매핑
    public Dictionary<int, DungeonRoomButton> RoomButtons { get; } = new();
    //UI - 방 연결선 매핑
    public Dictionary<(int, int), Image> RoomLines { get; } = new();

    public void UpdateInteractableRooms(int roomID)
    {
        int currentId = roomID;
        int currentFloor = currentId / 100;
        var currentRoom = DungeonManager.Instance.getDungeonRoom(currentId);

        //매니저의 데이터셋에서 버튼 딕셔너리 가져오기
        var roomButtons = RoomButtons;

        //버튼 비활성화 : 이전 층은 건들 필요가 없으므로
        for (int i = currentFloor; i <= DungeonManager.Instance.getDepth(); ++i)
        {
            foreach(var rooms in DungeonManager.Instance.getFloor(i))
            {
                roomButtons[rooms].GetComponent<Button>().interactable = false;
            }
        }

        roomButtons[currentId].GetComponent<UnityEngine.UI.Button>().interactable = true;

        //현재 방에서 갈 수 있는 방의 버튼들(Neighbors)만 활성화
        foreach (int nextId in currentRoom.Neighbors)
        {
            if (roomButtons.TryGetValue(nextId, out DungeonRoomButton targetBtn))
            {
                targetBtn.GetComponent<UnityEngine.UI.Button>().interactable = true;
            }
        }
    }

    void Start() { StartCoroutine(DrawMapView()); }

    private IEnumerator DrawMapView()
    {
        if (DungeonManager.Instance == null || DungeonManager.Instance.getDungeonRoom() == null)
        {
            Debug.LogError("DungeonMap이 아직 준비 안 됨!");
            yield break;
        }

        var builder = new DungeonMapViewBuilder(
            this, 
            FloorContainer,
            Floor,
            Btn_Room,
            Btn_EmptyRoom,
            LinesContainer,
            LinePrefab,
            lineWidth
            );

        // 방 UI 생성
        builder.BuildRooms();

        // 레이아웃 갱신 대기
        yield return null;
        Canvas.ForceUpdateCanvases();

        // 연결선 생성
        builder.DrawAllLines();

        // 버튼 상태 갱신
        UpdateInteractableRooms(0);

        //미니맵 초기화 완료
        gameObject.SetActive(false);
        IsReady = true;
    }

    public void SetVisitedLine(int fromId, int toId)
    {
        var roomLines = RoomLines;

        if (roomLines.TryGetValue((fromId, toId), out Image line))
        {
            line.color = Color.white;
        }
    }

    private void Awake()
    {
        //미니맵 생성 중 화면 노출 방지
        mapCanvasGroup.alpha = 0f;
        mapCanvasGroup.interactable = false;
        mapCanvasGroup.blocksRaycasts = false;
    }

    private void OnDestroy() 
    {
        RoomButtons.Clear();
        RoomLines.Clear();
    }
}