using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

using Room = DungeonRoomNode;

public class DungeonManager : MonoBehaviour
{
    public static DungeonManager Instance { get; private set; }

    [Header("Dungeon Settings")]
    [SerializeField] private List<DungeonSettings> dungeonSettingsList = new();
    [SerializeField] private DungeonSettings defaultSettings;       // 기본 던전 설정
    private DungeonSettings settings;                               // 현재 던전에 적용된 설정
    public DungeonType CurrentDungeonType { get; private set; }     // 현재 던전 타입

    [Header("Dungeon GameObject")]
    [SerializeField] private DungeonMapView mapView;                    //[UI]미니맵
    [SerializeField] private GameObject monsterSpawner;                 //몬스터 스포너
    [SerializeField] private GameObject Portal;                         //던전 포탈
    [SerializeField] private GameObject CameraBoundary;                 //카메라 경계
    
    public DungeonMapView GetMapView() { return mapView; }
    public GameObject GetMonsterSpawner() { return monsterSpawner; }
    public GameObject GetPortal() { return Portal; }
    public GameObject GetCameraBoundary() { return CameraBoundary; }

    //현재는 안 씀
    [SerializeField] private DungeonPrefabsSettings prefabsSettings;

    //던전에 필요한 중요 데이터 모음
    public DungeonDataset DungeonData { get; private set; }
    public DungeonRoomLayout CurrentRoomLayout { get; private set; }    //현재 방의 공간 정보
    public int CurrentRoomId { get; private set; }                      //현재 플레이어가 있는 방 좌표
    public int BossRoomId { get; private set; }                         //보스방 좌표

    //getter
    public RoomTypeSettings GetDungeonSetting(RoomType roomType) 
    { return settings.GetRoomSettings(roomType); }      //던전 방 타입별 설정 데이터
    public int getDepth() { return settings.Depth; }    //던전 층 수
    public int getWidth() { return settings.Width; }    //던전 가로 길이


    public Room getDungeonRoom(int id) { return DungeonData.DungeonMap[id]; }               //특정 좌표의 방 데이터
    public SortedDictionary<int, Room> getDungeonRoom() { return DungeonData.DungeonMap; }  //던전 전체 방 데이터

    public List<int> getFloor(int floor) { return DungeonData.FloorMap[floor]; }            //특정 층의 방 데이터
    public Dictionary<int, List<int>> getFloor() { return DungeonData.FloorMap; }           //던전 층별 방 데이터

    //setter
    public void setCurrentRoomId(int roomId) { CurrentRoomId = roomId; }        //현재 방 좌표 설정

    //현재 클리어된 방인지 확인
    public bool IsPlayingRoom() { return getDungeonRoom(CurrentRoomId).IsComplete == false; }

    //던전 함수들
    public DungeonRoomProgress progress { get; private set; } = new DungeonRoomProgress();
    public void RoomComplete(){ progress.RoomComplete(); }                                  //현재 방 클리어 처리
    private Coroutine moveRoomCoroutine;                                                    //방 이동 코루틴
    public void MoveTo(int roomId)                                                          //방 이동
    {
        if (moveRoomCoroutine != null) return;
        moveRoomCoroutine = StartCoroutine(MoveRoom(roomId));
    }
    private IEnumerator MoveRoom(int roomId)
    {
        yield return progress.MoveRoomCoroutine(roomId);
        //정상 종료 및 yield break 이후 참조 해제
        moveRoomCoroutine = null;
    }
    public void IsRemainMonster()                                                           //몬스터가 남아있는지 체크
    {
        if (progress.completeRoomCheckCoroutine != null) return;
        progress.completeRoomCheckCoroutine = StartCoroutine(progress.CheckCombatRoomClear());
    }
    public void PauseAllEntity(bool pause = true) { progress.ActiveAllEntity(!pause); }     //모든 엔티티 움직임 막기



    //아래는 매니저 초기화 함수들
    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this; CreateMap();
    }

    private void CreateMap()
    {
        //현재 던전 타입에 맞는 설정 검색
        CurrentDungeonType = DungeonDataset.SelectedDungeonType;
        settings = dungeonSettingsList.Find(data => data != null && data.DungeonType == CurrentDungeonType);

        //만약 설정이 없으면 기본 설정(Sample)을 사용
        if (settings == null) 
        {
            Debug.LogWarning($"{CurrentDungeonType} 던전 설정이 없어 기본 설정을 사용합니다.");
            CurrentDungeonType = DungeonType.None;settings = defaultSettings; 
        }

        //전달이 완료된 임시 데이터 초기화
        DungeonDataset.SelectedDungeonType = DungeonType.None;

        //던전 데이터 초기화
        DungeonData = new DungeonDataset();

        //던전 생성기 실행 
        DungeonGenerator generator = new DungeonGenerator(settings);

        DungeonData.DungeonMap = generator.DungeonMap;
        CurrentRoomId = generator.StartId;
        BossRoomId = generator.BossId;
        DungeonData.FloorMap = generator.FloorMap;
    }

    private IEnumerator Start()
    {
        //로딩이 끝날때까지 화면을 가림
        DungeonEffectManager.Instance.HideScreen(true);

        //플레이어 조작 비활성화
        progress.ActiveAllEntity(false);

        RoomType start = RoomType.Start;
        RoomTypeSettings setting = GetDungeonSetting(start);

        if (setting == null || !DungeonData.RoomLayouts.TryGetValue(start, out var layout) || layout == null)
        {Debug.LogError("시작방 설정 또는 레이아웃이 없습니다.");yield break; }

        //포탈 초기화
        Portal.GetComponent<DungeonPortal>().UpdatePortalInDungeonData(start);

        //방 레이어 초기화
        progress.SetCurrentRoomLayer(start);

        //로딩이 종료되면 화면을 다시 보여줌
        yield return DungeonEffectManager.Instance.ScreenWipe(false);

        //시작방 이벤트 순서대로 실행
        foreach (var roomEvent in setting.EnterRoomEvents)
        {
            if (roomEvent == null) continue;
            yield return roomEvent.Execute();
        }

        // 초기화 완료 후 플레이어 조작 허용
        progress.ActiveAllEntity(true);
        yield break;
    }

    private void OnDestroy() { if (Instance == this) Clear(); }
    private void Clear()
    {
        DungeonData?.Clear();
        Instance = null;
    }
}
