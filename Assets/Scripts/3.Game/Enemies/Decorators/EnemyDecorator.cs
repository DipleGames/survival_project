using UnityEngine;

public abstract class EnemyDecorator : MonoBehaviour
{
    // 선택 시 반복 조회할 수 있으므로 상태 변경이나 확률 추첨을 하지 않는다.
    public abstract bool IsMet();
}
