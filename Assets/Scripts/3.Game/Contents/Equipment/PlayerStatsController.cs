using System.Collections;
using UnityEngine;

// 스탯 조회와 이벤트 구독 담당
public class PlayerStatsController : MonoBehaviour
{
    private PlayerStatsView view;
    private PlayerStatus status;
    private Coroutine connectCoroutine;

    private void Awake()
    {
        view = GetComponent<PlayerStatsView>();
    }

    private void OnEnable()
    {
        connectCoroutine = StartCoroutine(ConnectPlayer());
    }

    private IEnumerator ConnectPlayer()
    {
        Player player = FindObjectOfType<Player>();

        while (player == null || player.Status == null)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            player = FindObjectOfType<Player>();
        }

        status = player.Status;
        status.OnStatsChanged += RefreshUI;
        RefreshUI();
    }

    private void RefreshUI()
    {
        view.Render(status.Stat);
    }

    private void OnDisable()
    {
        if (connectCoroutine != null)
        {
            StopCoroutine(connectCoroutine);
            connectCoroutine = null;
        }

        if (status != null)
        {
            status.OnStatsChanged -= RefreshUI;
            status = null;
        }
    }
}