using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class character_controller : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    private Camera playerCamera;

    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float minPitch = -85f;
    [SerializeField] private float maxPitch = 85f;
    [SerializeField] private bool lockCursor = true;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float pushForce = 2f;

    private MyActions controls;
    private CharacterController controller;
    private Vector2 moveInput;
    private float pitch;
    float targetFOV = 60f;

    public float jumpInitialVelocity = 3f;
    public float maxJumpHoldTime = 0.6f;
    public float jumpHoldAcceleration = 12f;
    public float jumpReleaseMultiplier = 0.4f;
    public float gravity = -20f;

    private float verticalVelocity = 0f;
    private float jumpHoldTimer = 0f;
    private bool isJumping = false;

    public float additionalRunSpeed = 2.0f;
    private bool isRunning = false;

    private void Awake()
    {
        controls = new MyActions();
        controller = GetComponent<CharacterController>();
        Camera playerCamera = cameraTransform.gameObject.GetComponent<Camera>();
    }

    private void Start()
    {
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnEnable()
    {
        controls.CharacterController.Enable();
        controls.CharacterController.Movement.performed += OnMove;
        controls.CharacterController.Movement.canceled += OnMove;

        controls.CharacterController.Jump.started += OnJumpStart;
        controls.CharacterController.Jump.canceled += OnJumpStop;

        controls.CharacterController.Run.started += OnRunStart;
        controls.CharacterController.Run.canceled += OnRunStop;
    }

    private void OnDisable()
    {
        controls.CharacterController.Movement.performed -= OnMove;
        controls.CharacterController.Movement.canceled -= OnMove;

        controls.CharacterController.Jump.started -= OnJumpStart;
        controls.CharacterController.Jump.canceled -= OnJumpStop;

        controls.CharacterController.Run.started -= OnRunStart;
        controls.CharacterController.Run.canceled -= OnRunStop;

        controls.CharacterController.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        HandleLook();
        HandleMovement();

        Camera camera = cameraTransform.gameObject.GetComponent<Camera>();
        camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, targetFOV, 5f * Time.deltaTime);
    }

    private void HandleLook()
    {
        if (Mouse.current == null || cameraTransform == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity;

        // Horizontal rotation
        transform.Rotate(Vector3.up * delta.x);

        // Vertical rotation
        pitch -= delta.y;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Press Escape to free the cursor
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void HandleMovement()
    {
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);
        movement = transform.TransformDirection(movement) * (moveSpeed + UpdateRun());

        // Ground detection
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
            isJumping = false;
        }

        UpdateJump();

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        if (rb == null || rb.isKinematic) return;

        if (hit.moveDirection.y < -0.3f) return;

        // Only push horizontally
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        rb.AddForce(pushDir * pushForce, ForceMode.Force);
    }

    private void OnJumpStart(InputAction.CallbackContext context)
    {
        if (!controller.isGrounded) return;

        isJumping = true;
        jumpHoldTimer = 0f;
        verticalVelocity = jumpInitialVelocity;
    }

    private void UpdateJump()
    {
        if (!isJumping) return;

        if (jumpHoldTimer < maxJumpHoldTime)
        {
            float t = jumpHoldTimer / maxJumpHoldTime;

            float acceleration = jumpHoldAcceleration * (1f - t) * (1f - t);

            verticalVelocity += acceleration * Time.deltaTime;
            jumpHoldTimer += Time.deltaTime;
        }
    }

    private void OnJumpStop(InputAction.CallbackContext context)
    {
        if (verticalVelocity > 0f)
        {
            verticalVelocity *= jumpReleaseMultiplier;
        }

        isJumping = false;
    }

    private float UpdateRun()
    {
        if (isRunning)
        {
            return additionalRunSpeed;
        }

        return 0.0f;
    }

    private void OnRunStart(InputAction.CallbackContext context)
    {
        targetFOV = 90f;
        isRunning = true;
    }

    private void OnRunStop(InputAction.CallbackContext context)
    {
        targetFOV = 60f;
        isRunning = false;
    }

}