using UnityEngine;

public class DungeonRoomLayout : MonoBehaviour
{
    [Header("Spawn Positions")]
    [SerializeField] private Vector3 playerSpawnPosition;
    [SerializeField] private Vector3 portalSpawnPosition;

    [Header("Monster Spawn")]
    [SerializeField] private Vector3 monsterSpawnerPosition;
    [SerializeField] private Vector3 monsterSpawnerSize;

    [Header("Camera Boundary")]
    [SerializeField] private Vector3 cameraBoundaryPosition;
    [SerializeField] private Vector3 cameraBoundarySize;

    //getter - 로컬 좌표를 월드 좌표로 변환
    public Vector3 PlayerSpawnPosition => transform.TransformPoint(playerSpawnPosition);
    public Vector3 PortalSpawnPosition => transform.TransformPoint(portalSpawnPosition);

    public Vector3 MonsterSpawnerPosition => transform.TransformPoint(monsterSpawnerPosition);
    public Vector3 MonsterSpawnerSize => new Vector3(monsterSpawnerSize.x, monsterSpawnerSize.z, monsterSpawnerSize.y);

    public Vector3 CameraBoundaryPosition => transform.TransformPoint(cameraBoundaryPosition);
    public Vector3 CameraBoundarySize => new Vector3(cameraBoundarySize.x, cameraBoundarySize.z, cameraBoundarySize.y);

    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;

        //플레이어 스폰 위치
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(playerSpawnPosition, 0.5f);

        //포탈 스폰 위치
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(portalSpawnPosition, 0.5f);

        //몬스터 스폰 영역
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(monsterSpawnerPosition, monsterSpawnerSize);

        //카메라 바운더리
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(cameraBoundaryPosition, cameraBoundarySize);
    }
}

