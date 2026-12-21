using System.Collections;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DI_CameraTargeting",
    menuName = "Dungeon/Dungeon Intro Event/Camera Targeting"
)]
public class DI_CameraTargeting : DungeonIntroEvent
{
    public enum CameraTarget
    {
        Player,
        Boss
    }

    [Header("Camera Settings")]
    [SerializeField] private CameraTarget target;
    [SerializeField] private float duration = 0.5f;

    public override IEnumerator Execute()
    {
        GameObject cameraTarget = null;

        switch (target)
        {
            case CameraTarget.Player:
                cameraTarget = DungeonManager.Instance.Player;
                break;

            case CameraTarget.Boss:
                cameraTarget = DungeonManager.Instance.GetBoss();
                break;
        }

        yield return DungeonEffectManager.Instance.CameraToTarget(cameraTarget, duration);
    }
}
