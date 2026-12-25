using System;
using System.Collections.Generic;
using UnityEngine;

//던전 내 엔티티 행동 제어
public class DungeonEntityController
{
    //생존 몬스터 관리
    private readonly List<GameObject> MonsterList = new();
    private readonly List<GameObject> BossList = new();

    //모든 몬스터 전멸 이벤트
    public event Action OnAllMonsterDied;

    //생존 몬스터 존재 여부
    public bool HasAliveMonster => MonsterList.Count > 0 || BossList.Count > 0;

    //현재 생존 중인 보스 조회
    public GameObject GetBoss()
    {
        if (BossList.Count == 0) return null;
        return BossList[0];
    }

    //모든 엔티티 행동 제어
    public void ActiveAllEntity(GameObject player, bool active)
    {
        ActivePlayer(player, active);
        ActivateAllMonsters(active);
    }

    //플레이어 행동 제어
    public void ActivePlayer(GameObject player, bool active)
    {
        if (player == null) return;

        if (player.TryGetComponent<PlayerMove>(out var move)) move.MovementLocked = !active;
        if (player.TryGetComponent<PlayerCombatController>(out var combat)) combat.isCombatMode = active;
    }

    //개별 몬스터 행동 제어
    private void ActiveMonster(GameObject monster, bool active)
    {
        if (monster == null) return;

        //현재 몬스터 시스템
        if (monster.TryGetComponent<EnemyBase>(out var enemy))
        { enemy.enabled = active; return; }

        //프로토타입 보스 호환
        if (monster.TryGetComponent<BossController>(out var controller)) controller.enabled = active;
        if (monster.TryGetComponent<BossMovement>(out var movement))
        {
            if (active) movement.ResumeMovement();
            else movement.StopMovement();
        }
    }

    //모든 몬스터 행동 제어
    public void ActivateAllMonsters(bool active)
    {
        foreach (var monster in MonsterList) ActiveMonster(monster, active);
        foreach (var boss in BossList) ActiveMonster(boss, active);
    }

    //생성된 몬스터 등록 및 사망 이벤트 구독
    public void RegisterMonster(GameObject spawned, bool isBoss)
    {
        if (spawned == null) return;

        //생성 직후 몬스터 행동 정지
        ActiveMonster(spawned, false);

        //몬스터 리스트 등록
        if (isBoss)
        {
            spawned.tag = "Boss";
            BossList.Add(spawned);
        }
        else
        {
            MonsterList.Add(spawned);
        }

        //몬스터 사망 이벤트 구독
        if (spawned.TryGetComponent<EnemyBase>(out var enemy))
        {
            enemy.OnEnemyDied += () => OnMonsterDied(spawned, isBoss);
        }
        else
        {
            //EnemyBase를 상속하지 않은 프로토타입 몬스터 파괴 감지
            DungeonDestroyNotifier notifier = spawned.AddComponent<DungeonDestroyNotifier>();
            notifier.Register(() => OnMonsterDied(spawned, isBoss));
        }
    }

    //몬스터 사망 시 리스트에서 제거
    private void OnMonsterDied(GameObject spawned, bool isBoss)
    {
        bool removed = isBoss ? BossList.Remove(spawned) : MonsterList.Remove(spawned);

        //이미 제거된 몬스터라면 종료
        if (!removed) return;

        //모든 몬스터 전멸 확인
        if (!HasAliveMonster) OnAllMonsterDied?.Invoke();
    }


    //엔티티 데이터 초기화
    public void Clear()
    {
        MonsterList.Clear();
        BossList.Clear();

        OnAllMonsterDied = null;
    }
}