using System.Collections;
using UnityEngine;

// 행동 하나를 정의한다. 실행 코루틴은 같은 오브젝트의 Brain이 소유한다.
public abstract class EnemyTask : MonoBehaviour
{
    internal static bool IsAvailable(EnemyTask task, GameObject owner)
    {
        return task != null && task.isActiveAndEnabled && task.gameObject == owner;
    }

    public virtual bool CanRun() => true;

    // 외부 이벤트로 교체할 때 현재 행동이 다음 행동을 허용하는지 확인한다.
    public virtual bool CanBeInterruptedBy(EnemyTask next) => true;

    // 무적이나 이동 예약 등 성공 반환 전에 필요한 상태를 동기 적용한다.
    public virtual bool TryBegin() => true;
    public abstract IEnumerator Execute();

    // 시작 실패나 강제 중단 시 부분적으로 적용된 상태까지 정리한다.
    public virtual void Cancel() { }
}
