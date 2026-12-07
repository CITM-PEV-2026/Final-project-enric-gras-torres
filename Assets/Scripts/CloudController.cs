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
    public Vector3 thunderOffset = new Vector3(0, -3f, 0); // on apareix el tro respecte a la núvol
    public float thunderDuration = 0.4f;   // quant dura el tro

    private Vector3 originalScale;
    private Color originalColor;
    private Renderer cloudRenderer;
    private float currentState;            // estat suavitzat (-1 a 1, 0 = neutral)
    private float thunderTimer;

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
        GameObject thunder = Instantiate(
            thunderPrefab, transform.position + thunderOffset, Quaternion.identity);
        Destroy(thunder, thunderDuration);
    }
}