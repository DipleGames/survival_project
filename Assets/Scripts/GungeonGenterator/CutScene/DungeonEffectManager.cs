using Cinemachine;
using DG.Tweening;
using System.Collections;
using UnityEngine;

public class DungeonEffectManager : MonoBehaviour
{
    public static DungeonEffectManager Instance { get; private set; }
    
    //화면 연출 상태
    private bool isLetterBox = false;
    private bool isScreenWipe = false;
    private bool isCutScene;

    //화면을 가리는 연출 존재 여부
    public static bool coverScreen
    {
        get { return Instance != null && (Instance.isLetterBox || Instance.isScreenWipe); }
    }

    //화면 연출 상태 및 UI 갱신
    private void SetCoverState(ref bool state, bool active)
    {
        if (state == active) return;

        state = active;

        DungeonUIManager.Instance.HideAllUI(isLetterBox || isScreenWipe || isCutScene);
    }

    //컷씬 UI 숨김 및 복원
    public void HideCutSceneUI(bool hide){ SetCoverState(ref isCutScene, hide); }

    [Header("LetterBox")]
    [SerializeField] private GameObject LetterboxCanvas;
    [SerializeField] private RectTransform TopLetterbox;
    [SerializeField] private RectTransform BottomLetterbox;

    public IEnumerator DisplayLetterBox(bool display, float duration)
    {
        if (LetterboxCanvas == null || TopLetterbox == null || BottomLetterbox == null)
            yield break;

        if (display)
        {
            //레터박스 활성화
            SetCoverState(ref isLetterBox, true);

            LetterboxCanvas.SetActive(true);
            TopLetterbox.anchoredPosition = new Vector3(0f, 500f, 0f);
            BottomLetterbox.anchoredPosition = new Vector3(0f, -500f, 0f);
        }
        else
        {
            TopLetterbox.anchoredPosition = new Vector3(0f, 256f, 0f);
            BottomLetterbox.anchoredPosition = new Vector3(0f, -256f, 0f);
        }

        //레터박스 이동
        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(LetterboxCanvas);

        sequence.Join(TopLetterbox.DOAnchorPosY(display ? 256f : 500f, duration));
        sequence.Join(BottomLetterbox.DOAnchorPosY(display ? -256f : -500f, duration));

        //레터박스 이동 완료 대기
        yield return sequence.WaitForCompletion();

        if (!display)
        {
            //레터박스 비활성화
            LetterboxCanvas.SetActive(false);
            SetCoverState(ref isLetterBox, false);
        }
    }

    [Header("ScreenWipe")]
    [SerializeField] private GameObject ScreenWipeCanvas;
    [SerializeField] private RectTransform WipeBox;

    public IEnumerator ScreenWipe(bool cover, float duration = 1.5f)
    {
        if (ScreenWipeCanvas == null || WipeBox == null) yield break;

        if (cover)
        {
            //화면 전환 활성화
            SetCoverState(ref isScreenWipe, true);

            ScreenWipeCanvas.SetActive(true);
            WipeBox.anchoredPosition = new Vector3(0f, 900f, 0f);
        }
        else
        {
            WipeBox.anchoredPosition = Vector3.zero;
        }

        //화면 전환 이동
        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(ScreenWipeCanvas);

        sequence.Join(WipeBox.DOAnchorPosY(cover ? 0f : -900f, duration));

        //화면 전환 완료 대기
        yield return sequence.WaitForCompletion();

        if (!cover)
        {
            //화면 전환 비활성화
            ScreenWipeCanvas.SetActive(false);
            SetCoverState(ref isScreenWipe, false);
        }
    }

    public void HideScreen(bool hide)
    {
        if (ScreenWipeCanvas == null || WipeBox == null) return;

        SetCoverState(ref isScreenWipe, hide);

        ScreenWipeCanvas.SetActive(hide);
        WipeBox.anchoredPosition = Vector3.zero;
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
    private CinemachineBasicMultiChannelPerlin shakeNoise;
    private float originalAmplitude;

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

        //기존 흔들림 세기 저장
        shakeNoise = noise;
        originalAmplitude = shakeNoise.m_AmplitudeGain;

        shakeNoise.m_AmplitudeGain = strength;

        //흔들림 시작
        yield return new WaitForSeconds(duration);

        //흔들림 복구
        ResetCameraShake();

        yield break;
    }

    private void ResetCameraShake()
    {
        if (shakeNoise != null){ shakeNoise.m_AmplitudeGain = originalAmplitude; }

        shakeNoise = null;
        isShaking = false;
    }

    private void Awake()
    {
        if (Instance == null){ Instance = this; }
        else Destroy(gameObject);
    }
    public void OnEnable()
    {
        if (Instance != this) return;

        if (LetterboxCanvas != null) LetterboxCanvas.SetActive(false);
        if (ScreenWipeCanvas != null) ScreenWipeCanvas.SetActive(false);

        //화면 연출 상태 초기화
        SetCoverState(ref isLetterBox, false);
        SetCoverState(ref isScreenWipe, false);
        SetCoverState(ref isCutScene, false);
    }
    private void OnDestroy() { if (Instance == this) Clear(); }
    private void Clear()
    {
        //카메라 흔들림 복구
        ResetCameraShake();

        //화면 연출 상태 초기화
        isLetterBox = false;
        isScreenWipe = false;
        isCutScene = false;

        Instance = null;
    }

}
