using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class ContactAttackTask : EnemyTask
{
    private EnemyBase owner;
    private EnemyMotor motor;
    [SerializeField] private TargetInRangeDecorator attackRange;

    public void SetAttackRange(TargetInRangeDecorator value) => attackRange = value;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        motor = GetComponent<EnemyMotor>();
    }

    public override bool CanRun()
    {
        return owner != null && owner.HasTarget &&
            motor != null && motor.isActiveAndEnabled && !motor.IsBusy;
    }

    // 사거리 진입당 한 번 실행하고, 이탈할 때까지 Brain 슬롯을 유지한다.
    public override IEnumerator Execute()
    {
        Debug.Log("[방패 몹] 근접 공격 중...");
        while (!owner.IsDead && owner.HasTarget && attackRange != null && attackRange.IsTargetInRange(owner))
            yield return null;
    }
}
