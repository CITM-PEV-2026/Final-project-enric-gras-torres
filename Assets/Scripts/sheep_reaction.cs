using UnityEngine;

public class sheep_reaction : MonoBehaviour
{
    public Transform wings;          // l'objecte "alas"
    public Animator wingsAnimator;   // l'Animator de les ales
    public float flyHeight = 3f;     // alçada màxima en utopia
    public float fallDepth = 0.2f;   // quant baixa en caure (per quedar al terra)
    public float smooth = 2f;        // velocitat del canvi

    private float targetState;
    private float currentState;
    private Vector3 startPos;
    private Quaternion startRot;
    private Vector3 wingsStartScale;

    private void Start()
    {
        startPos = transform.position;
        startRot = transform.rotation;
        wingsStartScale = wings.localScale;

        targetState = world_manager.Instance.worldState;
        currentState = targetState;

        world_manager.Instance.OnWorldStateChanged += OnChanged;
    }

    private void OnDestroy()
    {
        if (world_manager.Instance != null)
            world_manager.Instance.OnWorldStateChanged -= OnChanged;
    }

    private void OnChanged(float newState)
    {
        targetState = newState;
    }

    private void Update()
    {
        // Apropa poc a poc el valor visible cap al valor real (canvi gradual)
        currentState = Mathf.Lerp(currentState, targetState, Time.deltaTime * smooth);

        float utopia = Mathf.Max(currentState, 0f);     // 0 a 1
        float dystopia = Mathf.Max(-currentState, 0f);  // 0 a 1

        // UTOPIA: les ales apareixen, bateguen i l'ovella vola
        wings.localScale = wingsStartScale * utopia;
        wingsAnimator.speed = utopia * 2f;

        // DISTOPIA: l'ovella cau de costat al terra
        transform.rotation = startRot * Quaternion.Euler(0f, 0f, dystopia * 90f);
        transform.position = startPos
                           + Vector3.up * utopia * flyHeight
                           - Vector3.up * dystopia * fallDepth;
    }
}