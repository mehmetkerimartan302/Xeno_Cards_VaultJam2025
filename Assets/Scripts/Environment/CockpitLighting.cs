using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Moody cockpit lighting: a dim cool key light, colored fill lights around the board,
// a red warning light that grows as the laser timer runs out, and a color grade on top.
public class CockpitLighting : MonoBehaviour
{
    [Header("Key Light")]
    public float keyIntensity = 1.5f;
    public Color keyColor = new Color(0.75f, 0.85f, 1f);

    [Header("Ambient")]
    public Color ambientSky = new Color(0.18f, 0.22f, 0.32f);
    public Color ambientEquator = new Color(0.1f, 0.12f, 0.17f);
    public Color ambientGround = new Color(0.04f, 0.04f, 0.05f);

    [Header("Fill Lights (relative to the board)")]
    public Vector3 boardGlowOffset = new Vector3(0f, 1.2f, -0.8f);
    public float boardGlowIntensity = 3f;
    public Vector3 alienRimOffset = new Vector3(0f, 2.8f, 4.5f);
    public float alienRimIntensity = 5f;
    public Vector3 warningOffset = new Vector3(0f, 4f, 7f);
    public float warningMaxIntensity = 8f;

    [Header("Color Grade")]
    public float contrast = 18f;
    public float saturation = 12f;
    public float postExposure = 0.15f;
    public float bloomIntensity = 1.1f;
    public float vignetteIntensity = 0.3f;

    private Light warningLight;

    void Start()
    {
        SetupKeyAndAmbient();
        SetupFillLights();
        SetupGrade();
    }

    void SetupKeyAndAmbient()
    {
        foreach (var light in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type != LightType.Directional) continue;
            light.intensity = keyIntensity;
            light.color = keyColor;
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = ambientSky;
        RenderSettings.ambientEquatorColor = ambientEquator;
        RenderSettings.ambientGroundColor = ambientGround;
    }

    void SetupFillLights()
    {
        Vector3 board = BoardManager.Instance != null ? BoardManager.Instance.transform.position : Vector3.zero;

        CreatePointLight("BoardGlow", board + boardGlowOffset, GameStyle.Accent, boardGlowIntensity, 4.5f);
        CreatePointLight("AlienRim", board + alienRimOffset, new Color(0.65f, 0.25f, 1f), alienRimIntensity, 7f);
        warningLight = CreatePointLight("LaserWarning", board + warningOffset, GameStyle.Danger, 0f, 14f);
    }

    Light CreatePointLight(string lightName, Vector3 position, Color color, float intensity, float range)
    {
        GameObject obj = new GameObject(lightName);
        obj.transform.SetParent(transform, false);
        obj.transform.position = position;

        Light light = obj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None;
        return light;
    }

    void SetupGrade()
    {
        GameObject volumeObj = new GameObject("CockpitGrade");
        volumeObj.transform.SetParent(transform, false);

        Volume volume = volumeObj.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10;

        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        volume.sharedProfile = profile;

        ColorAdjustments grade = profile.Add<ColorAdjustments>(true);
        grade.contrast.value = contrast;
        grade.saturation.value = saturation;
        grade.postExposure.value = postExposure;

        Bloom bloom = profile.Add<Bloom>(true);
        bloom.threshold.value = 0.9f;
        bloom.intensity.value = bloomIntensity;
        bloom.scatter.value = 0.65f;

        Vignette vignette = profile.Add<Vignette>(true);
        vignette.intensity.value = vignetteIntensity;
        vignette.smoothness.value = 0.45f;

        Tonemapping tonemapping = profile.Add<Tonemapping>(true);
        tonemapping.mode.value = TonemappingMode.ACES;
    }

    void Update()
    {
        if (warningLight == null || GameTimer.Instance == null || GameTimer.Instance.totalTime <= 0f) return;
        if (!GameTimer.Instance.gameObject.activeInHierarchy) return;

        float progress = 1f - GameTimer.Instance.GetRemainingTime() / GameTimer.Instance.totalTime;
        float pulse = 0.6f + 0.4f * Mathf.Sin(Time.time * Mathf.Lerp(1.5f, 6f, progress));
        warningLight.intensity = warningMaxIntensity * progress * progress * pulse;
    }
}
