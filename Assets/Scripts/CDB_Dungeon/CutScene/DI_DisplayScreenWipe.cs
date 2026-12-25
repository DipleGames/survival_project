using System.Collections;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DI_DisplayScreenWipe",
    menuName = "Dungeon/Dungeon Intro Event/Display ScreenWipe"
)]
public class DI_DisplayScreenWipe : DungeonIntroEvent
{
    [Header("ScreenWipe Settings")]
    [SerializeField] private bool cover = true;
    [SerializeField] private float duration = 1.5f;

    public override IEnumerator Execute()
    {
        yield return DungeonUIManager.Instance.DisplayScreenWipeCoroutine(cover, duration);
    }
}