using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyDamageReceiver : DamageReceiver
{
    private void Start()
    {
    }

    public override void ReceiveDamage(int damage)
    {
        base.ReceiveDamage(damage);

        if (hp <= 0) { 
            Destroy(gameObject);
            EffectManager.instance.SpawnVFX("EnemyExplose", transform.position, Quaternion.identity);
        }
    }
}
