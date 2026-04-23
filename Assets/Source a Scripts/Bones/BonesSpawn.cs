using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonesSpawn : MonoBehaviour
{
    public GameObject prefab;
    public int countPrefab;
    public float yoffset;

    public SpawnOnRoad[] spawnOnRoads;

    void Start()
    {
        spawnOnRoads = FindObjectsOfType<SpawnOnRoad>();

        if (spawnOnRoads.Length == 0) return;

        SpawnAll();
    }

    void SpawnAll()
    {
        for (int i = 0; i < countPrefab; i++)
        {
            int randomIndex = Random.Range(0, spawnOnRoads.Length);
            spawnOnRoads[randomIndex].Spawn(prefab, yoffset);
        }
    }
}
