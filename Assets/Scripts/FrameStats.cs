using TMPro;
using Unity.Profiling;
using UnityEngine;

public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;

    float timer;
    float warmup;
    float totalMs;
    float worstMs;
    long peakGc;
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
        warmup = 1.0f;
        totalMs = 0f;
        worstMs = 0f;
        peakGc = 0;
        frames = 0;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9)) ResetWindow();

        float dt = Time.unscaledDeltaTime;
        if (warmup > 0f)
        {
            warmup -= dt;
            return;
        }

        float ms = dt * 1000f;
        totalMs += ms;
        frames++;
        if (ms > worstMs) worstMs = ms;

        long gcBytes = gcAlloc.Valid ? gcAlloc.LastValue : 0;
        if (gcBytes > peakGc) peakGc = gcBytes;

        timer += dt;
        if (timer < 0.25f) return;
        timer = 0f;

        if (label == null) return;

        float avgMs = frames > 0 ? totalMs / frames : ms;
        long batchCount = batches.Valid ? batches.LastValue : 0;

        label.SetText(
            "Frame: {0:1} ms (avg {1:1} / max {2:1})\nBatches: {3:0}\nGC Alloc: {4:0} B (peak {5:0} B)",
            ms, avgMs, worstMs, batchCount, gcBytes, peakGc);
    }
}
