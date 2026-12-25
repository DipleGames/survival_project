using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class DungeonRoomButton : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI txt_RoomId;

    [Header("Hover Effect")]
    [SerializeField] private float hoverScale = 1.15f;
    [SerializeField] private float hoverDuration = 0.15f;

    private int roomId;
    private Button button;

    private Vector3 originalScale;
    private Tween hoverTween;

    private void Awake()
    {
        button = GetComponent<Button>();
        originalScale = transform.localScale;
    }

    public void SetId(int _id)
    {
        roomId = _id;

        //TMP 텍스트 초기화
        if (txt_RoomId != null) txt_RoomId.text = "";

        //방 타입에 따른 버튼 스프라이트 변경
        RoomType roomType = DungeonManager.Instance.getDungeonRoom(roomId).RoomType;
        button.image.sprite = DungeonUIManager.Instance.GetButtonSprite(roomType);

        //버튼 클릭 이벤트 등록
        button.onClick.RemoveListener(OnClickButton);
        button.onClick.AddListener(OnClickButton);
    }

    //마우스 진입
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.IsInteractable()) return;
        if (!DungeonManager.Instance.CanMoveTo(roomId)) return;

        hoverTween?.Kill();

        //버튼 확대
        hoverTween = transform.DOScale(originalScale * hoverScale, hoverDuration).SetEase(Ease.OutBack);
    }

    //마우스 이탈
    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverTween == null) return;

        hoverTween.Kill();

        //버튼 크기 복원
        hoverTween = transform.DOScale(originalScale, hoverDuration).SetEase(Ease.OutQuad);
    }

    //방 이동 요청
    private void OnClickButton()
    {
        var manager = DungeonManager.Instance;
        if (manager == null) return;

        manager.MoveTo(roomId);
    }

    //호버 연출 초기화
    private void OnDisable()
    {
        hoverTween?.Kill();
        hoverTween = null;

        transform.localScale = originalScale;
    }
}