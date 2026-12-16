using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyBrain), typeof(EnemyMotor))]
public sealed class StunTask : EnemyTask, IStunnable
{
    [SerializeField] private float stunDuration = 2f;
    [SerializeField] private Color stunColor = Color.yellow;

    private EnemyBase owner;
    private EnemyBrain brain;
    private bool requested;
    private Color previousColor;
    public bool IsStunned { get; private set; }

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        brain = GetComponent<EnemyBrain>();
    }

    // 외부 기절 이벤트에서만 실행한다. 기절은 일반 피해 무적을 우회한다.
    public bool TryStun()
    {
        if (!isActiveAndEnabled || !brain.isActiveAndEnabled || owner.IsDead || IsStunned || requested)
            return false;
        requested = true;
        try
        {
            return brain.TryInterrupt(this, true);
        }
        finally
        {
            requested = false;
        }
    }

    public override bool CanRun() => requested && isActiveAndEnabled && owner.isActiveAndEnabled && !owner.IsDead && !IsStunned;

    public override bool TryBegin()
    {
        if (!CanRun()) return false;
        owner.Motor.ClearMoveRequest();
        IsStunned = true;
        previousColor = owner.childSpriteRenderer != null ? owner.childSpriteRenderer.color : owner.OriginalColor;
        if (owner.childSpriteRenderer != null) owner.childSpriteRenderer.color = stunColor;
        return true;
    }

    public override IEnumerator Execute()
    {
        yield return new WaitForSeconds(stunDuration);
        Finish();
    }

    public override void Cancel() => Finish();

    private void Finish()
    {
        if (!IsStunned) return;
        IsStunned = false;
        owner.Motor.ClearMoveRequest();
        if (owner.childSpriteRenderer != null) owner.childSpriteRenderer.color = owner.IsDead ? owner.OriginalColor : previousColor;
    }
}
