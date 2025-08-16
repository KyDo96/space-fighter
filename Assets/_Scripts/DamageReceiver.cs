using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class DamageReceiver : MonoBehaviour
{
    [SerializeField] public int hp = 10;
    [SerializeField] public int initialHp = 10;

    public virtual void ReceiveDamage(int damage)
    {
        hp -= damage;
    }
}
