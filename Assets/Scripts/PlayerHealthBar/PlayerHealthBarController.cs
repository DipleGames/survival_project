using System.Collections;
using UnityEngine;

public class PlayerHealthBarController : MonoBehaviour
{
    [SerializeField] private PlayerHealthBarView view;

    private Player player;
    private Coroutine connectCoroutine;

    private void OnEnable()
    {
        if (view == null)
        {
            Debug.LogError("HP View가 연결되지 않았습니다.", this);
            return;
        }

        connectCoroutine = StartCoroutine(ConnectPlayer());
    }

    // 플레이어 초기화를 기다린 뒤 View에 Model 연결
    private IEnumerator ConnectPlayer()
    {
        player = FindObjectOfType<Player>();

        while (player == null || player.Health == null)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            player = FindObjectOfType<Player>();
        }

        view.Bind(player.Health);
    }

    private void OnDisable()
    {
        if (connectCoroutine != null)
        {
            StopCoroutine(connectCoroutine);
            connectCoroutine = null;
        }

        if (view != null)
            view.Unbind();

        player = null;
    }

#if UNITY_EDITOR
    // 에디터 테스트 입력
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
            TestDamage();
    }

    [ContextMenu("Test/HP 30 감소")]
    private void TestDamage()
    {
        if (player != null && player.Health != null)
            player.Health.TakeDamage(30f);
    }

    [ContextMenu("Test/HP 20 회복")]
    private void TestHeal()
    {
        if (player != null && player.Health != null)
            player.Health.Heal(20f);
    }
#endif
}