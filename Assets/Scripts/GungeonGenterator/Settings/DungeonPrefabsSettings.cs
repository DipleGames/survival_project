using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
     fileName = "DungeonSettings",
    menuName = "Dungeon/Dungeon Prefabs Settings"
)]
public class DungeonPrefabsSettings : ScriptableObject
{
    [Header("Prefabs")]
    public GameObject Portal;
    public GameObject MiniMap;
    public GameObject MonsterSpawner;
    public GameObject SceneEffectManager;
    public GameObject Cam;
    public GameObject Vrm;
    public GameObject CamBoundry;
}
