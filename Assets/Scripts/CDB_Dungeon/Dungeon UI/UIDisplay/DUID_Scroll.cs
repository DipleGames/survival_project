using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

//두루마리 등장 및 펼치기 연출
[RequireComponent(typeof(CanvasGroup))]
public class DUID_Scroll : DungeonUIDisplay
{
    [Header("Slide Fade Settings")]
    [SerializeField] private float uiMoveDistance = 100f;
    [SerializeField] private float uiDuration = 0.5f;

    [Header("Scroll Animation")]
    [SerializeField] private float scrollOpenDuration = 0.65f;
    [SerializeField] private float scrollStartGap = 45f;
    [SerializeField] private float scrollDelay = 0.1f;

    private CanvasGroup canvasGroup;

    private RectTransform ScrollTop;
    private RectTransform ScrollBottom;
    private RectMask2D ScrollMask;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        //두루마리 연출 오브젝트 연결
        ScrollTop = transform.Find("ScrollTop").GetComponent<RectTransform>();
        ScrollBottom = transform.Find("ScrollBottom").GetComponent<RectTransform>();
        ScrollMask = transform.Find("ScrollMask").GetComponent<RectMask2D>();
    }

    public override void Display(bool display)
    {
        base.Display(display);

        //UI 즉시 숨김
        if (!display) return;

        //연출 중 입력 방지
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0f;

        //레이아웃 갱신
        Canvas.ForceUpdateCanvases();

        //두루마리의 펼쳐진 위치 저장
        float topEndY = ScrollTop.anchoredPosition.y;
        float bottomEndY = ScrollBottom.anchoredPosition.y;

        //현재 화면 크기에 맞춰 이동 거리 계산
        float halfHeight = ScrollMask.rectTransform.rect.height * 0.5f;
        float moveDistance = Mathf.Max(0f, halfHeight - scrollStartGap);

        //두루마리가 접힌 상태의 위치
        float topStartY = topEndY - moveDistance;
        float bottomStartY = bottomEndY + moveDistance;

        //접힌 두루마리를 중앙보다 위에 배치
        ScrollTop.anchoredPosition = new Vector2(ScrollTop.anchoredPosition.x, topStartY + uiMoveDistance);
        ScrollBottom.anchoredPosition = new Vector2(ScrollBottom.anchoredPosition.x, bottomStartY + uiMoveDistance);

        //양피지 노출 영역 초기화
        ScrollMask.padding = new Vector4(0f, halfHeight, 0f, halfHeight);

        Sequence sequence = DOTween.Sequence();

        //접힌 두루마리 등장
        sequence.Append(ScrollTop.DOAnchorPosY(topStartY, uiDuration).SetEase(Ease.OutCubic));

        sequence.Join(ScrollBottom.DOAnchorPosY(bottomStartY, uiDuration).SetEase(Ease.OutCubic));

        //두루마리 페이드 인
        sequence.Join(canvasGroup.DOFade(1f, uiDuration).SetEase(Ease.OutQuad));

        //두루마리 등장 후 잠시 대기
        sequence.AppendInterval(scrollDelay);

        //상단 두루마리 펼치기
        sequence.Append(ScrollTop.DOAnchorPosY(topEndY, scrollOpenDuration).SetEase(Ease.InOutCubic));

        //하단 두루마리 펼치기
        sequence.Join(ScrollBottom.DOAnchorPosY(bottomEndY, scrollOpenDuration).SetEase(Ease.InOutCubic));

        //두루마리가 펼쳐지는 만큼 지도 노출
        sequence.Join(DOTween.To(
            () => ScrollMask.padding,
            value => ScrollMask.padding = value,
            Vector4.zero,
            scrollOpenDuration
        ).SetEase(Ease.InOutCubic));

        //연출 식별 및 정리
        sequence.SetTarget(this);
        sequence.SetLink(gameObject);

        //연출 완료 후 입력 허용
        sequence.OnComplete(EnableInput);
    }

    //UI 입력 활성화
    private void EnableInput()
    {
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }
}