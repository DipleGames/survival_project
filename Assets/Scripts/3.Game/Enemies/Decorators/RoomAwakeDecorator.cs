using UnityEngine;

// 방 진입 감지 Module이 깨어난 뒤에만 Node를 선택한다.
[RequireComponent(typeof(RockSlimeRoomGate))]
public sealed class RoomAwakeDecorator : EnemyDecorator
{
    private RockSlimeRoomGate gate;

    private void Awake() => gate = GetComponent<RockSlimeRoomGate>();

    public override bool IsMet() => gate != null && gate.IsAwake;
}
