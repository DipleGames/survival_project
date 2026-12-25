using Cinemachine;
using DG.Tweening;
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
        yield return CameraShake(strength, duration);
    }

    //카메라 흔들기
    public static IEnumerator CameraShake(float strength, float duration)
    {
        CameraFollow camFollow = Object.FindObjectOfType<CameraFollow>();
        if (camFollow == null) yield break;

        CinemachineVirtualCamera vcam = camFollow.GetComponent<CinemachineVirtualCamera>();

        if (vcam == null) yield break;

        var noise = vcam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        if (noise == null) yield break;

        //중복 흔들림 방지
        if (DOTween.IsTweening(noise)) yield break;

        //기존 흔들림 세기 저장
        float originalAmplitude = noise.m_AmplitudeGain;

        //흔들림 시작
        noise.m_AmplitudeGain = strength;

        //지속 시간 종료 또는 연출 제거 시 흔들림 복구
        Tween shakeTween = DOVirtual.DelayedCall(duration, ResetCameraShake, false)
            .SetId(noise)
            .SetLink(vcam.gameObject)
            .OnKill(ResetCameraShake);

        yield return shakeTween.WaitForCompletion();

        void ResetCameraShake()
        {
            if (noise != null) noise.m_AmplitudeGain = originalAmplitude;
        }
    }
}