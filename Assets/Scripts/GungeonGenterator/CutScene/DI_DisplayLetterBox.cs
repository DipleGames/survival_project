using System.Collections;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DI_DisplayLetterBox",
    menuName = "Dungeon/Dungeon Intro Event/Display LetterBox"
)]
public class DI_DisplayLetterBox : DungeonIntroEvent
{
    [Header("LetterBox Settings")]
    [SerializeField] private bool display = true;
    [SerializeField] private float duration = 0.5f;

    public override IEnumerator Execute()
    {
        yield return DungeonEffectManager.Instance.DisplayLetterBox(display, duration);
    }
}
