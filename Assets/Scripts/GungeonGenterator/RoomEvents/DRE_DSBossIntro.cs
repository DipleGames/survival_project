using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DRE_BossIntro",
    menuName = "Dungeon/Dungeon Room Event/Preset/Sample Boss Intro"
)]
public class DRE_DSBossIntro : DungeonRoomEvents
{
    public override IEnumerator Execute()
    {
        GameObject boss = GameObject.FindGameObjectWithTag("Boss");
        Debug.Log($"[BossIntro] Boss 검색 결과: {boss}");

        Player player = GameManager.Instance.Player;
        DungeonEffectManager effect = DungeonEffectManager.Instance;


        if (boss == null || player == null || effect == null)
        {
            if (boss == null) Debug.LogWarning("Boss not found in the scene.");
            if (player == null) Debug.LogWarning("Player not found in the scene.");
            if (effect == null) Debug.LogWarning("DungeonEffectManager not found in the scene.");
            yield break;
        }
           

        DungeonManager.Instance.PauseAllEntity(true);

        // 보스 카메라 연출
        yield return effect.CameraToTarget(boss);

        // 레터박스 등장
        yield return effect.DisplayLetterBox(true, 2f);

        // 기존 보스 공격 연출
        yield return DisplayBossAttack(boss, effect);

        // 플레이어에게 카메라 복귀
        yield return effect.CameraToTarget(player.gameObject);

        // 레터박스 퇴장
        yield return effect.DisplayLetterBox(false, 2f);

        yield break;
    }

    private IEnumerator DisplayBossAttack(GameObject boss,DungeonEffectManager effect)
    {
        Animator animator = boss.GetComponentInChildren<Animator>();
        if (animator == null) yield break;

        animator.Play("SlamAttack", 0, 0f);
        animator.Update(0f);

        float duration = animator.GetCurrentAnimatorStateInfo(0).length;
        float impactTime = Mathf.Min(0.2f, duration);

        yield return new WaitForSeconds(impactTime);

        // 흔들림과 남은 애니메이션을 동시에 진행
        effect.StartCoroutine(effect.CameraShake(2f, 0.5f));

        yield return new WaitForSeconds(Mathf.Max(0f, duration - impactTime));

        yield break;
    }
}
