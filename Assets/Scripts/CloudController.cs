using UnityEngine;

public class CloudController : MonoBehaviour
{
    [Header("Estat del món")]
    public bool utopiaIsPositive = true;   // si l'utòpic és +1 deixa-ho marcat; si és -1, desmarca-ho
    public float smoothSpeed = 0.5f;       // com de ràpid canvia la núvol cap a l'estat nou

    [Header("Utòpic")]
    // (la núvol s'encongeix proporcionalment, no cal res més)

    [Header("Distòpic")]
    public Color stormColor = new Color(0.25f, 0.25f, 0.28f); // gris fosc
    public GameObject thunderPrefab;       // aquí arrossegues el prefab del tro
    public float thunderThreshold = 0.5f;  // a partir de quin grau de tempesta surten trons
    public float thunderInterval = 3f;     // segons entre trons
    public Vector3 thunderOffset = new Vector3(0, -3 , 0); // on apareix el tro respecte a la núvol
    public float thunderDuration = 0.4f;   // quant dura el tro

    private Vector3 originalScale;
    private Color originalColor;
    private Renderer cloudRenderer;
    private float currentState;            // estat suavitzat (-1 a 1, 0 = neutral)
    private float thunderTimer;

    public float thunderScale = 20f;   // multiplica la mida del tro
    public float thunderSpread = 30f;  // radi al voltant del jugador
    public float thunderSize = 0.5f;   // alçada del llamp respecte a la núvol (1 = tant com la núvol)

    void Start()
    {
        originalScale = transform.localScale;
        cloudRenderer = GetComponentInChildren<Renderer>();
        originalColor = cloudRenderer.material.color;

        thunderTimer = Random.Range(0f, thunderInterval); // cada núvol comença en un moment diferent
        currentState = GetTargetState();
    }

    void Update()
    {
        // Ens apropem poc a poc a l'estat real del món
        currentState = Mathf.MoveTowards(currentState, GetTargetState(), smoothSpeed * Time.deltaTime);

        float utopian = Mathf.Clamp01(currentState);    // 0 a 1: com d'utòpic és
        float dystopian = Mathf.Clamp01(-currentState); // 0 a 1: com de distòpic és

        // UTÒPIC: la mida baixa fins a 0
        transform.localScale = originalScale * (1f - utopian);

        // DISTÒPIC: el color va de l'original al gris
        cloudRenderer.material.color = Color.Lerp(originalColor, stormColor, dystopian);

        // DISTÒPIC: trons periòdics quan la tempesta és prou forta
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

    // Llegeix el tipus de jugador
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
        Bounds cloud = cloudRenderer.bounds;

        // Posició horitzontal: dins de l'amplada de la núvol
        float x = cloud.center.x + Random.Range(-cloud.extents.x, cloud.extents.x) * 0.5f;
        float z = cloud.center.z + Random.Range(-cloud.extents.z, cloud.extents.z) * 0.5f;

        GameObject thunder = Instantiate(
            thunderPrefab,
            new Vector3(x, cloud.min.y, z),
            Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));

        Renderer[] rs = thunder.GetComponentsInChildren<Renderer>();
        if (rs.Length > 0)
        {
            // Mida: una part de l'alçada de la núvol
            Bounds tb = GetBounds(rs);
            float scale = (cloud.size.y * thunderSize) / tb.size.y;
            thunder.transform.localScale *= scale;

            // Recalcula la mida després d'escalar
            tb = GetBounds(rs);

            // La punta de dalt toca la base de la núvol (una mica endins perquè surti d'ella)
            float topY = cloud.min.y + cloud.size.y * 0.1f;

            thunder.transform.position += new Vector3(
                x - tb.center.x,
                topY - tb.max.y,
                z - tb.center.z);
        }

        Destroy(thunder, thunderDuration);
    }

    Bounds GetBounds(Renderer[] rs)
    {
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        return b;
    }
}