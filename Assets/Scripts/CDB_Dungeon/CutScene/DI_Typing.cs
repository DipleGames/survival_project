using System.Collections;
using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DI_Typing",
    menuName = "Dungeon/Dungeon Intro Event/Typing"
)]
public class DI_Typing : DungeonIntroEvent
{
    DungeonUIManager Manager;

    [Header("Dialog Settings")]
    [SerializeField] private DungeonDialog dialog;
    [SerializeField] private float typingSpeed = 0.05f;

    public override IEnumerator Execute()
    {
        Manager = DungeonUIManager.Instance;
        yield return DisplayDialog(dialog, typingSpeed);
    }

    //대사 순차 출력
    public IEnumerator DisplayDialog(DungeonDialog dialog, float typingSpeed)
    {
        GameObject dialogUI = Manager.GetDialog().gameObject;
        TextMeshProUGUI speakerText = Manager.GetSpeakerText();
        TextMeshProUGUI scriptText = Manager.GetScriptText();

        //대사 UI 활성화
        Manager.DisplayDialog(true);

        foreach (DungeonScript data in dialog.dialog)
        {
            //화자 설정
            speakerText.text = data.Speaker;

            //대사 타이핑 연출
            yield return Typing(scriptText, data.Script, typingSpeed);

            //다음 대사 입력 대기
            yield return new WaitUntil(IsDialogClicked);
        }

        //대사 UI 비활성화
        Manager.DisplayDialog(false);
    }

    //한 글자씩 대사 출력
    private IEnumerator Typing(TextMeshProUGUI text, string script, float typingSpeed)
    {
        //전체 문장 설정 및 글자 숨김
        text.text = script;
        text.maxVisibleCharacters = 0;
        text.ForceMeshUpdate();

        int totalCount = text.textInfo.characterCount;
        float timer = 0f;

        for (int i = 0; i < totalCount; i++)
        {
            //글자 출력
            text.maxVisibleCharacters = i + 1;
            if (i == totalCount - 1) break;

            //다음 글자 출력 대기
            while (timer < typingSpeed)
            {
                yield return null;
                //클릭 시 전체 문장 즉시 출력
                if (IsDialogClicked())
                {
                    text.maxVisibleCharacters = totalCount;

                    //동일 클릭으로 다음 대사까지 넘어가는 것 방지
                    yield return null;
                    yield break;
                }
                timer += Time.unscaledDeltaTime;
            }
            timer -= typingSpeed;
        }
    }

    //대사 진행 입력 확인
    private bool IsDialogClicked() { return Input.GetMouseButtonDown(0); }
}