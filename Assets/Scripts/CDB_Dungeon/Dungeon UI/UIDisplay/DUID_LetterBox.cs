using DG.Tweening;
using System.Collections;
using UnityEngine;

//레터박스 등장 및 퇴장 연출
public class DUID_LetterBox : DungeonUIDisplay
{
    private RectTransform TopLetterbox;
    private RectTransform BottomLetterbox;

    private void Awake()
    {
        //레터박스 오브젝트 연결
        Transform letterBoxes = transform.Find("LetterBoxes");

        TopLetterbox = letterBoxes.Find("TopLetterbox").GetComponent<RectTransform>();
        BottomLetterbox = letterBoxes.Find("BottomLetterbox").GetComponent<RectTransform>();
    }

    //레터박스 즉시 표시 및 숨김
    public override void Display(bool display)
    {
        base.Display(display);

        if (!display) return;

        TopLetterbox.anchoredPosition = new Vector2(0f, 256f);
        BottomLetterbox.anchoredPosition = new Vector2(0f, -256f);
    }

    //레터박스 등장 및 퇴장 연출
    public override IEnumerator DisplayCoroutine(bool display, float duration)
    {
        //기존 연출 종료 및 레터박스 활성화
        if (!display && !gameObject.activeSelf) yield break;

        base.Display(true);

        //레터박스 시작 위치 설정
        if (display)
        {
            TopLetterbox.anchoredPosition = new Vector2(0f, 500f);
            BottomLetterbox.anchoredPosition = new Vector2(0f, -500f);
        }
        else
        {
            TopLetterbox.anchoredPosition = new Vector2(0f, 256f);
            BottomLetterbox.anchoredPosition = new Vector2(0f, -256f);
        }

        //레터박스 이동
        Sequence sequence = DOTween.Sequence();

        sequence.Join(TopLetterbox.DOAnchorPosY(display ? 256f : 500f, duration));

        sequence.Join(BottomLetterbox.DOAnchorPosY(display ? -256f : -500f, duration));

        //연출 식별 및 정리
        sequence.SetTarget(this);
        sequence.SetLink(gameObject);

        //레터박스 이동 완료 대기
        yield return sequence.WaitForCompletion();

        //레터박스 비활성화
        if (!display) base.Display(false);
    }
}