using TMPro;
using Unity.Profiling;
using UnityEngine;

public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;

    float timer;
    float totalMs;
    float worstMs;
    int frames;

    void Awake()
    {
        if (label == null) label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        ResetWindow();
    }

    void OnDisable()
    {
        if (batches.Valid) batches.Dispose();
        if (gcAlloc.Valid) gcAlloc.Dispose();
    }

    void ResetWindow()
    {
        timer = 0f;
        totalMs = 0f;
        worstMs = 0f;
        frames = 0;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9)) ResetWindow();

        float ms = Time.unscaledDeltaTime * 1000f;
        totalMs += ms;
        frames++;
        if (ms > worstMs) worstMs = ms;

        timer += Time.unscaledDeltaTime;
        if (timer < 0.25f) return;
        timer = 0f;

        if (label == null) return;

        float avgMs = frames > 0 ? totalMs / frames : ms;
        long batchCount = batches.Valid ? batches.LastValue : 0;
        long gcBytes = gcAlloc.Valid ? gcAlloc.LastValue : 0;

        label.SetText(
            "Frame: {0:1} ms (avg {1:1} / max {2:1})\nBatches: {3:0}\nGC Alloc: {4:0} B",
            ms, avgMs, worstMs, batchCount, gcBytes);
    }
}
