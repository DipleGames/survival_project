using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

using Room = DungeonRoomNode;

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
    [SerializeField] private float lineWidth = 6f; // 선 두께

    [Header("Dungeon Map Effect")]
    [SerializeField] private CanvasGroup mapCanvasGroup;
    [SerializeField] private float uiMoveDistance = 150f;
    [SerializeField] private float uiDuration = 0.6f;

    private RectTransform mapRect;
    private Sequence mapUISequence;
    private Vector2 endPoint;

    // UI - 방 번호랑 실제 버튼 매핑
    public Dictionary<int, DungeonRoomButton> RoomButtons { get; } = new();

    // UI - 방 연결선 매핑
    public Dictionary<(int, int), Image> RoomLines { get; } = new();

    public void UpdateInteractableRooms(int roomID)
    {
        int currentId = roomID;
        int currentFloor = currentId / 100;
        var currentRoom = DungeonManager.Instance.getDungeonRoom(currentId);

        //매니저의 데이터셋에서 버튼 딕셔너리 가져오기
        var roomButtons = RoomButtons;

        //버튼 비활성화 : 이전 층은 뭐...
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

    public void DisplayMapView(bool visible)
    {
        //기존 연출 종료
        mapUISequence?.Kill(); mapUISequence = null;

        if (visible)
        {
            //플레이어 조작 비활성화
            DungeonManager.Instance.progress.ActiveAllEntity(false);

            //이동 가능한 방 갱신
            UpdateInteractableRooms(DungeonManager.Instance.CurrentRoomId);

            //시작 위치 및 투명도 초기화
            mapRect.anchoredPosition = endPoint + Vector2.up * uiMoveDistance;
            mapCanvasGroup.alpha = 0f;

            //연출 중 입력 방지
            mapCanvasGroup.interactable = false;
            mapCanvasGroup.blocksRaycasts = false;

            gameObject.SetActive(true);

            //미니맵 등장 연출
            mapUISequence = DOTween.Sequence();
            //위에서 아래로 이동
            mapUISequence.Join(mapRect.DOAnchorPosY(endPoint.y, uiDuration).SetEase(Ease.OutCubic));
            //투명도 복구
            mapUISequence.Join(mapCanvasGroup.DOFade(1f, uiDuration).SetEase(Ease.OutQuad));

            //연출 완료 후 입력 허용
            mapUISequence.OnComplete(() => { mapCanvasGroup.interactable = true; mapCanvasGroup.blocksRaycasts = true; });
            mapUISequence.SetLink(gameObject);
        }
        else
        {
            //미니맵 초기화
            mapRect.anchoredPosition = endPoint;
            mapCanvasGroup.alpha = 0f;
            mapCanvasGroup.interactable = false;
            mapCanvasGroup.blocksRaycasts = false;

            gameObject.SetActive(false);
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

        // UI 숨기기
        DisplayMapView(false);
    }

    public void SetVisitedLine(int fromId, int toId)
    {
        var roomLines = RoomLines;

        if (roomLines.TryGetValue((fromId, toId), out Image line))
        {
            line.color = Color.green;
        }
    }

    private void Awake()
    {
        mapRect = mapCanvasGroup.GetComponent<RectTransform>();

        //기존 미니맵 위치 저장
        endPoint = mapRect.anchoredPosition;

        //미니맵 생성 중 화면 노출 방지
        mapCanvasGroup.alpha = 0f;
        mapCanvasGroup.interactable = false;
        mapCanvasGroup.blocksRaycasts = false;
    }

    private void OnDestroy() 
    {
        //미니맵 연출 정리
        mapUISequence?.Kill();
        mapUISequence = null;

        RoomButtons.Clear();
        RoomLines.Clear();
    }
}