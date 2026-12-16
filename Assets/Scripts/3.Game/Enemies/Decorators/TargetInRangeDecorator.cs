using UnityEngine;

public enum EnemyRangeSource
{
    AttackRange,
    Custom
}

[RequireComponent(typeof(EnemyBase))]
public sealed class TargetInRangeDecorator : EnemyDecorator
{
    [SerializeField] private EnemyRangeSource rangeSource = EnemyRangeSource.AttackRange;
    [SerializeField, Min(0f)] private float customRange;
    [SerializeField] private float padding;

    private EnemyBase owner;
    public float EffectiveRange => Mathf.Max(0f, (rangeSource == EnemyRangeSource.AttackRange && owner != null ? owner.attackRange : customRange) + padding);

    private void Awake() => owner = GetComponent<EnemyBase>();

    public override bool IsMet() => IsTargetInRange(owner);

    public bool IsTargetInRange(EnemyBase target)
    {
        if (target == null || !target.HasTarget) return false;
        float range = EffectiveRange;
        return target.GetPlayerOffset().sqrMagnitude <= range * range;
    }

    public void Configure(EnemyRangeSource source, float range, float rangePadding = 0f)
    {
        rangeSource = source;
        customRange = Mathf.Max(0f, range);
        padding = rangePadding;
    }
}
