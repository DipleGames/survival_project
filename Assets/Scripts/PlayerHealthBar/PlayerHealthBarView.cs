using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarView : MonoBehaviour
{
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpText;

    private PlayerHealth health;

    // 표시할 Model 연결
    public void Bind(PlayerHealth newHealth)
    {
        Unbind();
        health = newHealth;

        if (isActiveAndEnabled)
            Subscribe();
    }

    // Model 연결 해제
    public void Unbind()
    {
        Unsubscribe();
        health = null;
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (health == null)
            return;

        // 중복 구독 방지
        health.OnHealthChanged -= Render;
        health.OnHealthChanged += Render;

        // 연결·활성화 시 현재 체력 표시
        Render(health.CurrentHp, health.MaxHp);
    }

    private void Unsubscribe()
    {
        if (health != null)
            health.OnHealthChanged -= Render;
    }

    // Model의 변경 이벤트를 받아 화면 표시
    public void Render(float currentHp, float maxHp)
    {
        float ratio = maxHp > 0f
            ? Mathf.Clamp01(currentHp / maxHp)
            : 0f;

        hpSlider.value = ratio;

        if (hpText != null)
        {
            hpText.text =
                $"{Mathf.CeilToInt(currentHp)} / " +
                $"{Mathf.CeilToInt(maxHp)}";
        }
    }

    private void OnDestroy()
    {
        Unbind();
    }
}