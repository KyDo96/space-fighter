using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlameSizeSync : MonoBehaviour
{
    public ParticleSystem ps;

    public float minSize = 1f;
    public float maxSize = 1.6f;
    public float minLifetime = 2f;
    public float maxLifetime = 10f;

    private void Reset()
    {
        LoadComponent();
    }

    void LoadComponent()
    {
        ps = GetComponent<ParticleSystem>();
    }

    void FixedUpdate()
    {
        float speedVertical = PlayerCtrl.instance.playerMovement.Velocity.y;
        float maxSpeedVertical = PlayerCtrl.instance.playerMovement.MaxSpeedVertical;
        float minSpeedVertical = PlayerCtrl.instance.playerMovement.MinSpeedVertical;

        float t = Mathf.InverseLerp(minSpeedVertical, maxSpeedVertical, speedVertical);

        float size = Mathf.Lerp(minSize, maxSize, t);
        float lifetime = Mathf.Lerp(minLifetime, maxLifetime, t);

        var main = ps.main;
        main.startSize = size;
        main.startLifetime = lifetime;
    }
}
