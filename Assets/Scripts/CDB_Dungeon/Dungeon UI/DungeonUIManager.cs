using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DungeonUIManager : MonoBehaviour
{
    public static DungeonUIManager Instance { get; private set; }


    [Header("Mini Map")]
    [SerializeField] private DungeonUIDisplay MiniMap;

    [Header("Dialog")]
    [SerializeField] private DungeonUIDisplay Dialog;
    [SerializeField] private TextMeshProUGUI SpeakerText;
    [SerializeField] private TextMeshProUGUI ScriptText;

    [Header("Letter Box")]
    [SerializeField] private DungeonUIDisplay LetterBox;

    [Header("Screen Wipe")]
    [SerializeField] private DungeonUIDisplay ScreenWipe;

    [Header("Game Base UI")]
    [SerializeField] private DungeonUIDisplay GameBaseUI;

    [Header("Button Sprites")]
    [SerializeField] private DungeonUISettings dungeonUI;
    private readonly Dictionary<RoomType, Sprite> btnSprites = new();

    //UI 제어
    private DungeonUIController controller;

    //화면을 가리는 연출 존재 여부
    public static bool coverScreen{ get { return Instance != null && Instance.controller.coverScreen; } }

    //게임 UI 조회
    public DungeonUIDisplay GetGameBaseUI() { return GameBaseUI; }

    //미니맵 조회
    public DungeonMapView GetMapView() { return MiniMap.GetComponent<DungeonMapView>(); }
    public DungeonUIDisplay GetMiniMap() { return MiniMap; }

    //대사 UI 조회
    public DungeonUIDisplay GetDialog() { return Dialog; }
    public TextMeshProUGUI GetSpeakerText() { return SpeakerText; }
    public TextMeshProUGUI GetScriptText() { return ScriptText; }

    //레터박스 조회
    public DungeonUIDisplay GetLetterBox() { return LetterBox; }

    //스크린 스와이프 조회
    public DungeonUIDisplay GetScreenWipe() { return ScreenWipe; }

    //방 타입별 버튼 스프라이트 조회
    public Sprite GetButtonSprite(RoomType roomType){ return btnSprites[roomType]; }

    //게임 UI 표시 및 숨김
    public void DisplayOtherUI(bool display){ controller.DisplayUI(display, GameBaseUI); }

    //미니맵 표시 및 숨김
    public void DisplayMiniMap(bool display)
    {
        if (display)
        {
            //모든 엔티티 행동 정지
            DungeonManager.Instance.PauseAllEntity(true);
            //이동 가능한 방 갱신
            GetMapView().UpdateInteractableRooms(DungeonManager.Instance.GetCurrentRoomId);
        }
        controller.DisplayUI(display, MiniMap);
    }

    //대사창 표시 및 숨김
    public void DisplayDialog(bool display){ Dialog.Display(display); }

    //레터박스
    public void DisplayLetterBox(bool display){ controller.DisplayLetterBox(display); } //즉시 표시 및 숨김
    public IEnumerator DisplayLetterBoxCoroutine(bool display, float duration)          //등장 및 퇴장 연출
    { return controller.DisplayLetterBoxCoroutine(display, duration); }

    //화면 전체 가리기
    public void DisplayScreenWipe(bool display) { controller.DisplayScreenWipe(display); }  //즉시 가리기 및 열기
    public IEnumerator DisplayScreenWipeCoroutine(bool display, float duration = 1.5f)      //화면 전환 연출
    { return controller.DisplayScreenWipeCoroutine(display, duration); }

    //컷씬 UI 숨김 및 복원
    public void HideCutSceneUI(bool hide) { controller.HideCutSceneUI(hide); }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        //UI 컨트롤러 초기화
        controller = new DungeonUIController(this);

        //UI 초기화
        Dialog.Display(false);
        LetterBox.Display(false);
        ScreenWipe.Display(false);

        //방 타입별 버튼 스프라이트 등록
        foreach (var btn in dungeonUI.BtnSprites)
        {
            btnSprites.Add(btn.RoomType, btn.BtnSprite);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}