using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnOnRoad : MonoBehaviour
{
    public float objRotateY;

    void Start()
    {
        // Lưu góc Y của road
        objRotateY = transform.rotation.eulerAngles.y;
    }

    public void Spawn(GameObject prefab, float yoffset)
    {
        if (prefab == null) return;

        // Lấy bounds của road (object gắn script này)
        Renderer renderer = GetComponent<Renderer>();
        if (renderer == null) return;

        Bounds bounds = renderer.bounds;

        // Random vị trí trong bounds
        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);
        float y = bounds.max.y + yoffset;

        Vector3 spawnPosition = new Vector3(randomX, y, randomZ);

        // Xoay prefab theo hướng của road (theo Y)
        Quaternion spawnRotation = Quaternion.Euler(-90, objRotateY, 0);

        // Spawn prefab tại vị trí và rotation
        Instantiate(prefab, spawnPosition, spawnRotation);
    }
}
