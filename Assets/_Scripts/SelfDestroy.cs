using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    [SerializeField] protected float delay;

    void Start()
    {
        Destroy(gameObject, delay);
    }
}
