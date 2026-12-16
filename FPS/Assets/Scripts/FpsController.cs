using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FpsController : MonoBehaviour
{
    [SerializeField] private InputActionAsset controls;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private GameObject crosshair;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -20f;

    [Header("Look")]
    [SerializeField] private float sensitivity = 0.1f;

    private CharacterController controller;
    private InputActionMap player;
    private InputAction move, look, sprint, jump;
    private float verticalSpeed;
    private float pitch;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        player = controls.FindActionMap("Player", true);
        move = player.FindAction("Move", true);
        look = player.FindAction("Look", true);
        sprint = player.FindAction("Sprint", true);
        jump = player.FindAction("Jump", true);
    }

    private void Start()
    {
        player.Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }

    //private void OnDisable()
    //{
    //    player.Disable();
    //    crosshair.SetActive(false);
    //    Cursor.lockState = CursorLockMode.None;
    //}

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Look();
        }

        bool locked = Cursor.lockState == CursorLockMode.Locked;
        if (crosshair.activeSelf != locked)
            crosshair.SetActive(locked);
        Move();
    }

    private void Look()
    {
        // Mouse delta already measures movement over this frame.
        Vector2 delta = look.ReadValue<Vector2>() * sensitivity;
        transform.Rotate(0f, delta.x, 0f);

        pitch = Mathf.Clamp(pitch - delta.y, -85f, 85f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move()
    {
        bool locked = Cursor.lockState == CursorLockMode.Locked;
        Vector2 input = locked ? move.ReadValue<Vector2>() : Vector2.zero;
        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        float speed = sprint.IsPressed() ? sprintSpeed : walkSpeed;

        if (controller.isGrounded && verticalSpeed <= 0f)
        {
            verticalSpeed = -2f;
            if (locked && jump.WasPressedThisFrame())
                verticalSpeed = Mathf.Sqrt(-2f * gravity * jumpHeight);
        }

        verticalSpeed += gravity * Time.deltaTime;
        Vector3 velocity = direction * speed + Vector3.up * verticalSpeed;
        CollisionFlags hits = controller.Move(velocity * Time.deltaTime);

        if ((hits & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;
    }
}
