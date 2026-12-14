using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class DungeonDestroyNotifier : MonoBehaviour
{
    public event Action OnDestroyed;

    private bool isRegistered;

    public void Register(Action callback)
    {
        OnDestroyed += callback;
        isRegistered = true;
    }

    private void OnDestroy()
    {
        // 스폰 후 등록된 몬스터만 알림
        if (!isRegistered) return;

        OnDestroyed?.Invoke();
    }
}
