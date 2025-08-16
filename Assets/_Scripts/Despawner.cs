using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Despawner : MonoBehaviour
{
    public virtual void Destroy()
    {
        Destroy(gameObject);
    }
}
