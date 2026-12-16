using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class DungeonMonsterSpawn : MonoBehaviour
{
    //몬스터 스폰 영역을 위한 콜라이더
    private Collider spawnCollider;
    //몬스터가 모두 제거되었는지 확인하기 위한 코루틴
    private Coroutine CompleteRoomCheckCoroutine;

    public void Awake() { spawnCollider = GetComponent<Collider>(); }

    public void UpdateMonsterSpawner(RoomType roomType, DRE_SpawnMonster spawnData, bool isBoss = false)
    {
        RoomTypeSettings setting = DungeonManager.Instance.GetDungeonSetting(roomType);
        if (setting == null) return;

        //몬스터 생성
        SpawnMonsters(spawnData, isBoss);
    }

    private void CreateMonster(GameObject prefab, bool isBoss = false, bool RandomPos = true, Quaternion? rotation = null)
    {
        if(prefab == null) return;

        Bounds bounds = spawnCollider.bounds;
        Vector3 spawnPos;
        
        if (RandomPos) 
        {
            float x = Random.Range(bounds.min.x, bounds.max.x);
            float z = Random.Range(bounds.min.z, bounds.max.z);
            
            spawnPos = new Vector3(x, 0f, z);
        }
        else
        {
            spawnPos = bounds.center;
            spawnPos.y = 0f;
        }

        Quaternion rot = rotation ?? Quaternion.Euler(90f, 0f, 0f);

        GameObject spawned = Instantiate(
                prefab,
                spawnPos,
                rot,
                transform
            );

        // 보스라면 Boss 태그 지정
        if (isBoss)
        {
            spawned.tag = "Boss";
            //DungeonManager.Instance.progress.ActiveBoss(false, spawned);
        }
        //else { DungeonManager.Instance.progress.ActiveEnemies(false, spawned); }

        //생성된 몬스터의 사망 이벤트 구독
        if (spawned.TryGetComponent<EnemyBase>(out var enemy))
        {
            enemy.OnEnemyDied += DungeonManager.Instance.IsRemainMonster;
        }
        else
        {
            //[버그 방지] : EnemyBase를 상속하지 않은 몬스터는 파괴 감지 컴포넌트 추가
            DungeonDestroyNotifier notifier = spawned.AddComponent<DungeonDestroyNotifier>();
            notifier.Register(DungeonManager.Instance.IsRemainMonster);
        }
    }

    public void SpawnMonsters(DRE_SpawnMonster setting, bool isBoss = false)
    {
        if (setting == null || spawnCollider == null) return;

        int mobCount = 0;

        // 고정 출현 몬스터 먼저 생성
        foreach (var mob in setting.MonsterSpawnList)
        {
            if (mob == null || mob.MonsterPrefab == null) continue;

            int fixedCount = mob.FixedSpawnCount;

            for (int i = 0; i < fixedCount; i++)
            {
                CreateMonster(mob.MonsterPrefab, isBoss, !isBoss);
                mobCount++;
            }
        }

        // 전체 몬스터 목표 수 결정
        int min = setting.MonsterCountMin;
        int max = Mathf.Max(min, setting.MonsterCountMax);
        int monsterCount = Random.Range(min, max + 1);

        if (mobCount >= monsterCount) return;

        // 부족한 수량만큼 가중치 추첨
        for (int i = mobCount; i < monsterCount; i++)
        {
            GameObject prefab = GetRandomMonsterPrefab(setting);
            if (prefab == null) continue;

            CreateMonster(prefab, isBoss, !isBoss);
        }
    }

    private GameObject GetRandomMonsterPrefab(DRE_SpawnMonster setting)
    {
        int totalWeight = 0;

        foreach (var data in setting.MonsterSpawnList)
        {
            if (data == null || data.MonsterPrefab == null) continue;

            totalWeight += Mathf.Max(0, data.SpawnWeight);
        }

        if (totalWeight <= 0) return null;

        int index = Random.Range(0, totalWeight);

        foreach (var data in setting.MonsterSpawnList)
        {
            if (data == null || data.MonsterPrefab == null) continue;

            int weight = Mathf.Max(0, data.SpawnWeight);

            if (index < weight)
                return data.MonsterPrefab;

            index -= weight;
        }

        return null;
    }
}