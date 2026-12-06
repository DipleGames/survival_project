using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemyBrain : MonoBehaviour
{
    [Tooltip("자체 행동 루프를 사용하지 않는 몬스터의 행동을 자동으로 선택합니다.")]
    [SerializeField] private bool useSelector;
    [SerializeField] private EnemyNode[] nodes = Array.Empty<EnemyNode>();

    private EnemyBase owner;
    private EnemyMotor motor;
    private Coroutine activeRoutine;
    private Action onInterrupted;
    private EnemyTask activeTask;
    private bool transitioning;
    private uint generation;

    public bool IsRunning => activeRoutine != null;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        motor = GetComponent<EnemyMotor>();
    }

    private bool CanAct => isActiveAndEnabled && (owner == null || (owner.isActiveAndEnabled && !owner.IsDead));
    private bool MotorAvailable => motor == null || (motor.isActiveAndEnabled && !motor.IsBusy);

    private void Update()
    {
        // 실행 중 Task 컴포넌트만 해제하거나 제거한 경우도 정리한다.
        if (!ReferenceEquals(activeTask, null) && (activeTask == null || !activeTask.isActiveAndEnabled))
        {
            StopBehavior();
            return;
        }

        // 기존 파생 몬스터의 개별 Update와 자동 선택이 동시에 판단하지 않도록 한다.
        if (!useSelector || IsRunning || transitioning || !CanAct || owner == null ||
            !owner.SupportsSelector || !MotorAvailable) return;

        if (EnemySelector.TrySelect(nodes, gameObject, out EnemyNode node))
            StartTask(node.Task);
    }

    // 기존 호출부는 첫 프레임 대기 및 취소 콜백 방식을 유지한다.
    public bool TryRun(IEnumerator behavior, Action onInterrupted = null)
    {
        if (behavior == null || transitioning || IsRunning || !CanAct) return false;
        return StartRoutine(behavior, onInterrupted);
    }

    // 이벤트 요청은 Selector 순위와 별도로 현재 Task의 중단 정책을 적용한다.
    public bool TryInterrupt(EnemyTask next, bool allowKnockback = false)
    {
        if (transitioning || !CanAct || owner == null || next == activeTask ||
            !EnemyTask.IsAvailable(next, gameObject)) return false;

        if (motor != null && (!motor.isActiveAndEnabled || (motor.IsKnockback && !allowKnockback) ||
            (motor.IsBusy && !IsRunning && !(allowKnockback && motor.IsKnockback)))) return false;

        if (!next.CanRun() || (activeTask != null && !activeTask.CanBeInterruptedBy(next))) return false;
        return StartTask(next, allowKnockback);
    }

    private bool StartTask(EnemyTask task, bool allowKnockback = false)
    {
        transitioning = true;
        uint beforeStop = generation;
        try
        {
            bool replacing = IsRunning;
            CancelCurrent();
            // 취소 콜백이 개체를 비활성화하거나 명시적으로 중단했으면 교체도 취소한다.
            if (generation != beforeStop || !CanAct || (!MotorAvailable && !(allowKnockback && motor != null && motor.IsKnockback)) ||
                !EnemyTask.IsAvailable(task, gameObject) || (replacing && !task.CanRun())) return false;

            bool started = false;
            try
            {
                if (!task.TryBegin() || generation != beforeStop || !CanAct || !task.isActiveAndEnabled)
                    return false;

                IEnumerator behavior = task.Execute();
                if (behavior == null || generation != beforeStop || !CanAct || !task.isActiveAndEnabled)
                    return false;

                activeTask = task;
                started = StartRoutine(behavior, task.Cancel);
                return started;
            }
            finally
            {
                // 부분 시작도 같은 취소 경로로 되돌린다. 이전 행동은 재생하지 않는다.
                if (!started)
                {
                    activeTask = null;
                    if (task != null) task.Cancel();
                }
            }
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
            return false;
        }
        finally
        {
            transitioning = false;
        }
    }

    private bool StartRoutine(IEnumerator behavior, Action interrupted)
    {
        activeRoutine = StartCoroutine(RunBehavior(behavior, ++generation));
        if (!IsRunning) return false;
        onInterrupted = interrupted;
        return true;
    }

    private IEnumerator RunBehavior(IEnumerator behavior, uint id)
    {
        // 핸들 할당 후 본문을 실행한다. Task의 동기 시작은 이미 끝난 상태다.
        yield return null;
        yield return behavior;

        if (generation == id)
        {
            activeRoutine = null;
            activeTask = null;
            onInterrupted = null;
        }
    }

    public void StopBehavior()
    {
        ++generation;
        bool wasTransitioning = transitioning;
        transitioning = true;
        try
        {
            CancelCurrent();
        }
        finally
        {
            transitioning = wasTransitioning;
        }
    }

    private void CancelCurrent()
    {
        if (!IsRunning) return;

        Coroutine routine = activeRoutine;
        Action interrupted = onInterrupted;
        activeRoutine = null;
        activeTask = null;
        onInterrupted = null;
        StopCoroutine(routine);
        interrupted?.Invoke();
    }

    private void OnDisable()
    {
        StopBehavior();
    }
}
