using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyDamageSender : DamageSender
{
    public override void SendDamage(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("BombEnemy")) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<DamageReceiver>()?.ReceiveDamage(10);
        }
        else
        {
            base.SendDamage(collision);
        }
    }
}
