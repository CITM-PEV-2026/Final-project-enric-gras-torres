using UnityEngine;

public class sheep_reaction : MonoBehaviour
{
    public float topHeight = 200f;
    public float riseSpeed = 4f;
    public float fallSpeed = 15f;

    [Header("Caiguda de costat")]
    public Vector3 axisFall = new Vector3(0f, 0f, 1f); // eix del món al voltant del qual es gira
    public float fallAngle = 90f;                      // graus (posa -90 per girar cap a l'altre costat)
    public float fallDrop = 0.2f;                      // quant baixa en estar de costat
    public float fallTurnSpeed = 6f;                   // velocitat del gir

    public GameObject crossesContainer;
    public GameObject wings;                           // opcional: arrossega "alas" aquí

    private Renderer[] crossRenderers;

    private float state;
    private float height;
    private float fall;
    private Vector3 startPos;
    private Quaternion startRot;

    private void Start()
    {
        startPos = transform.position;
        startRot = transform.rotation;

        if (wings == null)
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
                if (t.name == "alas") { wings = t.gameObject; break; }
        }
        if (wings == null)
            wings = GameObject.Find("alas");

        if (wings != null)
        {
            wings.transform.SetParent(transform, true);
            wings.SetActive(false);
        }
        else
            Debug.LogWarning("SHEEP: no trobo l'objecte 'alas'");

        crossesContainer.transform.SetParent(transform, true);
        crossRenderers = crossesContainer.GetComponentsInChildren<Renderer>(true);
        CrossesEnabled(false);

        state = world_manager.Instance.worldState;
        world_manager.Instance.OnWorldStateChanged += OnChanged;
    }

    private void OnDestroy()
    {
        if (world_manager.Instance != null)
            world_manager.Instance.OnWorldStateChanged -= OnChanged;
    }

    private void OnChanged(float newState)
    {
        state = newState;
    }

    private void CrossesEnabled(bool boolean)
    {
        foreach (Renderer r in crossRenderers)
            r.enabled = boolean;
    }

    private void Update()
    {
        bool utopic = state > 0.05f;
        bool distopic = state < -0.05f;

        // UTOPIA: puja; NEUTRAL/DISTOPIA: baixa
        if (utopic)
            height = Mathf.MoveTowards(height, topHeight, riseSpeed * Time.deltaTime);
        else
            height = Mathf.MoveTowards(height, 0f, fallSpeed * Time.deltaTime);

        // DISTOPIA: només es gira quan ja ha tocat terra
        float targetFall = (distopic && height <= 0.01f) ? 1f : 0f;
        fall = Mathf.MoveTowards(fall, targetFall, fallTurnSpeed * Time.deltaTime);

        // Ales: només en utòpic
        if (wings != null && wings.activeSelf != utopic)
            wings.SetActive(utopic);
    }

    // S'aplica després de l'Animator perquè no sobreescrigui la rotació
    private void LateUpdate()
    {
        Quaternion gir = Quaternion.AngleAxis(fall * fallAngle, axisFall.normalized);
        transform.rotation = gir * startRot;
        transform.position = startPos + Vector3.up * height - Vector3.up * fall * fallDrop;

        // Creus als ulls: només quan ja està girada a terra
        CrossesEnabled(fall > 0.8f);
    }
}