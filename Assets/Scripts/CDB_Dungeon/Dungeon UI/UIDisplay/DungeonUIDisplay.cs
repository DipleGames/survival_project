using DG.Tweening;
using System.Collections;
using UnityEngine;

//던전 UI 표시 및 숨김
public class DungeonUIDisplay : MonoBehaviour
{
    //대기 없이 UI 표시 및 숨김
    public virtual void Display(bool display)
    {
        DOTween.Kill(this, true);
        gameObject.SetActive(display);
    }

    //코루틴을 통한 UI 표시 및 숨김
    public virtual IEnumerator DisplayCoroutine(bool display, float duration)
    {
        Display(display);
        yield break;
    }

    //UI 비활성화 시 연출 정리
    protected virtual void OnDisable(){ DOTween.Kill(this, true); }
}