using System.Collections;
using UnityEngine;

/// <summary>Rock Golem의 방향 고정 Curl, 돌진, Uncurl 공격을 실행한다.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor), typeof(EnemyAnimationModule))]
public sealed class RollingDashTask : EnemyTask
{
    [SerializeField, Min(0f)] private float curlDuration = 0.5f;
    [SerializeField, Min(0f)] private float rollDistance = 6f;
    [SerializeField, Min(0f)] private float rollDuration = 0.6f;
    [SerializeField, Min(0f)] private float uncurlDuration = 0.5f;
    [SerializeField, Min(0f)] private float cooldownTime = 4f;

    private EnemyBase owner;
    private EnemyMotor motor;
    private EnemyAnimationModule animationModule;
    private DashHitBox dashHitBox;
    private RollingDashModule rollingDashModule;
    private WarningIndicatorModule warningModule;
    private RollingVisualModule rollingVisualModule;
    private bool ownsDash;
    private bool actionActive;
    private bool dashCompleted;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        motor = GetComponent<EnemyMotor>();
        animationModule = GetComponent<EnemyAnimationModule>();
        dashHitBox = GetComponent<DashHitBox>();
        rollingDashModule = GetComponent<RollingDashModule>();
        warningModule = GetComponent<WarningIndicatorModule>();
        rollingVisualModule = GetComponent<RollingVisualModule>();
    }

    public override bool CanRun() => owner != null && owner.HasTarget && !owner.IsDead &&
        motor != null && motor.isActiveAndEnabled && !motor.IsBusy &&
        animationModule != null && animationModule.isActiveAndEnabled &&
        rollDistance > 0f && rollDuration > 0f;

    public override IEnumerator Execute()
    {
        if (!CanRun()) yield break;

        // 공격 시작 방향은 끝까지 고정하며 위치 변경은 Motor에 맡긴다.
        Vector3 direction = owner.GetDirectionToPlayer();
        if (direction.sqrMagnitude < 0.0001f) yield break;

        try
        {
            if (!animationModule.PlayAction("Curl_F")) yield break;
            actionActive = true;
            warningModule?.Show(direction, rollDistance, curlDuration, true);
            yield return new WaitForSeconds(curlDuration);

            warningModule?.Clear();
            if (!CanRun() || !animationModule.PlayRoll()) yield break;

            dashCompleted = false;
            Vector3 target = transform.position + direction * rollDistance;
            dashHitBox?.Begin(OnPlayerHit);
            rollingDashModule?.BeginRoll();
            ownsDash = motor.TryDash(target, rollDuration, OnDashFinished, dashHitBox != null ? dashHitBox.CheckMovement : null);
            if (!ownsDash)
            {
                dashHitBox?.End();
                rollingDashModule?.EndRoll();
                yield break;
            }
            rollingVisualModule?.BeginRoll(direction);

            while (ownsDash && motor.IsDashing) yield return null;
            if (!dashCompleted || owner.IsDead || !isActiveAndEnabled) yield break;

            dashHitBox?.End();
            rollingDashModule?.EndRoll();
            rollingVisualModule?.EndRoll();
            if (!animationModule.PlayAction("Uncurl_F")) yield break;
            yield return new WaitForSeconds(uncurlDuration);

            animationModule.EndAction();
            actionActive = false;
            // 기존 DashTask와 같이 Brain 실행 슬롯에서 쿨타임을 유지한다.
            yield return new WaitForSeconds(cooldownTime);
        }
        finally
        {
            // 정상 완료와 코루틴 Dispose 모두에서 표현 상태를 정리한다.
            if (actionActive) animationModule.EndAction();
            actionActive = false;
        }
    }

    private void OnDashFinished(bool completed)
    {
        dashCompleted = completed;
        ownsDash = false;
        dashHitBox?.End();
        rollingDashModule?.EndRoll();
            rollingVisualModule?.EndRoll();
            warningModule?.Clear();
    }

    private void OnPlayerHit(Collider hit)
    {
        bool applied = owner.TryDamagePlayer(owner.attckDamege);
        Debug.Log($"[{owner.name}] Rolling Dash 적중: {hit.name}, 피해 요청: {owner.attckDamege}, 전달={(applied ? "성공" : "거부")}");
    }

    public override void Cancel()
    {
        // 외부 넉백이 이미 이동 소유권을 가져갔으면 멈추지 않는다.
        if (ownsDash && motor != null && motor.IsDashing) motor.StopMovement();
        ownsDash = false;
        dashHitBox?.End();
        rollingDashModule?.EndRoll();
        rollingVisualModule?.EndRoll();
        warningModule?.Clear();
        if (actionActive && animationModule != null) animationModule.EndAction();
        actionActive = false;
    }

    private void OnDisable() => Cancel();
}
