using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private float speed = GameConfig.defaultSpeed;

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        if (PlayerCtrl.instance == null || PlayerCtrl.instance.playerStatus.status == "dead") return;
        transform.position += Vector3.up * speed * Time.fixedDeltaTime;
    }
}
