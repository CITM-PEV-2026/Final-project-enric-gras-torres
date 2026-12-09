using UnityEngine;

public class CloudController : MonoBehaviour
{
    [Header("Estat del món")]
    public float smoothSpeed = 0.5f;       // com de ràpid canvia la núvol

    [Header("Distòpic")]
    public Color stormColor = new Color(0.25f, 0.25f, 0.28f); // gris fosc
    public GameObject thunderPrefab;       // el prefab del llamp
    public float thunderThreshold = 0.5f;  // a partir de quanta tempesta surten llamps
    public float thunderInterval = 3f;     // segons entre llamps
    public float thunderDuration = 0.4f;   // quant dura el llamp
    public float thunderScale = 10f;       // mida del llamp
    public Vector3 thunderOffset = new Vector3(0, -10f, 0); // posició respecte a la base de la núvol

    private Vector3 originalScale;
    private Color originalColor;
    private Renderer cloudRenderer;
    private float currentState;
    private float thunderTimer;
    public float thunderForward = 100f;   // quant s'apropa cap al jugador (davant de la núvol)
    void Start()
    {
        originalScale = transform.localScale;
        cloudRenderer = GetComponentInChildren<Renderer>();
        originalColor = cloudRenderer.material.color;
        thunderTimer = Random.Range(0f, thunderInterval);
        currentState = GetTargetState();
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

        // DISTÒPIC: surten llamps cada cert temps
        if (dystopian >= thunderThreshold)
        {
            thunderTimer += Time.deltaTime;
            if (thunderTimer >= thunderInterval)
            {
                thunderTimer = 0f;
                SpawnThunder();
            }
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

    void SpawnThunder()
    {
        // Centre visible de la núvol
        Bounds cloud = cloudRenderer.bounds;
        Vector3 pos = cloud.center;

        // Apropa'l una mica cap a la càmera perquè no quedi tapat per la malla
        if (Camera.main != null)
        {
            Vector3 toCamera = (Camera.main.transform.position - pos).normalized;
            toCamera.y = 0f;
            pos += toCamera * thunderForward;
        }

        GameObject thunder = Instantiate(thunderPrefab, pos, Quaternion.identity);
        thunder.transform.localScale = Vector3.one * thunderScale;

        // Mesura el llamp
        Renderer[] rs = thunder.GetComponentsInChildren<Renderer>();
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);

        // La punta de dalt del llamp al centre de la núvol (+ offset)
        thunder.transform.position += new Vector3(
            pos.x - b.center.x,
            pos.y + thunderOffset.y - b.max.y,
            pos.z - b.center.z);

        Destroy(thunder, thunderDuration);
    }
}