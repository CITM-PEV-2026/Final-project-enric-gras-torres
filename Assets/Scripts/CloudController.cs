using UnityEngine;

public class CloudController : MonoBehaviour
{
    [Header("Estat del món")]
    public float smoothSpeed = 0.5f;       // com de ràpid canvia la núvol

    [Header("Distòpic")]
    public Color stormColor = new Color(0.25f, 0.25f, 0.28f); // gris fosc
    public GameObject thunder;             // el llamp, ja col·locat a l'escena
    public float thunderThreshold = 0.5f;  // a partir de quanta tempesta surten llamps
    public float thunderInterval = 6f;     // segons entre llamps
    public float thunderDuration = 0.4f;   // quant dura el llamp

    private Vector3 originalScale;
    private Color originalColor;
    private Renderer cloudRenderer;
    private float currentState;
    private float thunderTimer;

    void Start()
    {
        originalScale = transform.localScale;
        cloudRenderer = GetComponentInChildren<Renderer>();
        originalColor = cloudRenderer.material.color;
        currentState = GetTargetState();

        if (thunder != null)
            thunder.SetActive(false);
    }

    void Update()
    {
        currentState = Mathf.MoveTowards(currentState, GetTargetState(), smoothSpeed * Time.deltaTime);

        float utopian = Mathf.Clamp01(currentState);
        float dystopian = Mathf.Clamp01(-currentState);

        // UTÒPIC: la núvol s'encongeix
        transform.localScale = originalScale * (1f - utopian);

        // DISTÒPIC: la núvol es torna grisa
        cloudRenderer.material.color = Color.Lerp(originalColor, stormColor, dystopian);

        // DISTÒPIC: el llamp apareix cada thunderInterval segons
        if (dystopian >= thunderThreshold)
        {
            thunderTimer += Time.deltaTime;
            if (thunderTimer >= thunderInterval)
            {
                thunderTimer = 0f;
                ShowThunder();
            }
        }
        else
        {
            thunderTimer = 0f;
        }
    }

    float GetTargetState()
    {
        if (world_manager.Instance == null || world_manager.Instance.player == null) return 0f;

        staff playerStaff = world_manager.Instance.player.GetComponent<staff>();
        if (playerStaff == null) return 0f;

        switch (playerStaff.staffType)
        {
            case StaffType.Angel: return 1f;
            case StaffType.Demon: return -1f;
            default: return 0f;
        }
    }

    void ShowThunder()
    {
        if (thunder == null) return;
        thunder.SetActive(true);
        Invoke(nameof(HideThunder), thunderDuration);
    }

    void HideThunder()
    {
        if (thunder != null)
            thunder.SetActive(false);
    }
}