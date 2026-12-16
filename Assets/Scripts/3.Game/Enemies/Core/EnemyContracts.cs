using UnityEngine;

/// <summary>선택적으로 피격 회피를 제공하는 기능 계약.</summary>
public interface IDodgeable
{
    bool IsInvincible { get; }
    bool TryAvoidHit(Vector3 origin, bool canCancelMovement = false);
}

/// <summary>외부 이벤트로 기절을 요청할 수 있는 기능 계약.</summary>
public interface IStunnable
{
    bool TryStun();
}

/// <summary>일반 체력 적용 전에 특수 피해를 소비하는 선택적 계약.</summary>
public interface IEnemyDamageHandler
{
    bool IsInvincible { get; }
    bool PreventsBehavior { get; }
    bool TryHandleDamage(float damage);
}
