using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 사망한 Enemy와 수명이 분리된 지연 폭발 실행기.
public sealed class RockSlimeBurstRuntime : MonoBehaviour
{
    private float delay, damage, lifetime, puddleDamage, interval, slow, afterExit;
    private Vector2 size;
    private LayerMask playerLayer;
    private Sprite sprite;
    private SpriteRenderer waitRenderer;
    private int sortingLayerId, sortingOrder;

    public void Initialize(float delaySeconds, float explosionDamage, Vector2 areaSize, float puddleSeconds,
        float contactDamage, float damageInterval, float slowMultiplier, float slowAfterExit,
        LayerMask targetLayer, Sprite waitVisual, Sprite puddleVisual,
        SpriteRenderer sourceRenderer, Color originalColor)
    {
        delay = delaySeconds; damage = explosionDamage; size = areaSize; lifetime = puddleSeconds;
        puddleDamage = contactDamage; interval = damageInterval; slow = slowMultiplier;
        afterExit = slowAfterExit; playerLayer = targetLayer; sprite = puddleVisual;

        // 원본 Sprite의 자세와 정렬을 복제해 사망 대기 화면이 튀지 않게 한다.
        if (sourceRenderer != null)
        {
            sortingLayerId = sourceRenderer.sortingLayerID;
            sortingOrder = sourceRenderer.sortingOrder;
            if (waitVisual != null)
            {
                GameObject display = new GameObject("Death_Wait");
                display.transform.SetParent(transform, false);
                display.transform.localPosition = sourceRenderer.transform.localPosition;
                display.transform.localRotation = sourceRenderer.transform.localRotation;
                display.transform.localScale = sourceRenderer.transform.localScale;
                waitRenderer = display.AddComponent<SpriteRenderer>();
                waitRenderer.sprite = waitVisual;
                waitRenderer.color = originalColor;
                waitRenderer.flipX = sourceRenderer.flipX;
                waitRenderer.sortingLayerID = sortingLayerId;
                waitRenderer.sortingOrder = sortingOrder;

                // 사망 대기 오브젝트도 원본 Controller의 Death_Wait 상태를 재생한다.
                Animator sourceAnimator = sourceRenderer.GetComponent<Animator>();
                if (sourceAnimator != null && sourceAnimator.runtimeAnimatorController != null)
                {
                    Animator waitAnimator = display.AddComponent<Animator>();
                    waitAnimator.runtimeAnimatorController = sourceAnimator.runtimeAnimatorController;
                    waitAnimator.Play("Death_Wait", 0, 0f);
                }
            }
        }
        StartCoroutine(ExplodeLater());
    }

    private IEnumerator ExplodeLater()
    {
        yield return new WaitForSeconds(delay);
        if (waitRenderer != null) waitRenderer.enabled = false;
        // 같은 Player의 여러 Collider가 범위에 있어도 폭발 피해는 한 번만 준다.
        HashSet<Player> damaged = new HashSet<Player>();
        Collider[] hits = Physics.OverlapBox(transform.position, new Vector3(size.x * 0.5f, 2f, size.y * 0.5f),
            Quaternion.identity, playerLayer, QueryTriggerInteraction.Collide);
        foreach (Collider hit in hits)
        {
            Player player = hit.GetComponentInParent<Player>();
            if (player == null || !damaged.Add(player) || player.Health == null || player.Health.CurrentHp <= 0f) continue;
            player.Health.TakeDamage(damage);
        }

        GameObject puddleObject = new GameObject("RockSlimePuddle");
        puddleObject.transform.position = transform.position;
        RockSlimePuddle puddle = puddleObject.AddComponent<RockSlimePuddle>();
        puddle.Initialize(size, lifetime, puddleDamage, interval, slow, afterExit,
            playerLayer, sprite);
        Destroy(gameObject);
    }
}
