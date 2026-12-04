using UnityEngine;

[RequireComponent(typeof(Light))]
public class BreathingLamp : MonoBehaviour
{
    [SerializeField] float baseIntensity = 2.5f;
    [SerializeField] float amplitude = 0.6f;
    [SerializeField] float speed = 2.2f;
    [SerializeField] float seed = 13.7f;

    Light lamp;

    void Awake()
    {
        lamp = GetComponent<Light>();
        if (baseIntensity <= 0f) baseIntensity = lamp.intensity;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        lamp.intensity = Mathf.Max(0.1f, baseIntensity + noise * amplitude);
    }
}
