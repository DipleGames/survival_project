using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class DungeonMonsterSpawn : MonoBehaviour
{
    //몬스터 스폰 영역
    private Collider spawnCollider;
    public void Awake() { spawnCollider = GetComponent<Collider>(); }

    //몬스터 생성 이벤트
    public event Action<GameObject, bool> OnMonsterSpawned;

    //몬스터 생성 함수
    public void SpawnMonsters(DRE_SpawnMonster setting, bool isBoss = false)
    {
        if (setting == null || spawnCollider == null) return;

        //고정 출현 몬스터 수량
        int fixedCount = 0;
        //고정 출현 몬스터 생성
        foreach (var mob in setting.MonsterSpawnList)
        {
            if (mob == null || mob.MonsterPrefab == null) continue;
            for (int i = 0; i < mob.FixedSpawnCount; i++)
            {
                //몬스터 생성 이벤트 등록
                GameObject spawned = CreateMonster(mob.MonsterPrefab, !isBoss);
                if (spawned != null) { OnMonsterSpawned?.Invoke(spawned, isBoss); fixedCount++; }
            }
        }

        //랜덤 출현 몬스터 수량 결정
        int min = setting.MonsterCountMin;
        int max = Mathf.Max(min, setting.MonsterCountMax);

        //고정 출현 몬스터가 없으며 max > 0일 경우 : 최소 1마리 생성 보장
        if (fixedCount == 0 && max > 0) min = Mathf.Max(1, min);

        //랜덤 출현 몬스터 수량 최종 결정
        int monsterCount = Random.Range(min, max + 1);

        //가중치 기반 랜덤 몬스터 생성
        for (int i = 0; i < monsterCount; i++)
        {
            GameObject prefab = GetRandomMonsterPrefab(setting, fixedCount == 0);
            if (prefab == null) continue;

            GameObject spawned = CreateMonster(prefab, !isBoss);
            if (spawned != null) OnMonsterSpawned?.Invoke(spawned, isBoss); //entityController.RegisterMonster에 등록됨
        }
    }

    private GameObject CreateMonster(GameObject prefab, bool RandomPos = true, Quaternion? rotation = null)
    {
        if(prefab == null) return null;

        Bounds bounds = spawnCollider.bounds;   //몬스터 스폰 영역의 경계 가져오기
        Vector3 spawnPos;                       //몬스터 스폰 위치 결정

        if (RandomPos)
        {
            //몬스터 스폰 영역 내에서 랜덤 위치 결정
            float x = Random.Range(bounds.min.x, bounds.max.x);
            float z = Random.Range(bounds.min.z, bounds.max.z);
            
            spawnPos = new Vector3(x, 0f, z);
        }
        else
        {
            //몬스터 스폰 영역의 중앙 위치 결정
            spawnPos = bounds.center;
            spawnPos.y = 0f;
        }

        //몬스터 회전 설정 (기본값: 90도 회전)
        Quaternion rot = rotation ?? Quaternion.Euler(90f, 0f, 0f);
        //몬스터 생성
        return Instantiate(prefab, spawnPos, rot, transform);
    }


    //가중치 기반 랜덤 몬스터 선정
    private GameObject GetRandomMonsterPrefab(DRE_SpawnMonster setting, bool allowFallback)
    {
        int totalWeight = 0;
        int validCount = 0;

        //유효한 몬스터 수 및 가중치 합산
        foreach (var data in setting.MonsterSpawnList)
        {
            if (data == null || data.MonsterPrefab == null) continue;

            validCount++;
            totalWeight += Mathf.Max(0, data.SpawnWeight);
        }

        if (validCount == 0) return null;   //유효한 몬스터가 없으면 종료

        //고정 몬스터와 가중치가 모두 없으면 균등 추첨
        bool equalWeight = allowFallback && totalWeight == 0;
        if (equalWeight) totalWeight = validCount;  //균등 추첨 시 모든 유효한 몬스터의 가중치를 1로 취급
        if (totalWeight <= 0) return null;          //추첨 가능한 가중치가 없으면 종료

        //전체 가중치 범위에서 난수 추출
        int index = Random.Range(0, totalWeight);

        //각 몬스터의 가중치 구간을 순회하며 선정
        foreach (var data in setting.MonsterSpawnList)
        {
            if (data == null || data.MonsterPrefab == null) continue;

            int weight = equalWeight ? 1 : Mathf.Max(0, data.SpawnWeight);
            if (index < weight) return data.MonsterPrefab;  //현재 몬스터의 가중치 범위에 포함되면 선정
            index -= weight;                                //현재 가중치만큼 차감 후 다음 구간 확인
        }

        return null;
    }
}