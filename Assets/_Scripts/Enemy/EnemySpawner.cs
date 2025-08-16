using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemySpawnPos;
    [SerializeField] GameObject prefab;
    [SerializeField] float timer = 0f;
    [SerializeField] float delay = 5f;
    void Start()
    {
    }

    void Update()
    {
        Spawn();
    }
    
    protected void Spawn()
    {
        if (PlayerCtrl.instance.playerStatus.status == "dead") return;

        timer += Time.deltaTime;
        if (timer >= delay)
        {
            timer = 0f;
            GameObject newEnemy = Instantiate(prefab);
            Vector3 newEnemyPos = enemySpawnPos.transform.position;
            newEnemyPos.x = Random.Range(-55f, 55f);
            newEnemy.transform.position = newEnemyPos;
            newEnemy.transform.parent = transform;
        }
    }
}
