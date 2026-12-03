using UnityEngine;
using static Unity.VisualScripting.Metadata;
using static UnityEditor.PlayerSettings;

public enum States
{
    Neutral,
    Distopic,
    Utopic
}

public class tree_behaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject leafsContainer;
    public GameObject applesContainer;
    private float worldModifier = 0.1f;
    private States state = States.Neutral;

    private Vector3[] initialLeafsPosition;
    private Quaternion[] initialLeafsRotation;

    private Rigidbody[] appleBodies;
    private Vector3[] initialApplesPosition;
    private Quaternion[] initialApplesRotation;
    public ParticleSystem childrenParticleSystem;

    private void Awake()
    {
        
    }

    public void SaveLeafsPositions()
    {
        int count = leafsContainer.transform.childCount;
        initialLeafsPosition = new Vector3[count];
        initialLeafsRotation = new Quaternion[count];

        for (int i = 0; i < count; i++)
        {
            Transform leaf = leafsContainer.transform.GetChild(i);
            initialLeafsPosition[i] = leaf.localPosition;
            initialLeafsRotation[i] = leaf.localRotation;
        }
    }

    public void SaveApplesPositions()
    {
        appleBodies = applesContainer.GetComponentsInChildren<Rigidbody>(true);
        initialApplesPosition = new Vector3[appleBodies.Length];
        initialApplesRotation = new Quaternion[appleBodies.Length];

        for (int i = 0; i < appleBodies.Length; i++)
        {
            Transform t = appleBodies[i].transform;
            initialApplesPosition[i] = t.localPosition;
            initialApplesRotation[i] = t.localRotation;
        }
    }

    public void ResetLeafs()
    {
        for (int i = 0; i < initialLeafsPosition.Length; i++)
        {
            Transform leaf = leafsContainer.transform.GetChild(i);
            leaf.SetLocalPositionAndRotation(initialLeafsPosition[i], initialLeafsRotation[i]);
        }
    }

    public void ResetApples()
    {
        for (int i = 0; i < appleBodies.Length; i++)
        {
            Rigidbody rb = appleBodies[i];

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.isKinematic = true;

            rb.transform.SetLocalPositionAndRotation(initialApplesPosition[i], initialApplesRotation[i]);
        }

        Physics.SyncTransforms();
    }

    public void ParticlesAtChildren(string children)
    {
        if (children == "Apples")
        {
            for (int i = 0; i < appleBodies.Length; i++)
            {
                GameObject apple = appleBodies[i].gameObject;
                ParticlesAtChildPosition(apple.transform.position, children);
            }
        }
        else if (children == "Leafs")
        {
            for (int i = 0; i < initialLeafsPosition.Length; i++)
            {
                GameObject leaf = leafsContainer.transform.GetChild(i).gameObject;
                ParticlesAtChildPosition(leaf.transform.position, children);
            }
        }
    }

    public void ParticlesAtChildPosition(Vector3 pos, string children)
    {
        ParticleSystem newParticleSystem = Instantiate(childrenParticleSystem.gameObject, pos, Quaternion.identity).GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = newParticleSystem.main;

        if (children == "Apples")
        {            
            main.startColor = Color.red;
        }
        else if (children == "Leafs")
        {
            main.startColor = Color.green;
        }
    }

    void Start()
    {
        SaveLeafsPositions();
        SaveApplesPositions();
        AppleRenderersEnabled(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void AppleRenderersEnabled(bool boolean)
    {
        Renderer[] applesRenderers = applesContainer.GetComponentsInChildren<Renderer>();

        foreach (Renderer r in applesRenderers)
        {
            r.enabled = boolean;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // DISTOPIC BEHAVIOUR
        if (collision.gameObject.tag == "Distopic Bullet")
        {
            if (state == States.Neutral)
            {
                Debug.Log("Tree Distopic");
                Rigidbody[] childrenRigidbodies = leafsContainer.GetComponentsInChildren<Rigidbody>();

                foreach (Rigidbody rb in childrenRigidbodies)
                {
                    rb.isKinematic = false;
                    rb.useGravity = true;
                }

                ParticlesAtChildren("Leafs");

                world_manager.Instance.AddModifier(-worldModifier);

                Destroy(collision.gameObject);

                state = States.Distopic;
            }
            else if (state == States.Utopic)
            {
                if (applesContainer == null) return;

                Rigidbody[] applesRigidbodies = applesContainer.GetComponentsInChildren<Rigidbody>();

                foreach (Rigidbody rb in applesRigidbodies)
                {
                    rb.isKinematic = false;
                    rb.useGravity = true;
                }

                ParticlesAtChildren("Apples");

                world_manager.Instance.AddModifier(-worldModifier);

                state = States.Neutral;
            }
        }

        // UTOPIC BEHAVIOUR
        if (collision.gameObject.tag == "Utopic Bullet")
        {
            if (state == States.Neutral)
            {
                //if (applesContainer != null) Destroy(applesContainer);

                Debug.Log("Tree Utopic");
                //Vector3 applesOffset = new Vector3(25.39413f, -0.2f, -4.07702f);
                //Vector3 applesOffset = new Vector3(8.11413f, -0.23f, -4.53002f);
                //Vector3 spawnPosition = transform.TransformPoint(applesOffset);
                //applesContainer = Instantiate(applesContainerPrefab, spawnPosition, transform.rotation);
                //applesContainer.transform.SetParent(this.transform);
                //GameObject apples = Instantiate(applesContainerPrefab, transform);
                //apples.transform.localPosition = applesOffset;
                
                AppleRenderersEnabled(true);
                ResetApples();
                ParticlesAtChildren("Apples");

                world_manager.Instance.AddModifier(worldModifier);

                Destroy(collision.gameObject);

                state = States.Utopic;
            }
            else if (state == States.Distopic)
            {

                Rigidbody[] childrenRigidbodies = leafsContainer.GetComponentsInChildren<Rigidbody>();

                foreach (Rigidbody rb in childrenRigidbodies)
                {
                    rb.isKinematic = true;
                    rb.useGravity = false;
                }

                ResetLeafs();
                ParticlesAtChildren("Leafs");

                world_manager.Instance.AddModifier(worldModifier);

                state = States.Neutral;
            }
        }
    }
}
