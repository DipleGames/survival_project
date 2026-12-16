using System;
using UnityEngine;

[Serializable]
public sealed class EnemyNode
{
    [SerializeField] private EnemyTask task;
    [SerializeField] private EnemyDecorator[] decorators = Array.Empty<EnemyDecorator>();

    public EnemyTask Task => task;

    // 누락, 비활성, 다른 개체 참조는 이 Node만 선택 대상에서 제외한다.
    internal bool CanRun(GameObject owner)
    {
        if (!EnemyTask.IsAvailable(task, owner)) return false;
        if (decorators != null)
        {
            foreach (EnemyDecorator condition in decorators)
            {
                if (condition == null || !condition.isActiveAndEnabled ||
                    condition.gameObject != owner || !condition.IsMet()) return false;
            }
        }
        return task.CanRun();
    }
}
