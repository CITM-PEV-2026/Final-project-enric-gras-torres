using UnityEngine;

public class sky_behaviour : MonoBehaviour
{
    public Color utopicColor = Color.cyan;
    public Color neutralColor = new Color(0.8f, 0.8f, 0.8f);
    public Color dystopicColor = new Color(0.8f, 0.05f, 0.05f);

    public float utopicBrightness = 1f;
    public float neutralBrightness = 0.7f;
    public float dystopicBrightness = 0.35f;

    public Light sun;
    public float utopicSunIntensity = 30.0f;
    public float neutralSunIntensity = 1f;
    public float dystopicSunIntensity = 0.05f;

    public float utopicAmbientIntensity = 2f;
    public float neutralAmbientIntensity = 1f;
    public float dystopicAmbientIntensity = 0.1f;

    public float velocidad = 0.4f;
    [Range(0.3f, 1f)] public float curva = 0.6f;

    public Camera cam;

    float targetState;
    float currentState;
    bool subscribed;

    private void Start()
    {
        if (cam == null) cam = Camera.main;
        if (sun == null) sun = RenderSettings.sun;

        cam.clearFlags = CameraClearFlags.SolidColor;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;

        Subscribe();
        currentState = targetState;
        ApplyVisuals();
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        if (!subscribed || world_manager.Instance == null) return;
        world_manager.Instance.OnWorldStateChanged -= OnChanged;
        subscribed = false;
    }

    private void Subscribe()
    {
        if (subscribed || world_manager.Instance == null) return;
        world_manager.Instance.OnWorldStateChanged += OnChanged;
        targetState = world_manager.Instance.worldState;
        subscribed = true;
    }

    private void OnChanged(float newState)
    {
        targetState = Mathf.Clamp(newState, -1f, 1f);
    }

    private void Update()
    {
        if (!subscribed) Subscribe();
        if (Mathf.Approximately(currentState, targetState)) return;

        currentState = Mathf.MoveTowards(currentState, targetState, velocidad * Time.deltaTime);
        ApplyVisuals();
    }

    private void ApplyVisuals()
    {
        float t = Mathf.Pow(Mathf.Abs(currentState), curva);
        bool utopic = currentState >= 0f;

        Color c = Color.Lerp(neutralColor, utopic ? utopicColor : dystopicColor, t);
        float brightness = Mathf.Lerp(neutralBrightness, utopic ? utopicBrightness : dystopicBrightness, t);
        float ambientIntensity = Mathf.Lerp(neutralAmbientIntensity, utopic ? utopicAmbientIntensity : dystopicAmbientIntensity, t);

        Color sky = c * brightness;
        sky.a = 1f;
        cam.backgroundColor = sky;

        Color lightColor = utopic ? Color.white : c;

        Color ambient = lightColor * ambientIntensity;
        ambient.a = 1f;
        RenderSettings.ambientLight = ambient;

        if (sun != null)
        {
            sun.color = Color.Lerp(Color.white, lightColor, 0.6f);
            sun.intensity = Mathf.Lerp(neutralSunIntensity, utopic ? utopicSunIntensity : dystopicSunIntensity, t);
        }
    }
}