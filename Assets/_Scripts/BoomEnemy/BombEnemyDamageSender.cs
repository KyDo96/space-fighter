using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BombEnemyDamageSender : DamageSender
{
    public override void SendDamage(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("BombPlayer") || collision.gameObject.CompareTag("BombEnemy")) return;

        base.SendDamage(collision);
    }
}
