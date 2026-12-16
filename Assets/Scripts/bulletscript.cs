using UnityEngine;

public class bulletscript : MonoBehaviour
{
    public GameObject explosionPrefab;

    private bool exploded;
    private void Start()
    {
        if (explosionPrefab != null)
        {
            GameObject fx = Instantiate(explosionPrefab, transform.position, transform.rotation);
            Destroy(fx, 3f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (exploded || collision.gameObject.CompareTag("Player")) return;
        exploded = true;

        ContactPoint contact = collision.GetContact(0);
        Explode(contact.point, contact.normal);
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