using System.Collections;
using UnityEngine;

// 방 진입 후에만 이동하는 암석 슬라임 전용 추격 행동.
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyBase), typeof(EnemyMotor))]
public sealed class RockSlimeChaseTask : EnemyTask
{
    private const float FacingDeadZone = 0.1f;
    private EnemyBase owner;
    private RockSlimeRoomGate gate;

    private void Awake()
    {
        owner = GetComponent<EnemyBase>();
        gate = GetComponent<RockSlimeRoomGate>();
    }

    public override bool CanRun() => owner != null && !owner.IsDead && owner.HasTarget &&
        gate != null && gate.IsAwake && owner.Motor != null && !owner.Motor.IsBusy;

    public override IEnumerator Execute()
    {
        try
        {
            while (CanRun())
            {
                Vector3 offset = owner.GetPlayerOffset();
                Vector3 direction = offset.normalized;
                owner.Motor.Move(direction, owner.moveSpeed);
                // 플레이어와 겹칠 때 작은 좌우 위치 변화로 방향이 번갈아 바뀌지 않게 한다.
                if (Mathf.Abs(offset.x) > FacingDeadZone)
                    owner.UpdateFacingDirection(owner.childSpriteRenderer);
                yield return null;
            }
        }
        finally { if (owner != null && owner.Motor != null) owner.Motor.ClearMoveRequest(); }
    }

    public override void Cancel()
    {
        if (owner != null && owner.Motor != null) owner.Motor.ClearMoveRequest();
    }
}
