using UnityEngine;

public class sheep_reaction : MonoBehaviour
{
    public float topHeight = 200f;   // alçada final (dalt de tot)
    public float riseSpeed = 4f;    // velocitat de pujada
    public float fallSpeed = 15f;    // velocitat de baixada

    private float state;
    private float height;
    private float fall;
    private Vector3 startPos;
    private Quaternion startRot;
    private GameObject wings;

    private void Start()
    {
        startPos = transform.position;
        startRot = transform.rotation;

        wings = GameObject.Find("alas");
        if (wings != null)
            wings.transform.SetParent(transform, true);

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

    private void Update()
    {
        // UTOPIA: puja sense parar fins a dalt de tot
        if (state > 0f)
            height = Mathf.MoveTowards(height, topHeight, riseSpeed * Time.deltaTime);
        // NEUTRAL o DISTOPIA: baixa al terra
        else
            height = Mathf.MoveTowards(height, 0f, fallSpeed * Time.deltaTime);

        // DISTOPIA: cau de costat com morta
        float targetFall = 0f;
        if (state < 0f && height <= 0f)
            targetFall = 1f;

        fall = Mathf.Lerp(fall, targetFall, Time.deltaTime * 8f);

        transform.rotation = startRot * Quaternion.Euler(0f, 0f, fall * 180f);
        transform.position = startPos + Vector3.up * height - Vector3.up * fall * 0.2f;

        if (wings != null)
            wings.SetActive(state > 0f);
    }
}