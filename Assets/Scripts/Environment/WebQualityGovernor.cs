using UnityEngine;
using UnityEngine.Rendering.Universal;

// Browser-only: watches the frame rate and steps quality down until the game runs smoothly.
// Many laptops run browsers on the integrated GPU, so the same build can be fast on one machine and slow on another.
public class WebQualityGovernor : MonoBehaviour
{
    [Tooltip("Average frame time (ms) above which quality is lowered.")]
    public float slowFrameMs = 26f;
    public float sampleSeconds = 2f;

    // Render scales tried in order; after the last one, post-processing is turned off.
    static readonly float[] RenderScales = { 1f, 0.85f, 0.7f, 0.55f };

    // A frame longer than this means the tab was in the background or hitched (loading, shader compile),
    // not that the GPU is too slow, so the whole sample is thrown away.
    const float ThrottledFrameSeconds = 0.25f;

    private int level;
    private float elapsed;
    private int frames;
    private float settleUntil;
    private int slowSamplesInARow;

    void Start()
    {
        settleUntil = Time.unscaledTime + 4f;
        ApplyLevel();
    }

    void Update()
    {
        // Loading screens and shader warm-up produce slow frames that say nothing about steady play.
        if (Time.unscaledTime < settleUntil) return;

        if (Time.unscaledDeltaTime > ThrottledFrameSeconds || !Application.isFocused)
        {
            elapsed = 0f;
            frames = 0;
            return;
        }

        elapsed += Time.unscaledDeltaTime;
        frames++;
        if (elapsed < sampleSeconds) return;

        float averageMs = elapsed * 1000f / frames;
        elapsed = 0f;
        frames = 0;

        slowSamplesInARow = averageMs > slowFrameMs ? slowSamplesInARow + 1 : 0;

        if (slowSamplesInARow >= 2 && level < RenderScales.Length)
        {
            slowSamplesInARow = 0;
            level++;
            ApplyLevel();
            settleUntil = Time.unscaledTime + 1f;
            Debug.Log($"WebQualityGovernor: {averageMs:F0} ms/frame, lowering quality to level {level}");
        }
    }

    void ApplyLevel()
    {
        var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urp != null)
            urp.renderScale = RenderScales[Mathf.Min(level, RenderScales.Length - 1)];

        bool postProcessing = level < RenderScales.Length;
        foreach (var cam in Camera.allCameras)
        {
            var data = cam.GetUniversalAdditionalCameraData();
            if (data != null) data.renderPostProcessing = postProcessing;
        }
    }
}
