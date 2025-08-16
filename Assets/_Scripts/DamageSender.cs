using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class DamageSender : MonoBehaviour
{
    int damage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        SendDamage(collision);
    }

    public virtual void SendDamage(Collider2D collision)
    {
        collision.GetComponent<DamageReceiver>()?.ReceiveDamage(damage);
    }
}
