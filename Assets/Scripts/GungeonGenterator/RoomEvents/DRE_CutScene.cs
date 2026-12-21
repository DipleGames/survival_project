using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DRE_CutScene",
    menuName = "Dungeon/Dungeon Room Event/Cut Scene"
)]
public class DRE_CutScene : DungeonRoomEvents
{
    [Header("CutScene Settings")]
    [SerializeField] private bool hideUI = true;

    [Header("Effects Sequences")]
    public List<DungeonIntroEvent> Effects = new();

    public override IEnumerator Execute()
    {
        DungeonEffectManager manager = DungeonEffectManager.Instance;

        //컷씬 시작 시 UI 숨김
        if (hideUI) manager.HideCutSceneUI(true);

        foreach (var effect in Effects)
        {
            yield return effect.Execute();
        }

        //컷씬 종료 시 UI 복원
        if (hideUI) manager.HideCutSceneUI(false);
    }
}
