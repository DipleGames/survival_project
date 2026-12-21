using DG.Tweening;
using UnityEngine;
using System.Collections;
using TMPro;

//던전 UI 제어
public class DungeonUIController
{
    private readonly DungeonUIManager Manager;
    public DungeonUIController(DungeonUIManager manager) { Manager = manager; }

    private bool IsHiding;
    private bool MiniMapActive;
    private bool GameSceneUIActive;

    //UI 등장 : 연출X
    public void DisplayUI(bool display, GameObject target) { target.SetActive(display); }

    //UI 등장 : 연출O
    public void DisplayUIWithAnimation(bool display, GameObject target, Vector2 direction = default)
    {
        //전체 UI 숨김 중에는 복원할 상태만 갱신
        if (IsHiding)
        {
            if (target == Manager.GetGameSceneUI()) { GameSceneUIActive = display; }
            else if (target == Manager.GetMapView().gameObject) { MiniMapActive = display; }
            return;
        }
        if (direction == default) direction = Vector2.down;

        //해당 UI의 기존 연출 완료 및 제거
        DOTween.Kill(target, true);

        //UI 즉시 숨김
        if (!display) { DisplayUI(false, target); return; }

        CanvasGroup canvasGroup = target.GetComponent<CanvasGroup>();

        //미니맵 등장 연출 중 입력 방지
        bool isMapView = target == Manager.GetMapView().gameObject;
        if (isMapView)
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        float uiMoveDistance = Manager.GetUIMoveDistance();
        float uiDuration = Manager.GetUIDuration();

        //투명 상태로 시작
        canvasGroup.alpha = 0f;
        target.SetActive(true);

        Sequence sequence = DOTween.Sequence();

        //활성화된 자식 UI들을 아래에서 위로 이동
        foreach (Transform child in target.transform)
        {
            if (!child.gameObject.activeSelf) continue;
            if (!child.TryGetComponent<RectTransform>(out var rect)) continue;

            Vector2 endPoint = rect.anchoredPosition;

            //시작 위치 설정
            rect.anchoredPosition = endPoint + direction * uiMoveDistance;

            //원래 위치로 이동
            sequence.Join(rect.DOAnchorPos(endPoint, uiDuration).SetEase(Ease.OutCubic));
        }

        //전체 UI 페이드 인
        sequence.Join(canvasGroup.DOFade(1f, uiDuration).SetEase(Ease.OutQuad));

        //UI별 연출 구분 및 오브젝트 제거 시 정리
        sequence.SetId(target);
        sequence.SetTarget(this);
        sequence.SetLink(target);

        //미니맵 등장 연출 완료 후 입력 허용
        if (isMapView)
        {
            sequence.OnComplete(() => {
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            });
        }
    }

    //던전 이펙트 매니저에서 사용할 예정
    public void HideAllUI(bool hide)
    {
        //HideAllUI 연속 호출 방지
        if (IsHiding == hide) return;

        IsHiding = hide;

        GameObject miniMap = Manager.GetMapView().gameObject;
        GameObject gameSceneUI = Manager.GetGameSceneUI();

        if (hide)
        {
            //현재 UI 활성화 상태 저장
            MiniMapActive = Manager.GetMapView().IsReady && miniMap.activeSelf;
            GameSceneUIActive = gameSceneUI.activeSelf;

            //미니맵 생성 중에는 오브젝트를 비활성화하지 않음
            if (MiniMapActive) DisplayUI(false, miniMap);

            DisplayUI(false, gameSceneUI);
            return;
        }

        //기존 UI 상태 복원
        if (MiniMapActive) { DisplayUIWithAnimation(true, miniMap, Vector2.up); }

        if (GameSceneUIActive){ DisplayUIWithAnimation(true, gameSceneUI); }
    }

    //UI 연출 정리
    public void Clear()
    {
        DOTween.Kill(this, true);
    }
}