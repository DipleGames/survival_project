using UnityEngine;

public static class EnemySelector
{
    // 앞에서부터 조건을 충족하는 첫 Node를 고른다.
    public static bool TrySelect(EnemyNode[] nodes, GameObject owner, out EnemyNode selected)
    {
        if (nodes != null)
        {
            foreach (EnemyNode node in nodes)
            {
                if (node == null || !node.CanRun(owner)) continue;
                selected = node;
                return true;
            }
        }

        selected = null;
        return false;
    }
}
