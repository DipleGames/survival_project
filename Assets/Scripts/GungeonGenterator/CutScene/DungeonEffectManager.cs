using Cinemachine;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DungeonEffectManager : MonoBehaviour
{
    public static DungeonEffectManager Instance { get; private set; }
    public static bool coverScreen { get; private set; } = false;

    [Header("GameSceneUI")]
    [SerializeField] private GameObject GameSceneUI;

    public void DisplayGameSceneUI(bool display)
    {
        if (GameSceneUI == null) GameSceneUI = GameObject.Find("GameSceneUI");
        if (GameSceneUI == null) return;

        GameSceneUI.SetActive(display);
    }

    [Header("LetterBox")]
    [SerializeField] private GameObject LetterboxCanvas;
    [SerializeField] private RectTransform TopLetterbox;
    [SerializeField] private RectTransform BottomLetterbox;

    public IEnumerator DisplayLetterBox(bool display, float duration = 0.5f)
    {
        if (LetterboxCanvas == null || TopLetterbox == null || BottomLetterbox == null) yield break;
        
        if (display)
        {
            coverScreen = true;
            DisplayGameSceneUI(false);
            LetterboxCanvas.SetActive(true);
            TopLetterbox.anchoredPosition = new Vector3(0f, 500f, 0f);
            BottomLetterbox.anchoredPosition = new Vector3(0f, -500f, 0f);
        }
        else
        {
            TopLetterbox.anchoredPosition = new Vector3(0f, 256f, 0f);
            BottomLetterbox.anchoredPosition = new Vector3(0f, -256f, 0f);
        }

        //화면에서 이동
        Sequence sequence = DOTween.Sequence();
        sequence.Join(TopLetterbox.DOAnchorPosY(display ? 256f : 500f, duration));
        sequence.Join(BottomLetterbox.DOAnchorPosY(display ? -256f : -500f, duration));

        //두 레터박스의 이동이 끝날 때까지 대기
        yield return sequence.WaitForCompletion();

        if (!display) 
        { 
            LetterboxCanvas.SetActive(display);
            DisplayGameSceneUI(true);
            coverScreen = false;
        }

        yield break;
    }

    [Header("ScreenWipe")]
    [SerializeField] private GameObject ScreenWipeCanvas;
    [SerializeField] private RectTransform WipeBox;

    public IEnumerator ScreenWipe(bool cover, float duration = 0.5f)
    {
        if(ScreenWipeCanvas == null || WipeBox == null) yield break;
        if(cover)
        {
            coverScreen = true;
            DisplayGameSceneUI(false);
            ScreenWipeCanvas.SetActive(true);
            WipeBox.anchoredPosition = new Vector3(0f, 900f, 0f);
        }
        else
        {
            WipeBox.anchoredPosition = new Vector3(0f, 0f, 0f);
        }

        //화면에서 이동
        Sequence sequence = DOTween.Sequence();
        sequence.Join(WipeBox.DOAnchorPosY(cover ? 0f : -900f, duration));

        //두 레터박스의 이동이 끝날 때까지 대기
        yield return sequence.WaitForCompletion();

        if (!cover) 
        { 
            ScreenWipeCanvas.SetActive(false);
            DisplayGameSceneUI(true);
            coverScreen = false;
        }

        yield break;
    }

    public IEnumerator CameraToTarget(GameObject target, float duration = 0.5f)
    {
        if(target == null) yield break;

        CameraFollow camFollow = GameObject.FindObjectOfType<CameraFollow>();
        if(camFollow == null) yield break;
        
        CinemachineVirtualCamera vcam = camFollow.GetComponent<CinemachineVirtualCamera>();
        if (vcam == null) yield break;

        vcam.Follow = target.transform;
        vcam.LookAt = target.transform;

        yield return new WaitForSeconds(duration);
        yield break;
    }

    //카메라 흔들기
    private bool isShaking = false;

    public IEnumerator CameraShake(float strength = 2f, float duration = 0.5f)
    {
        if (isShaking) yield break;

        CameraFollow camFollow = GameObject.FindObjectOfType<CameraFollow>();
        if (camFollow == null)
        {
            Debug.LogWarning("[CameraShake] CameraFollow 없음");
            yield break;
        }

        CinemachineVirtualCamera vcam = camFollow.GetComponent<CinemachineVirtualCamera>();
        if (vcam == null)
        {
            Debug.LogWarning("[CameraShake] VirtualCamera 없음");
            yield break;
        }

        var noise = vcam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        if (noise == null)
        {
            Debug.LogWarning("[CameraShake] Perlin Noise 없음");
            yield break;
        }
        Debug.Log($"[CameraShake] 실행! Profile={noise.m_NoiseProfile}, Strength={strength}");

        isShaking = true;

        // 기존 흔들림 세기 저장
        float originalAmplitude = noise.m_AmplitudeGain;
        noise.m_AmplitudeGain = strength;

        // 흔들림 시작
        yield return new WaitForSeconds(duration);

        // 기존 세기로 복구
        noise.m_AmplitudeGain = originalAmplitude;

        isShaking = false;
        yield break;
    }

    private void Awake()
    {
        if (Instance == null){ Instance = this; }
        else Destroy(gameObject);
    }
    public void OnEnable()
    {
        if(LetterboxCanvas != null) LetterboxCanvas.SetActive(false);
        if(ScreenWipeCanvas != null) ScreenWipeCanvas.SetActive(false);
    }
    private void OnDestroy() { if (Instance == this) Clear(); }
    private void Clear(){ Instance = null; }

}
