using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerDamageReceiver : DamageReceiver
{
    [SerializeField] private PlayerCtrl playerCtrl;

    private void Reset()
    {
        OverrideProperties();
    }
    private void Awake()
    {
        ConnectCtrl();
    }

    void OverrideProperties()
    {
        hp = 10;
    }

    void ConnectCtrl()
    {
        if (playerCtrl == null)
        {
            playerCtrl = GetComponent<PlayerCtrl>();
        }
    }

    public override void ReceiveDamage(int damage)
    {
        base.ReceiveDamage(damage);

        if (hp <= 0) {
            Destroy(gameObject);
            playerCtrl.playerStatus.Dead();
            EffectManager.instance.SpawnVFX("EnemyExplose", transform.position, Quaternion.identity);
        } 
    }
}
