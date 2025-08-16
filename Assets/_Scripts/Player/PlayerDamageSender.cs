using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerDamageSender : DamageSender
{
    public override void SendDamage(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("BombPlayer")) return;

        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.GetComponent<DamageReceiver>()?.ReceiveDamage(5);
        }
        else
        {
            base.SendDamage(collision);
        }
    }
}
