using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class DashSlashTask : EnemyTask
{
    [Header("전조 및 돌진")]
    public bool isVariant;
    public float telegraphDuration = 0.5f;
    public float dashDistance = 5f;
    public float dashDuration = 0.2f;
    public float cooldownTime = 1.5f;
    [Header("베기 이펙트")]
    [SerializeField] private MeleeHitBox hitBox;
    // 기존 Prefab/Scene의 Task Override 경로를 유지하는 숨김 호환 필드.
    [SerializeField] private SpriteTelegraphModule telegraphModule;
    [SerializeField] private AttackVisualModule attackVisualModule;
    // 기존 프리팹과 Scene의 참조 Override 호환용. 표시 및 Tween은 Module이 관리한다.

    private EnemyBase owner;
    internal bool OwnsMovement { get; private set; }

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        hitBox = GetComponent<MeleeHitBox>();
        telegraphModule = GetComponent<SpriteTelegraphModule>();
        attackVisualModule = GetComponent<AttackVisualModule>();
        if (telegraphModule != null) telegraphModule.ConfigureIfMissing(owner.childSpriteRenderer, transform);
        attackVisualModule?.ClearSlash();
    }

    public override bool CanRun() => owner != null && owner.HasTarget && owner.Motor.isActiveAndEnabled && !owner.Motor.IsBusy;

    public override IEnumerator Execute()
    {
        if (!owner.HasTarget || owner.Motor.IsBusy) yield break;
        Vector3 offset = owner.GetPlayerOffset();
        Vector3 direction = offset.sqrMagnitude < 0.001f ? Vector3.right * owner.GetFacingSign() : offset.normalized;

        // 각 타격의 전조 시작 시 조준하고 돌진·베기까지 같은 방향을 사용한다.
        for (int remaining = isVariant ? 2 : 1; remaining > 0 && owner.HasTarget; remaining--)
        {
            offset = owner.GetPlayerOffset();
            if (offset.sqrMagnitude > 0.001f) direction = offset.normalized;
            owner.UpdateFacingDirection(owner.childSpriteRenderer);
            bool completed = false;
            void FinishMove(bool normal)
            {
                completed = normal;
                OwnsMovement = false;
            }

            OwnsMovement = owner.Motor.TryPullBack(transform.position - direction * 0.4f, telegraphDuration, FinishMove);
            if (!OwnsMovement) break;
            BeginTelegraph();
            while (OwnsMovement) yield return null;
            RestoreTelegraph();
            if (!completed) break;

            OwnsMovement = owner.Motor.TryDash(transform.position + direction * dashDistance, dashDuration, FinishMove);
            if (!OwnsMovement) break;
            while (OwnsMovement) yield return null;
            if (!completed) break;

            yield return new WaitForSeconds(0.2f);
            // 베기 직전에 공격 가능 상태 재확인
            if (owner.IsDead || !owner.HasTarget || owner.Motor.IsBusy) break;
            ExecuteSlash(direction);
            // 아종의 다음 공격까지 기존 대기 시간 유지
            if (remaining > 1) yield return new WaitForSeconds(0.25f);
        }
        yield return new WaitForSeconds(cooldownTime);
    }

    private void BeginTelegraph()
    {
        telegraphModule?.Begin(owner.OriginalColor, telegraphDuration);
    }

    private void RestoreTelegraph()
    {
        telegraphModule?.Restore();
    }

    private void ExecuteSlash(Vector3 direction)
    {
        float sign = Mathf.Abs(direction.x) > 0.01f ? Mathf.Sign(direction.x) : owner.GetFacingSign();
        owner.UpdateFacingDirection(owner.childSpriteRenderer);
        Vector3 center = hitBox != null ? hitBox.GetCenter(transform, sign, Mathf.Abs(hitBox.ForwardOffset)) : transform.position;
        attackVisualModule?.ShowSlash(center, sign);
        if (hitBox == null) return;
        // 실제 플레이어 적중 시 피해 전달
        foreach (Collider hit in hitBox.Query(center))
        {
            if (!owner.IsPlayerHit(hit)) continue;
            owner.TryDamagePlayer(owner.attckDamege);
            Debug.Log($"[{name}] 베기 적중: {hit.name}, 피해 요청: {owner.attckDamege}");
            break;
        }
    }

    public override void Cancel()
    {
        RestoreTelegraph();
        attackVisualModule?.ClearSlash();
        if (OwnsMovement) owner.Motor.StopMovement();
    }

    private void OnDisable() => Cancel();

    private void OnDrawGizmosSelected()
    {
        var enemy = GetComponent<EnemyBase>();
        if (enemy == null) return;
        Gizmos.color = Color.red;
        Vector3 center = hitBox != null ? hitBox.GetCenter(transform, enemy.GetFacingSign(), Mathf.Abs(hitBox.ForwardOffset))
            : transform.position;
        Gizmos.DrawWireCube(center, hitBox != null ? hitBox.BoxSize : Vector3.zero);
    }
}
