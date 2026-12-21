using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//던전 진행 관리
public class DungeonRoomProgress
{
    private readonly DungeonManager Manager;
    public DungeonRoomProgress(DungeonManager manager){ Manager = manager; }

    public IEnumerator ExecuteRoomEvents(List<DungeonRoomEvents> RoomEvents)
    {
        //등록된 방 입장 이벤트 순차 실행
        if (RoomEvents != null)
        {
            foreach (var roomEvent in RoomEvents)
            {
                if (roomEvent == null) continue;
                yield return roomEvent.Execute();
            }
        }
    }

    //현재 방 클리어 처리
    public void RoomComplete()
    {
        if (Manager.DungeonData == null) return;

        //현재 방 데이터 확인
        if (!Manager.DungeonData.DungeonMap.TryGetValue(Manager.GetCurrentRoomId, out var room) || room == null)
        { Debug.LogError("현재 방 정보를 찾을 수 없습니다."); return; }

        //이미 클리어한 방이면 종료
        if (room.IsComplete) return;

        //포탈 확인
        GameObject portalObj = Manager.GetPortal();

        if (portalObj == null || !portalObj.TryGetComponent<DungeonPortal>(out var portal))
        { Debug.LogError("DungeonPortal이 없습니다."); return; }

        //방 클리어 및 포탈 개방
        room.RoomComplete();
        portal.SetDoorState(true);

        //보스방 클리어 시 던전 진행도 갱신
        if (room.RoomType == RoomType.Boss) DungeonComplete();
    }

    //던전 클리어 처리
    private void DungeonComplete()
    {
        DungeonDataset.DungeonStage = Mathf.Max(DungeonDataset.DungeonStage, (int)Manager.GetDungeonType);
    }
}