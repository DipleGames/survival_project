using UnityEngine;

//플레이어와 겹치는 UI 투명도 제어
[RequireComponent(typeof(CanvasGroup))]
public class DungeonUIPlayerFade : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField, Range(0f, 1f)] private float fadeAlpha = 0.25f;
    [SerializeField] private float fadeDuration = 0.15f;
    [SerializeField] private float padding = 40f;

    private CanvasGroup canvasGroup;
    private RectTransform rect;
    private Canvas canvas;
    private Camera mainCamera;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (DungeonManager.Instance == null) return;

        GameObject player = DungeonManager.Instance.Player;
        if (player == null || mainCamera == null) return;

        //플레이어와 UI 영역 겹침 확인
        bool isOverlap = IsPlayerOverlap(player.transform.position);

        //목표 투명도 설정
        float targetAlpha = isOverlap ? fadeAlpha : 1f;

        //투명도 변경
        canvasGroup.alpha = Mathf.MoveTowards(
            canvasGroup.alpha,
            targetAlpha,
            (1f - fadeAlpha) * Time.unscaledDeltaTime / Mathf.Max(fadeDuration, 0.001f));
    }

    //플레이어와 UI 영역 겹침 확인
    private bool IsPlayerOverlap(Vector3 playerPosition)
    {
        //플레이어 월드 좌표를 화면 좌표로 변환
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(playerPosition);

        if (screenPosition.z <= 0f) return false;

        //화면 좌표를 UI 내부 좌표로 변환
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect, screenPosition, uiCamera, out Vector2 localPosition))
            return false;

        //플레이어 크기를 고려한 감지 영역 확장
        Rect area = rect.rect;

        area.xMin -= padding;
        area.xMax += padding;
        area.yMin -= padding;
        area.yMax += padding;

        return area.Contains(localPosition);
    }

    private void OnDisable() { canvasGroup.alpha = 1f; }
}