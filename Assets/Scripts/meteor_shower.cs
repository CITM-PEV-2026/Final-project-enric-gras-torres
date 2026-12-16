using UnityEngine;

public class meteor_shower : MonoBehaviour
{
    public GameObject showerArea;
    public GameObject meteorPrefab;

    public Vector3 direction = new Vector3(1f, -1f, 0f);
    [Range(0f, 45f)] public float spreadAngle = 10f;

    public float maxMeteorsPerSecond = 10f;
    public Vector2 speedRange = new Vector2(15f, 25f);
    public float lifeTime = 50f;

    private float intensity;
    private float spawnBuffer;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        if (world_manager.Instance != null)
            world_manager.Instance.OnWorldStateChanged -= OnWorldStateChanged;
    }

    private void OnWorldStateChanged(float worldState)
    {
        intensity = Mathf.Clamp01(-worldState);
        if (intensity <= 0f) spawnBuffer = 0f;
    }

    private void Start()
    {
        if (world_manager.Instance != null)
            world_manager.Instance.OnWorldStateChanged += OnWorldStateChanged;
    }

    private void Update()
    {
        spawnBuffer += intensity * maxMeteorsPerSecond * Time.deltaTime;

        while (spawnBuffer >= 1f)
        {
            SpawnMeteor();
            spawnBuffer -= 1f;
        }
    }

    private void SpawnMeteor()
    {
        Vector3 position = GetRandomPointInArea();
        Vector3 dir = GetRandomDirection();

        Quaternion rotation = Quaternion.FromToRotation(Vector3.down, dir);
        GameObject obj = Instantiate(meteorPrefab, position, rotation);
        Debug.Log(position);

        meteor m = obj.GetComponent<meteor>();
        if (m == null) m = obj.AddComponent<meteor>();
        m.speed = Random.Range(speedRange.x, speedRange.y);

        Destroy(obj, lifeTime);
    }

    private Vector3 GetRandomPointInArea()
    {
        Bounds b = showerArea.GetComponent<MeshFilter>().sharedMesh.bounds;

        Vector3 localPoint = new Vector3(
            Random.Range(b.min.x, b.max.x),
            b.center.y,
            Random.Range(b.min.z, b.max.z));

        return showerArea.transform.TransformPoint(localPoint);
    }

    private Vector3 GetRandomDirection()
    {
        float deviation = Random.Range(0f, spreadAngle);
        float roll = Random.Range(0f, 360f);

        return Quaternion.LookRotation(direction.normalized)
             * Quaternion.Euler(0f, 0f, roll)
             * Quaternion.Euler(deviation, 0f, 0f)
             * Vector3.forward;
    }

    private void OnDrawGizmosSelected()
    {
        if (showerArea == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(showerArea.transform.position, direction.normalized * 10f);
    }
}