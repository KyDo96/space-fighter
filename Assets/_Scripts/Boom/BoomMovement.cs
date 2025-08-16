using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoomMovement : MonoBehaviour
{
    [SerializeField] private float speed = 50f;

    void Start()
    {
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.up);
    }
}
