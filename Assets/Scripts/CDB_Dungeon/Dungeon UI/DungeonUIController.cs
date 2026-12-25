using System.Collections;

//던전 UI 제어
public class DungeonUIController
{
    private readonly DungeonUIManager Manager;
    public DungeonUIController(DungeonUIManager manager) { Manager = manager; }

    //화면 연출 상태
    private bool isLetterBox;
    private bool isScreenWipe;
    private bool isCutScene;

    //화면을 가리는 연출 존재 여부
    public bool coverScreen{ get { return isLetterBox || isScreenWipe; } }

    //전체 UI 숨김 상태
    private bool IsHiding;

    //기존 UI 활성화 상태
    private bool MiniMapActive;
    private bool GameSceneUIActive;

    //개별 UI 표시 및 숨김
    public void DisplayUI(bool display, DungeonUIDisplay target)
    {
        //전체 UI 숨김 중에는 복원할 상태만 갱신
        if (IsHiding)
        {
            if (target == Manager.GetGameBaseUI()) GameSceneUIActive = display;
            else if (target == Manager.GetMiniMap()) MiniMapActive = display;
            return;
        }

        target.Display(display);
    }

    //화면 연출 상태 및 UI 갱신
    private void SetCoverState(ref bool state, bool active)
    {
        if (state == active) return;

        state = active;
        HideAllUI(isLetterBox || isScreenWipe || isCutScene);
    }

    //컷씬 UI 숨김 및 복원
    public void HideCutSceneUI(bool hide)
    {
        SetCoverState(ref isCutScene, hide);
    }

    //레터박스 즉시 표시 및 숨김
    public void DisplayLetterBox(bool display)
    {
        SetCoverState(ref isLetterBox, display);
        Manager.GetLetterBox().Display(display);
    }

    //레터박스 등장 및 퇴장 연출
    public IEnumerator DisplayLetterBoxCoroutine(bool display, float duration)
    {
        //연출 시작 전 UI 숨김
        if (display) SetCoverState(ref isLetterBox, true);

        //레터박스 연출
        yield return Manager.GetLetterBox().DisplayCoroutine(display, duration);

        //연출 종료 후 UI 복원
        if (!display) SetCoverState(ref isLetterBox, false);
    }

    //화면 즉시 가리기 및 열기
    public void DisplayScreenWipe(bool display)
    {
        SetCoverState(ref isScreenWipe, display);
        Manager.GetScreenWipe().Display(display);
    }

    //화면 전환 연출
    public IEnumerator DisplayScreenWipeCoroutine(bool display, float duration)
    {
        //연출 시작 전 UI 숨김
        if (display) SetCoverState(ref isScreenWipe, true);

        //화면 전환 연출
        yield return Manager.GetScreenWipe().DisplayCoroutine(display, duration);

        //연출 종료 후 UI 복원
        if (!display) SetCoverState(ref isScreenWipe, false);
    }

    //전체 UI 숨김 및 복원
    public void HideAllUI(bool hide)
    {
        //중복 호출 방지
        if (IsHiding == hide) return;

        IsHiding = hide;

        DungeonUIDisplay miniMap = Manager.GetMiniMap();
        DungeonUIDisplay gameSceneUI = Manager.GetGameBaseUI();

        if (hide)
        {
            //현재 UI 활성화 상태 저장
            MiniMapActive = Manager.GetMapView().IsReady && miniMap.gameObject.activeSelf;

            GameSceneUIActive = gameSceneUI.gameObject.activeSelf;

            //UI 즉시 숨김
            if (MiniMapActive) miniMap.Display(false);
            if (GameSceneUIActive) gameSceneUI.Display(false);

            return;
        }

        //기존 UI 상태 복원
        if (MiniMapActive) miniMap.Display(true);
        if (GameSceneUIActive) gameSceneUI.Display(true);
    }
}