using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

using Room = DungeonRoomNode;

public class DungeonManager : MonoBehaviour
{
    public static DungeonManager Instance { get; private set; }

    [Header("Dungeon Settings")]
    [SerializeField] private List<DungeonSettings> dungeonSettingsList = new();
    [SerializeField] private DungeonSettings defaultSettings;

    private DungeonSettings settings;

    [Header("Dungeon GameObject")]
    [SerializeField] private GameObject Portal;
    [SerializeField] private GameObject CameraBoundary;
    [SerializeField] private DungeonMonsterSpawn monsterSpawner;

    //현재는 안 씀
    [SerializeField] private DungeonPrefabsSettings prefabsSettings;

    //던전 데이터
    public DungeonDataset DungeonData { get; private set; }
    //현재 던전 타입
    public DungeonType GetDungeonType { get { return DungeonData.CurrentDungeonType; } }
    //현재 방 ID
    public int GetCurrentRoomId { get { return DungeonData.CurrentRoomId; } }
    //보스방 ID
    public int GetBossRoomId{ get { return DungeonData.BossRoomId; } }

    //던전 기능 관리
    private DungeonRoomMovement movement;
    private DungeonRoomProgress progress;
    private readonly DungeonEntityController entityController = new();

    //현재 플레이어
    internal GameObject Player
    {
        get
        {
            if (GameManager.Instance == null || GameManager.Instance.Player == null) return null;
            return GameManager.Instance.Player.gameObject;
        }
    }

    //생존 몬스터 존재 여부
    public bool HasAliveMonster { get { return entityController.HasAliveMonster; } }


    //던전 오브젝트 조회
    public DungeonMonsterSpawn GetMonsterSpawner() { return monsterSpawner; }
    public GameObject GetPortal() { return Portal; }
    public GameObject GetCameraBoundary() { return CameraBoundary; }

    //던전 설정 조회
    public RoomTypeSettings GetDungeonSetting(RoomType roomType)
    {
        if (settings == null) return null;
        return settings.GetRoomSettings(roomType);
    }

    public int getDepth() { return settings.Depth; }
    public int getWidth() { return settings.Width; }

    //던전 방 데이터 조회
    public Room getDungeonRoom(int id) { return DungeonData.DungeonMap[id]; }

    //전체 방 데이터 조회
    public IReadOnlyDictionary<int, Room> getDungeonRoom(){ return DungeonData.DungeonMap; }

    //특정 층의 방 ID 조회
    public IReadOnlyList<int> getFloor(int floor){ return DungeonData.FloorMap[floor]; }

    //전체 층의 방 ID 조회
    public IReadOnlyDictionary<int, ReadOnlyCollection<int>> getFloor(){ return DungeonData.FloorMap; }

    //현재 방 ID 변경
    internal void setCurrentRoomId(int roomId){ DungeonData.setCurrentRoomId(roomId); }

    //방 이동 가능 여부 조회
    public bool CanMoveTo(int roomId)
    {
        if (movement == null || progress == null || CoroutineSequence != null) return false;
        return movement.CanMoveTo(roomId);
    }

    //방 이동 요청
    public void MoveTo(int roomId)
    {
        if (!CanMoveTo(roomId)) return;

        //함수들을 순차적으로 실행
        CoroutineSequence = StartCoroutine(RunSequence(
            () => movement.MoveNextRoom(roomId),                    //방 이동 처리
            () => progress.ExecuteRoomEvents(                       //방 입장 이벤트 실행
                movement.RoomSetting.EnterRoomEvents),
            ActionStep(() => PauseAllEntity(false))                 //모든 엔티티 활성화
        ));
    }

    //방 클리어 요청
    public void RoomComplete() { progress.RoomComplete(); }

    //전체 엔티티 행동 제어
    public void PauseAllEntity(bool pause = true) { entityController.ActiveAllEntity(Player, !pause); }

    //플레이어 행동 제어
    public void PausePlayer(bool pause = true) { entityController.ActivePlayer(Player, !pause); }

    //현재 보스 조회
    public GameObject GetBoss(){ return entityController.GetBoss(); }

    //시퀀스 실행 코루틴
    private Coroutine CoroutineSequence;
    //등록된 코루틴들을 순차적으로 실행
    private IEnumerator RunSequence(params Func<IEnumerator>[] routines)
    {
        try
        {
            foreach (var routine in routines)
            {
                if (routine == null) continue;
                yield return routine();
            }
        }
        finally { CoroutineSequence = null; }
    }
    //일반 함수도 시퀀스에 등록하게 할 수 있도록 래핑
    private Func<IEnumerator> ActionStep(Action action)
    {
        IEnumerator Execute() {action?.Invoke(); yield break; }
        return Execute;
    }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }

        Instance = this;

        //던전 기능 초기화
        movement = new DungeonRoomMovement(this);
        progress = new DungeonRoomProgress(this);

        //몬스터 생성 이벤트 구독
        if (monsterSpawner != null) monsterSpawner.OnMonsterSpawned += entityController.RegisterMonster;

        //몬스터 전멸 이벤트 구독
        entityController.OnAllMonsterDied += RoomComplete;

        //던전 생성
        CreateMap();
    }

    //던전 생성
    private void CreateMap()
    {
        //마을에서 선택한 던전 타입
        DungeonType dungeonType = DungeonDataset.SelectedDungeonType;

        //현재 던전 타입에 맞는 설정 검색
        settings = null;

        foreach (var data in dungeonSettingsList)
        {
            if (data == null || data.DungeonType != dungeonType) continue;
            settings = data; break;
        }

        //기본 설정 적용
        if (settings == null)
        {
            Debug.LogWarning($"{dungeonType} 던전 설정이 없어 기본 설정을 사용합니다.");

            dungeonType = DungeonType.None;
            settings = defaultSettings;
        }

        //기본 설정 존재 여부 확인
        if (settings == null) { Debug.LogError("기본 던전 설정이 없습니다."); return; }

        //선택된 던전 타입 초기화
        DungeonDataset.SelectedDungeonType = DungeonType.None;

        //던전 생성기 실행
        DungeonGenerator generator = new DungeonGenerator(settings);

        //던전 데이터 초기화
        DungeonData = new DungeonDataset(dungeonType, generator);
    }

    private IEnumerator Start()
    {
        if (DungeonData == null) yield break;

        RoomType start = RoomType.Start;

        //시작방 설정 및 필수 컴포넌트 확인
        if (!movement.ValidateRoom(start, out var setting)) yield break;

        DungeonUIManager ui = DungeonUIManager.Instance;

        //화면 가리기
        ui.DisplayScreenWipe(true);

        //모든 엔티티 비활성화
        PauseAllEntity(true);

        //시작방 환경 배치
        movement.SetCurrentRoomLayer(start);

        //등록된 방 세팅 이벤트 순차 실행
        yield return progress.ExecuteRoomEvents(setting.SetupRoomEvents);

        //화면 열기
        yield return ui.DisplayScreenWipeCoroutine(false);

        //시작방 입장 처리
        yield return progress.ExecuteRoomEvents(setting.EnterRoomEvents);

        //모든 엔티티 활성화
        PauseAllEntity(false);
    }

    private void OnDisable()
    {
        if (Instance != this) return;
        if (CoroutineSequence == null) return;

        StopCoroutine(CoroutineSequence);
        CoroutineSequence = null;
    }
    private void OnDestroy(){ if (Instance == this) Clear(); }
    private void Clear()
    {
        //몬스터 생성 이벤트 구독 해제
        if (monsterSpawner != null) monsterSpawner.OnMonsterSpawned -= entityController.RegisterMonster;

        //몬스터 전멸 이벤트 구독 해제
        entityController.OnAllMonsterDied -= RoomComplete;

        //엔티티 데이터 초기화
        entityController.Clear();

        //던전 데이터 참조 해제
        DungeonData = null;

        Instance = null;
    }
}