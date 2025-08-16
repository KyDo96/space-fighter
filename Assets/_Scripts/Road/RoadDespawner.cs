using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadDespawner : Despawner
{
    void FixedUpdate()
    {
        Destroy();
    }

    public override void Destroy()
    {
        bool shouldDestroy = Vector2.Distance(transform.position, Camera.main.transform.position) > 200;
        if(shouldDestroy) base.Destroy();
    }
}
