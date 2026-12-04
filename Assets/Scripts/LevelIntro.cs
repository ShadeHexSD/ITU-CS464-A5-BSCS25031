using System.Collections;
using UnityEngine;

public class LevelIntro : MonoBehaviour
{
    [SerializeField] LevelLighting levelLighting;
    [SerializeField] DoorController door;
    [SerializeField] float sunRiseSeconds = 1.5f;
    [SerializeField] float doorAtSeconds = 0.9f;

    void Start()
    {
        if (levelLighting == null) levelLighting = FindAnyObjectByType<LevelLighting>();
        if (door == null) door = FindAnyObjectByType<DoorController>();

        StartCoroutine(RiseSun());
        StartCoroutine(OpenDoor());
    }

    IEnumerator RiseSun()
    {
        if (levelLighting == null || levelLighting.Sun == null) yield break;

        Light sun = levelLighting.Sun;
        float target = levelLighting.TargetSunIntensity;
        sun.intensity = 0f;

        float t = 0f;
        while (t < sunRiseSeconds)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / sunRiseSeconds);
            sun.intensity = Mathf.SmoothStep(0f, target, u);
            yield return null;
        }

        sun.intensity = target;
    }

    IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        if (door != null) door.SetOpen(true);
    }
}
