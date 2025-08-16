using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BombDamageSender : DamageSender
{
    public override void SendDamage(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("BombEnemy") || collision.gameObject.CompareTag("BombPlayer")) return;

        base.SendDamage(collision);
    }
}
