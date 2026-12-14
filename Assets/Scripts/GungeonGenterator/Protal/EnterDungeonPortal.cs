using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DungeonPortal;

public class EnterDungeonPortal : MonoBehaviour
{
    private bool IsDoorOpen;
    private Collider doorCollider;
    private SpriteRenderer OpendDoorSprite;
    private SpriteRenderer CloseDoorSprite;

    [Header("Portal Settings")]
    [SerializeField] private DungeonType dungeonType;

    [Header("Scene Settings")]
    [SerializeField] private string dungeonSceneName = "DungeonScene";
    [SerializeField] private string townSceneName = "Game";

    public void OnEnable()
    {
        doorCollider = GetComponent<Collider>();
        //자식 오브젝트의 SpriteRenderer 컴포넌트 가져오기
        OpendDoorSprite = transform.Find("OpenDoor").GetComponent<SpriteRenderer>();
        CloseDoorSprite = transform.Find("CloseDoor").GetComponent<SpriteRenderer>();

        //!!!!!!!!!!!!!던전 열린 여부를 DungeonDataset에서 확인, 추후 변경될 수 있음
        if(((int)dungeonType) > DungeonDataset.DungeonProgress) IsDoorOpen = false;
        else IsDoorOpen = true;

        SetDoorState(IsDoorOpen);
    }

    public void SetDoorState(bool isOpen)
    {
        IsDoorOpen = isOpen;
        OpendDoorSprite.enabled = isOpen;
        CloseDoorSprite.enabled = !isOpen;
        doorCollider.enabled = isOpen;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.tag.Equals("Player") && !other.tag.Equals("Character")) return;
        if(!IsDoorOpen) return;

        if (dungeonType == DungeonType.None)
        {
            Debug.LogError("던전 타입이 지정되지 않았습니다.");
            return;
        }

        // 중복 입장 방지
        SetDoorState(false);

        // 입장할 던전 타입 저장
        DungeonDataset.SelectedDungeonType = dungeonType;

        Debug.LogWarning($"{dungeonType} 던전 입장 실행!");

        // 공통 던전 씬으로 이동
        GameManager.Instance.ToNextScene(dungeonSceneName);
    }
}
