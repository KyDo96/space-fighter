using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> effects = new List<GameObject>();
    public static EffectManager instance;

    void Awake()
    {
        instance = this;
        LoadEffects();
    }

    private void LoadEffects()
    {
        effects.Clear();
        foreach (Transform child in transform)
        {
            effects.Add(child.gameObject);
        }
    }

    public void SpawnVFX(string effectName, Vector3 position, Quaternion rot)
    {
        GameObject effectPrefab = effects.Find(effect => effect.name == effectName);
        if (effectPrefab != null)
        {
            GameObject effectInstance = Instantiate(effectPrefab, position, rot);
            Destroy(effectInstance, 2f);
        }
        else
        {
            Debug.LogWarning($"Effect '{effectName}' not found in EffectManager.");
        }
    }
}
