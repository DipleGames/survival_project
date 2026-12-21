using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using TMPro;
using UnityEngine;

public class DungeonUIManager : MonoBehaviour
{
    public static DungeonUIManager Instance { get; private set; }

    [Header("GameScene UI")]
    [SerializeField] private GameObject GameSceneUI;
    [SerializeField] private float uiMoveDistance = 100f;
    [SerializeField] private float uiDuration = 0.5f;

    [Header("MiniMap")]
    [SerializeField] private DungeonMapView mapView;

    [Header("Button Sprites")]
    [SerializeField] private DungeonUISettings dungeonUI;
    private readonly Dictionary<RoomType, Sprite> btnSprites = new();

    [Header("Dialog")]
    [SerializeField] private GameObject DialogUI;
    [SerializeField] private TextMeshProUGUI SpeakerText;
    [SerializeField] private TextMeshProUGUI ScriptText;

    //게임 UI 조회
    public GameObject GetGameSceneUI() { return GameSceneUI; }
    public float GetUIMoveDistance() { return uiMoveDistance; }
    public float GetUIDuration() { return uiDuration; }

    //미니맵 조회
    public DungeonMapView GetMapView() { return mapView; }

    //대사 UI 조회
    public GameObject GetDialogUI() { return DialogUI; }
    public TextMeshProUGUI GetSpeakerText() { return SpeakerText; }
    public TextMeshProUGUI GetScriptText() { return ScriptText; }

    //UI 제어
    private DungeonUIController controller;

    //게임 UI 표시 및 숨김
    public void DisplayGameSceneUI(bool display){ controller.DisplayUIWithAnimation(display, GameSceneUI); }

    //미니맵 표시 및 숨김
    public void DisplayMapView(bool display)
    {
        if (display)
        {
            //모든 엔티티 행동 정지
            DungeonManager.Instance.PauseAllEntity(true);
            //이동 가능한 방 갱신
            mapView.UpdateInteractableRooms(DungeonManager.Instance.GetCurrentRoomId);
        }
        controller.DisplayUIWithAnimation(display, mapView.gameObject, Vector2.up);
    }

    //대사창 등장 시키기
    public void DisplayDialog(bool display) { controller.DisplayUI(display, DialogUI); }

    //주로 던전 이펙트 매니저에서 사용될 예정
    public void HideAllUI(bool hide) { controller.HideAllUI(hide); }

    //방 타입별 버튼 스프라이트 조회
    public Sprite GetButtonSprite(RoomType roomType) { return btnSprites[roomType]; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject);return; }
        Instance = this;

        //UI 컨트롤러 초기화
        controller = new DungeonUIController(this);
        DialogUI.SetActive(false);

        foreach(var btn in dungeonUI.BtnSprites) { btnSprites.Add(btn.RoomType, btn.BtnSprite); }
    }
    private void OnDestroy()
    {
        if (Instance != this) return;

        controller.Clear();
        Instance = null;
    }
}