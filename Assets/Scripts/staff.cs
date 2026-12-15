using UnityEngine;
using UnityEngine.InputSystem;

public enum StaffType
{
    Human,  // 0
    Angel,  // 1
    Demon   // 2
}

public class staff : MonoBehaviour
{
    public float bulletSpeed;
    public float spawnOffset;
    private MyActions controls;
    private CharacterController controller;
    private Vector3 direction;
    
    [SerializeField] private Transform cameraTransform;
    public GameObject distopicBullet;
    public GameObject utopicBullet;

    public StaffType staffType = StaffType.Human;
    public GameObject angelicStaff;
    public GameObject demonicStaff;
    private Animator angelicAnimator;
    private Animator demonicAnimator;

    private void Awake()
    {
        controls = new MyActions();
        controller = GetComponent<CharacterController>();
        angelicAnimator = angelicStaff.GetComponent<Animator>();
        demonicAnimator = demonicStaff.GetComponent<Animator>();
    }

    private void Start()
    {

    }

    private void OnEnable()
    {
        controls.CharacterController.Enable();
    }

    private void OnDisable()
    {
        controls.CharacterController.Disable();
    }


    private void Update()
    {
        if (controls.CharacterController.Cast.WasPerformedThisFrame())
        {
            CastSpell();
        }

        if (staffType == StaffType.Angel)
        {
            RenderStaff("Angelic");
        }
        else if (staffType == StaffType.Demon)
        {
            RenderStaff("Demonic");
        }
        else
        {
            DisableRenderers("Angelic");
            DisableRenderers("Demonic");
        }
    }

    private void CastSpell()
    {
        if (staffType == StaffType.Angel)
        {
            angelicAnimator.SetTrigger("casting");
        }
        else if (staffType == StaffType.Demon)
        {
            demonicAnimator.SetTrigger("casting");
        }

        if (staffType == StaffType.Human) return;

        direction = cameraTransform.forward;

        Vector3 spawnPosition = cameraTransform.position + direction * spawnOffset;

        GameObject bulletPrefab = null;

        if (staffType == StaffType.Angel) bulletPrefab = utopicBullet;
        else if (staffType == StaffType.Demon) bulletPrefab = distopicBullet;

        GameObject newBullet = Instantiate(bulletPrefab, spawnPosition, cameraTransform.rotation);
        newBullet.GetComponent<Rigidbody>().AddForce(direction * bulletSpeed, ForceMode.VelocityChange);

        Destroy(newBullet, 3f);        
    }

    private void RenderStaff(string staffName)
    {
        if (staffName == "Angelic")
        {
            EnableRenderers("Angelic");
            DisableRenderers("Demonic");
        }
        else if (staffName == "Demonic")
        {
            EnableRenderers("Demonic");
            DisableRenderers("Angelic");
        }
    }

    private void EnableRenderers(string staffName)
    {
        if (staffName == "Angelic")
        {
            Renderer[] angelicRenderers = angelicStaff.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in angelicRenderers)
            {
                renderer.enabled = true;
            }
        }
        else if (staffName == "Demonic")
        {
            Renderer[] demonicRenderers = demonicStaff.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in demonicRenderers)
            {
                renderer.enabled = true;
            }
        }
    }

    private void DisableRenderers(string staffName)
    {
        if (staffName == "Angelic")
        {
            Renderer[] angelicRenderers = angelicStaff.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in angelicRenderers)
            {
                renderer.enabled = false;
            }
        }
        else if (staffName == "Demonic")
        {
            Renderer[] demonicRenderers = demonicStaff.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in demonicRenderers)
            {
                renderer.enabled = false;
            }
        }
    }    
}