using System.Collections;
using UnityEngine;

//던전 방 이동 관리
public class DungeonRoomMovement
{
    private readonly DungeonManager Manager;
    public DungeonRoomMovement(DungeonManager manager){ Manager = manager; }

    //이동 완료된 방의 설정
    public RoomTypeSettings RoomSetting { get; private set; }

    //방 이동 가능 여부 확인
    public bool CanMoveTo(int roomId)
    {
        if (Manager == null || !Manager.isActiveAndEnabled) return false;
        if (Manager.DungeonData == null) return false;

        //방 이동 또는 화면 연출 중 이동 불가
        if (DungeonEffectManager.coverScreen) return false;

        //현재 방으로 이동 불가
        if (Manager.GetCurrentRoomId == roomId) return false;

        var dungeonMap = Manager.DungeonData.DungeonMap;

        //현재 방 및 이동 대상 방 존재 여부 확인
        if (!dungeonMap.TryGetValue(Manager.GetCurrentRoomId, out var currentRoom) || currentRoom == null) return false;
        if (!dungeonMap.TryGetValue(roomId, out var targetRoom) || targetRoom == null) return false;

        //현재 방 미클리어 또는 이동 대상 방 클리어 시 이동 불가
        if (!currentRoom.IsComplete || targetRoom.IsComplete) return false;

        //현재 방과 연결된 방인지 확인
        if (!currentRoom.HasNeighbor(roomId)) return false;

        //방 입장 유효성 검사
        return ValidateRoom(targetRoom.RoomType, out _);
    }

    //화면 전환 및 방 이동
    public IEnumerator MoveNextRoom(int roomId)
    {
        //이전 방 이동 결과 초기화
        RoomSetting = null;

        DungeonEffectManager effect = DungeonEffectManager.Instance;

        if (effect == null || !effect.isActiveAndEnabled) yield break;

        //화면 가리기
        yield return effect.ScreenWipe(true, 1.0f);

        //이동 대상 방 세팅
        RoomTypeSettings setting = SetTargetRoom(roomId);

        //카메라 위치 반영 대기
        yield return new WaitForEndOfFrame();

        //등록된 방 입장 이벤트 순차 실행
        if (setting.SetupRoomEvents != null)
        {
            foreach (var roomEvent in setting.SetupRoomEvents)
            {
                if (roomEvent == null) continue;
                yield return roomEvent.Execute();
            }
        }
        
        //화면 열기
        yield return effect.ScreenWipe(false, 1.0f);

        //방 이동 결과 전달
        RoomSetting = setting;
    }

    //방 입장에 필요한 설정 및 컴포넌트 확인
    public bool ValidateRoom(RoomType roomType, out RoomTypeSettings roomSetting)
    {
        roomSetting = null;

        //던전 데이터 확인
        if (Manager == null || Manager.DungeonData == null)
        {
            Debug.LogError("던전 데이터가 초기화되지 않았습니다.");
            return false;
        }

        //방 설정 확인
        roomSetting = Manager.GetDungeonSetting(roomType);

        if (roomSetting == null)
        {
            Debug.LogError($"{roomType} 방 설정이 없습니다.");
            return false;
        }

        //방 레이아웃 확인
        if (!Manager.DungeonData.RoomLayouts.TryGetValue(roomType, out var layout) || layout == null)
        {
            Debug.LogError($"{roomType} 방 레이아웃이 없습니다.");
            return false;
        }

        //던전 연출 매니저 확인
        if (DungeonEffectManager.Instance == null)
        {
            Debug.LogError("DungeonEffectManager가 없습니다.");
            return false;
        }

        //포탈 확인
        GameObject portal = Manager.GetPortal();

        if (portal == null || !portal.TryGetComponent<DungeonPortal>(out _))
        {
            Debug.LogError("DungeonPortal이 없습니다.");
            return false;
        }

        //몬스터 스포너 확인
        DungeonMonsterSpawn spawner = Manager.GetMonsterSpawner();

        if (spawner == null || !spawner.TryGetComponent<BoxCollider>(out _))
        {
            Debug.LogError("몬스터 스포너 또는 BoxCollider가 없습니다.");
            return false;
        }

        //카메라 바운더리 확인
        if (Manager.GetCameraBoundary() == null)
        {
            Debug.LogError("카메라 바운더리가 없습니다.");
            return false;
        }

        //플레이어 확인
        GameObject player = Manager.Player;

        if (player == null)
        {
            Debug.LogError("플레이어가 없습니다.");
            return false;
        }

        //플레이어 필수 컴포넌트 확인
        if (!player.TryGetComponent<PlayerMove>(out _) || !player.TryGetComponent<PlayerCombatController>(out _))
        {
            Debug.LogError("플레이어 필수 컴포넌트가 없습니다.");
            return false;
        }

        return true;
    }

    //이동 대상 방 세팅
    private RoomTypeSettings SetTargetRoom(int roomId)
    {
        RoomType roomType = Manager.getDungeonRoom(roomId).RoomType;
        int prevRoomId = Manager.GetCurrentRoomId;

        //플레이어 행동 정지
        Manager.PausePlayer(true);

        //방 환경 배치
        SetCurrentRoomLayer(roomType);

        //현재 방 및 방문 경로 갱신
        Manager.setCurrentRoomId(roomId);
        DungeonUIManager.Instance.GetMapView().SetVisitedLine(prevRoomId, roomId);

        //미니맵 비활성화
        DungeonUIManager.Instance.DisplayMapView(false);

        return Manager.GetDungeonSetting(roomType);
    }

    //현재 방 환경 배치
    public void SetCurrentRoomLayer(RoomType roomType)
    {
        DungeonRoomLayout room = Manager.DungeonData.RoomLayouts[roomType];

        //플레이어 위치 설정
        Manager.Player.transform.position = room.PlayerSpawnPosition;

        //포탈 초기화 및 위치 설정
        GameObject portal = Manager.GetPortal();

        portal.GetComponent<DungeonPortal>().UpdatePortalInDungeonData(roomType);
        portal.transform.position = room.PortalSpawnPosition;

        //몬스터 스포너 위치 및 크기 설정
        DungeonMonsterSpawn monsterSpawner = Manager.GetMonsterSpawner();

        monsterSpawner.transform.position = room.MonsterSpawnerPosition;

        BoxCollider spawnCollider = monsterSpawner.GetComponent<BoxCollider>();
        spawnCollider.center = Vector3.zero;
        spawnCollider.size = room.MonsterSpawnerSize;

        //카메라 바운더리 위치 및 크기 설정
        GameObject cameraBoundary = Manager.GetCameraBoundary();

        cameraBoundary.transform.position = room.CameraBoundaryPosition;
        cameraBoundary.transform.localScale = room.CameraBoundarySize;
    }
}