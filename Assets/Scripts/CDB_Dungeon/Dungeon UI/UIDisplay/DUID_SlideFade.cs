using DG.Tweening;
using UnityEngine;

//UI 이동 및 페이드 인 연출
[RequireComponent(typeof(CanvasGroup))]
public class DUID_SlideFade : DungeonUIDisplay
{
    [Header("Slide Fade Settings")]
    [SerializeField] private Vector2 direction = Vector2.down;
    [SerializeField] private float uiMoveDistance = 100f;
    [SerializeField] private float uiDuration = 0.5f;

    private CanvasGroup canvasGroup;

    private void Awake(){ canvasGroup = GetComponent<CanvasGroup>(); }

    public override void Display(bool display)
    {
        base.Display(display);

        //UI 즉시 숨김
        if (!display) return;

        //투명 상태로 시작
        canvasGroup.alpha = 0f;

        Sequence sequence = DOTween.Sequence();

        //활성화된 자식 UI 이동
        foreach (Transform child in transform)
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

        //연출 식별 및 정리
        sequence.SetTarget(this);
        sequence.SetLink(gameObject);
    }
}