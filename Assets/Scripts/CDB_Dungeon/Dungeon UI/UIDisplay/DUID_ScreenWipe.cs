using DG.Tweening;
using System.Collections;
using UnityEngine;

//화면 전환 연출
public class DUID_ScreenWipe : DungeonUIDisplay
{
    private RectTransform WipeBox;

    private void Awake()
    {
        //화면 전환 오브젝트 연결
        WipeBox = transform.Find("WipeBox").GetComponent<RectTransform>();
    }

    //화면 즉시 가리기 및 열기
    public override void Display(bool display)
    {
        base.Display(display);

        if (!display) return;
        WipeBox.anchoredPosition = Vector2.zero;
    }

    //화면 전환 연출
    public override IEnumerator DisplayCoroutine(bool display, float duration)
    {
        //기존 연출 종료 및 화면 전환 활성화
        if (!display && !gameObject.activeSelf) yield break;

        base.Display(true);

        //화면 전환 시작 위치 설정
        if (display){ WipeBox.anchoredPosition = new Vector2(0f, 900f); }
        else{ WipeBox.anchoredPosition = Vector2.zero; }

        //화면 전환 이동
        Sequence sequence = DOTween.Sequence();

        sequence.Join(WipeBox.DOAnchorPosY(display ? 0f : -900f, duration));

        //연출 식별 및 정리
        sequence.SetTarget(this);
        sequence.SetLink(gameObject);

        //화면 전환 완료 대기
        yield return sequence.WaitForCompletion();

        //화면 전환 비활성화
        if (!display) base.Display(false);
    }
}