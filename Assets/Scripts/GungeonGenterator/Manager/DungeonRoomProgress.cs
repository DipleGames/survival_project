using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DungeonRoomProgress
{
    private DungeonManager Manager => DungeonManager.Instance;

    //현재 방 클리어 및 포탈 개방
    public void RoomComplete()
    {
        Manager.getDungeonRoom(Manager.CurrentRoomId).RoomComplete();
        DungeonPortal portal = Manager.GetPortal().GetComponent<DungeonPortal>();
        portal.SetDoorState(true);

        //보스 방 클리어 시
        if (Manager.getDungeonRoom(Manager.CurrentRoomId).RoomType == RoomType.Boss) CompleteDungeon();
    }

    //몬스터 전멸 검사 코루틴 : 머지 이후 수정!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    public Coroutine completeRoomCheckCoroutine { get; set; }
    public IEnumerator CheckCombatRoomClear()   //몬스터 사망 이벤트를 받으면 전멸 검사 요청
    {
        // 몬스터의 Destroy 처리가 완료될 때까지 대기
        yield return new WaitForEndOfFrame();
        yield return null;

        //씬에 남아 있는 몬스터 검색
        EnemyBase[] enemies = UnityEngine.Object.FindObjectsOfType<EnemyBase>();

        //임시 : 파괴 감지 컴포넌트가 붙은 몬스터
        DungeonDestroyNotifier[] others = UnityEngine.Object.FindObjectsOfType<DungeonDestroyNotifier>();

        // 몬스터가 모두 제거되었다면 방 클리어
        if (enemies.Length == 0 && others.Length == 0){ RoomComplete(); }

        completeRoomCheckCoroutine = null;
        yield break;
    }

    //방 이동 코루틴
    public IEnumerator MoveRoomCoroutine(int nextRoomId)
    {
        if (Manager == null){Debug.LogError("DungeonManager instance is null."); yield break; }

        //이동할 방의 설정 먼저 확인
        RoomType roomType = Manager.getDungeonRoom(nextRoomId).RoomType;

        RoomTypeSettings roomSetting = Manager.GetDungeonSetting(roomType);
        if (roomSetting == null){ Debug.LogError($"RoomType {roomType} 설정이 없습니다."); yield break; }

        //이동할 방의 레이아웃 확인
        if (!Manager.DungeonData.RoomLayouts.TryGetValue(roomType, out var layout) || layout == null)
        { Debug.LogError($"{roomType} 방 레이아웃이 없습니다.");yield break; }

        //화면 전환 효과 : 가리기
        yield return DungeonEffectManager.Instance.ScreenWipe(true, 1.0f);

        //이전 방 ID 저장 후 현재 방 갱신
        int prevRoomId = Manager.CurrentRoomId;
        Manager.setCurrentRoomId(nextRoomId);

        //지나온 연결선 색칠
        Manager.GetMapView().SetVisitedLine(prevRoomId, nextRoomId);

        //포탈 설정 업데이트
        DungeonPortal portal = Manager.GetPortal().GetComponent<DungeonPortal>();
        if (portal == null){Debug.LogError("DungeonPortal component is null."); yield break; }
        portal.UpdatePortalInDungeonData(roomType);

        //플레이어 위치 이동 및 잠금
        GameObject player = GameManager.Instance.Player.gameObject;
        player.GetComponent<PlayerMove>().MovementLocked = true;

        //현재 방 레이어 설정
        SetCurrentRoomLayer(roomType);

        //카메라가 새 위치를 반영하도록 대기
        yield return new WaitForEndOfFrame();
        Manager.GetMapView().DisplayMapView(false);

        //화면 전환 효과 : 보여주기
        yield return DungeonEffectManager.Instance.ScreenWipe(false, 1.0f);

        // 등록된 방 이벤트를 순서대로 실행
        foreach (var roomEvent in roomSetting.EnterRoomEvents)
        {
            if (roomEvent == null) continue;
            yield return roomEvent.Execute();
        }

        ActiveAllEntity(true);

        yield break;
    }

    public void SetCurrentRoomLayer(RoomType roomType)
    {
        DungeonRoomLayout room = Manager.DungeonData.RoomLayouts[roomType];

        //플레이어 위치 이동
        GameObject player = GameManager.Instance.Player.gameObject;
        player.transform.position = room.PlayerSpawnPosition;

        //포탈 위치 이동
        GameObject portal = Manager.GetPortal();
        portal.transform.position = room.PortalSpawnPosition;

        //몬스터 스포너 위치 및 크기 변경
        GameObject monsterSpawner = Manager.GetMonsterSpawner();
        monsterSpawner.transform.position = room.MonsterSpawnerPosition;

        BoxCollider spawnCollider = monsterSpawner.GetComponent<BoxCollider>();
        spawnCollider.center = Vector3.zero;
        spawnCollider.size = room.MonsterSpawnerSize;

        //카메라 경계 이동 및 크기 변경
        GameObject cameraBoundary = Manager.GetCameraBoundary();
        cameraBoundary.transform.position = room.CameraBoundaryPosition;
        cameraBoundary.transform.localScale = room.CameraBoundarySize;
    }

    public void CompleteDungeon()
    {
        DungeonDataset.DungeonProgress = Mathf.Max(DungeonDataset.DungeonProgress, (int)Manager.CurrentDungeonType);
    }

    //모든 엔티티 활성화/비활성화
    public void ActiveAllEntity(bool active) 
    {
        ActivePlayer(active);
        //ActiveBoss(active);
        //ActiveEnemies(active);
    }
    //플레이어 활성화/비활성화
    public void ActivePlayer(bool active)
    {
        if (GameManager.Instance.Player == null) return;
        GameObject player = GameManager.Instance.Player.gameObject;

        player.GetComponent<PlayerMove>().MovementLocked = !active;               //이동 잠금 해제
        player.GetComponent<PlayerCombatController>().isCombatMode = active;    //전투 모드 활성화
    }

    /* 머지 이후 수정 필요 : 현재 사용 X
    public void ActiveBoss(bool active, GameObject boss = null)
    {
        if(boss == null) boss = GameObject.FindGameObjectWithTag("Boss");
        if (boss == null) return;   //찾는데도 null이면 넘기기

        // 전투
        if (boss.TryGetComponent<BossMovement>(out var movement)) movement.enabled = active;
        if (boss.TryGetComponent<BossController>(out var controller)) controller.enabled = active;
    }

    public void ActiveEnemies(bool active, GameObject Enemy = null)
    {
        if(Enemy != null)
        {
            if(Enemy.TryGetComponent<EnemyBase>(out var component)) component.enabled = active;
            return;
        }

        //씬에 남아 있는 몬스터 검색
        EnemyBase[] enemies = UnityEngine.Object.FindObjectsOfType<EnemyBase>();
        foreach (var enemy in enemies) { enemy.enabled = active; }
    }
     */

}
