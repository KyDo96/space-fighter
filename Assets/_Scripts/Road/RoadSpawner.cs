using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    [SerializeField] private GameObject roadPrefab;
    [SerializeField] private GameObject roadSpawnPos;
    private GameObject currentRoad;

    void Start()
    {
        CreateRoad(roadPrefab.transform.position, roadPrefab.transform.rotation);
    }



    void FixedUpdate()
    {
        Spawn();
    }

    private void Spawn()
    {
        if (PlayerCtrl.instance == null) return;
        
        bool shouldSpawn = Vector2.Distance(roadSpawnPos.transform.position, currentRoad.transform.position) > 120 && roadSpawnPos.transform.position.y > currentRoad.transform.position.y;
        
        if (shouldSpawn)
        {
            Vector3 spawnPosition = new(0, roadSpawnPos.transform.position.y + 120, 0);
            CreateRoad(spawnPosition, roadPrefab.transform.rotation);
        }
    }

    void CreateRoad(Vector3 spawnPosition, Quaternion spawnRotation)
    {
        GameObject newRoad = Instantiate(roadPrefab, spawnPosition, spawnRotation);
        newRoad.transform.parent = transform;
        currentRoad = newRoad;
    }
}
