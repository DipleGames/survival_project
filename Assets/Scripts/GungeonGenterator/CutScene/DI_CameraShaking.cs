using System.Collections;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DI_CameraShaking",
    menuName = "Dungeon/Dungeon Intro Event/Camera Shaking"
)]
public class DI_CameraShaking : DungeonIntroEvent
{
    [Header("Camera Shaking Settings")]
    [SerializeField] private float strength = 2f;
    [SerializeField] private float duration = 0.5f;

    public override IEnumerator Execute()
    {
        yield return DungeonEffectManager.Instance.CameraShake(strength, duration);
    }
}