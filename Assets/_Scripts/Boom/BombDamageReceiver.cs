using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BombDamageReceiver : DamageReceiver
{
    private void Reset()
    {
        OverrideProperties();
    }
    
    void OverrideProperties()
    {
        hp = 1;
    }

    public override void ReceiveDamage(int damage)
    {
        base.ReceiveDamage(damage);

        if (hp == 0) { 
            Destroy(gameObject);
            EffectManager.instance.SpawnVFX("BombExplose", transform.position, Quaternion.identity);
        } 
    }
}
