using Cinemachine;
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

        //카메라 추적 대상 설정
        switch (target)
        {
            case CameraTarget.Player:
                cameraTarget = DungeonManager.Instance.Player;
                break;

            case CameraTarget.Boss:
                cameraTarget = DungeonManager.Instance.GetBoss();
                break;
        }

        //카메라 추적 대상 변경
        yield return CameraToTarget(cameraTarget, duration);
    }

    //카메라 추적 대상 변경
    public static IEnumerator CameraToTarget(GameObject target, float duration = 0.5f)
    {
        if (target == null) yield break;

        CameraFollow camFollow = Object.FindObjectOfType<CameraFollow>();
        if (camFollow == null) yield break;

        CinemachineVirtualCamera vcam = camFollow.GetComponent<CinemachineVirtualCamera>();
        if (vcam == null) yield break;

        //카메라 추적 대상 설정
        vcam.Follow = target.transform;
        vcam.LookAt = target.transform;

        //카메라 연출 대기
        yield return new WaitForSeconds(duration);
    }
}