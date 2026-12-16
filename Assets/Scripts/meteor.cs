using UnityEngine;

public class meteor : MonoBehaviour
{
    public float speed = 20f;
    public float radius = 0.5f;
    public LayerMask hitLayers = ~0;
    public GameObject explosionPrefab;
    public float minHeight = -50f;
    private void Start()
    {
        if (explosionPrefab != null)
        {
            GameObject fx = Instantiate(explosionPrefab, transform.position,
                                        Quaternion.FromToRotation(Vector3.up, -transform.up));
            Destroy(fx, 3f);
        }
    }

    private void Update()
    {
        Vector3 dir = -transform.up;
        float distance = speed * Time.deltaTime;

        if (Physics.SphereCast(transform.position, radius, dir, out RaycastHit hit,
                               distance, hitLayers, QueryTriggerInteraction.Ignore))
        {
            Explode(hit.point, hit.normal);
            return;
        }

        transform.position += dir * distance;

        if (transform.position.y < minHeight)
            Destroy(gameObject);
    }

    private void Explode(Vector3 point, Vector3 normal)
    {
        if (explosionPrefab != null)
        {
            GameObject fx = Instantiate(explosionPrefab, point,
                                        Quaternion.FromToRotation(Vector3.up, normal));
            Destroy(fx, 3f);
        }

        Destroy(gameObject);
    }
}