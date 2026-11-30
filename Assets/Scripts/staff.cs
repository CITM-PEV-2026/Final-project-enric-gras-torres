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
    private MyActions controls;
    private CharacterController controller;
    private Vector3 direction;
    
    [SerializeField] private Transform cameraTransform;
    public GameObject distopicBullet;
    public GameObject utopicBullet;

    public StaffType staffType = StaffType.Human;

    private void Awake()
    {
        controls = new MyActions();
        controller = GetComponent<CharacterController>();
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
    }

    private void CastSpell()
    {
        if (staffType == StaffType.Human) return;

        direction = cameraTransform.forward;

        Vector3 spawnPosition = cameraTransform.position + direction * 1f;

        GameObject bulletPrefab = null;

        if (staffType == StaffType.Angel) bulletPrefab = utopicBullet;
        else if (staffType == StaffType.Demon) bulletPrefab = distopicBullet;

        GameObject newBullet = Instantiate(bulletPrefab, spawnPosition, cameraTransform.rotation);
        newBullet.GetComponent<Rigidbody>().AddForce(direction * bulletSpeed, ForceMode.VelocityChange);

        Destroy(newBullet, 3f);
    }
}