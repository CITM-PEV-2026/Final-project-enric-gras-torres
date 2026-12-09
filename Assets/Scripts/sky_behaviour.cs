using UnityEngine;

public class sky_behaviour : MonoBehaviour
{
    public Color utopicColor = Color.white;
    public Color neutralColor = Color.cyan;
    public Color dystopicColor = Color.red;

    public float velocidad = 0.5f;

    Material skybox;
    float targetState;
    float currentState;

    void Start()
    {
        skybox = new Material(RenderSettings.skybox);
        RenderSettings.skybox = skybox;

        currentState = targetState;
        ApplyColor();
    }

    void OnEnable()
    {
        world_manager.Instance.OnWorldStateChanged += OnChanged;
    }

    void OnDisable()
    {
        if (world_manager.Instance != null)
            world_manager.Instance.OnWorldStateChanged -= OnChanged;
    }

    void OnChanged(float newState)
    {
        targetState = Mathf.Clamp(newState, -1f, 1f);
    }

    void Update()
    {
        currentState = Mathf.MoveTowards(currentState, targetState, velocidad * Time.deltaTime);
        ApplyColor();
    }

    void ApplyColor()
    {
        Color c;

        if (currentState >= 0f)
            c = Color.Lerp(neutralColor, utopicColor, currentState);
        else
            c = Color.Lerp(neutralColor, dystopicColor, -currentState);

        skybox.SetColor("_SkyTint", c);
    }
}