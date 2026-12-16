using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// UI 표시만 담당
[Serializable]
public class StatRow
{
    public StatType type;
    public TMP_Text valueText;
}

public class PlayerStatsView : MonoBehaviour
{
    [SerializeField] private StatRow[] statRows;

    // 전달받은 최종 스탯을 UI에 반영
    public void Render(IReadOnlyDictionary<StatType, float> stats)
    {
        foreach (StatRow row in statRows)
        {
            float value = stats.TryGetValue(row.type, out float stat) ? stat : 0f;
            row.valueText.text = value.ToString("0.##");
        }
    }
}