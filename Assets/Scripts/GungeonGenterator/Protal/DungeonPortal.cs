using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class DungeonPortal : MonoBehaviour
{
    public enum PortalType
    {
        RoomComplete,
        ExitDungeon
    }
    
    private bool IsDoorOpen;
    private Collider doorCollider;
    private SpriteRenderer OpendDoorSprite;
    private SpriteRenderer CloseDoorSprite;

    [Header("Portal Settings")]
    [SerializeField] private PortalType portalType;

    [Header("Scene Settings")]
    [SerializeField] private string townSceneName = "Game";

    public void OnEnable()
    {
        doorCollider = GetComponent<Collider>();
        //자식 오브젝트의 SpriteRenderer 컴포넌트 가져오기
        OpendDoorSprite = transform.Find("OpenDoor").GetComponent<SpriteRenderer>();
        CloseDoorSprite = transform.Find("CloseDoor").GetComponent<SpriteRenderer>();

        IsDoorOpen = false;
        SetDoorState(IsDoorOpen);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.tag.Equals("Player") && !other.tag.Equals("Character")) return;
        if (!IsDoorOpen) return;

        switch (portalType)
        {
            //던전 보스룸을 제외한 모든 방 클리어 시 포탈 활성화
            case PortalType.RoomComplete: CompleteRoom(); break;
            //던전에서 마을로 이동 시의 포탈(보스룸 클리어 후)
            case PortalType.ExitDungeon: ExitDungeon(); break;
        }
    }

    private void CompleteRoom() //방 클리어 후 포탈 활성화
    { DungeonManager.Instance.GetMapView().DisplayMapView(true); }
    private void ExitDungeon()  //보스방 클리어 후 마을로 이동
    {
        Debug.LogWarning("던전 탈출 실행!");

        // 씬 이동 전에 플레이어 이동 제한 해제
        Player player = GameManager.Instance.Player;
        if (player != null && player.TryGetComponent(out PlayerMove playerMove)) playerMove.MovementLocked = false;

        GameManager.Instance.ToNextScene(townSceneName);
    }

    public void UpdatePortalInDungeonData(RoomType roomType)
    {
        //보스방인지 확인
        portalType = roomType == RoomType.Boss ? PortalType.ExitDungeon : PortalType.RoomComplete;
        //포탈은 무조건 닫힌 상태로 시작
        IsDoorOpen = false; SetDoorState(IsDoorOpen);
    }

    public void SetDoorState(bool isOpen)
    {
        IsDoorOpen = isOpen;
        OpendDoorSprite.enabled = isOpen;
        CloseDoorSprite.enabled = !isOpen;
        doorCollider.enabled = isOpen;
    }
}