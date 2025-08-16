using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoomSpawner : MonoBehaviour
{
    [SerializeField] protected GameObject prefab;
    [SerializeField] protected float timer = 0f;
    [SerializeField] protected float delay = 0.2f;

    void Awake()
    {
        LoadPrefab();
    }

    void LoadPrefab()
    {
        if(gameObject.name.Contains("Enemy")) prefab = Resources.Load<GameObject>("Prefabs/BoomEnemyPrefab");
        else prefab = Resources.Load<GameObject>("Prefabs/BoomPrefab");
    }

    private void Start()
    {
    }

    void Update()
    {
        Spawn();
    }

    protected void Spawn()
    {
        timer += Time.deltaTime;
        if (timer >= delay)
        {
            bool created = CreateNewBomb();
            if (created)
            {
                timer = 0f;
            }
        }
    }

    public virtual bool CreateNewBomb()
    {
        GameObject holder = GameObject.Find("BombHolder");
        Instantiate(prefab, transform.position, transform.rotation, holder.transform);
        return true;
    }

}
