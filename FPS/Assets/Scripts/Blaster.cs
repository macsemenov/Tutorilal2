using UnityEngine;
using UnityEngine.InputSystem;

public class Blaster : MonoBehaviour
{
    [SerializeField] private InputActionAsset controls;
    [SerializeField] private Transform view;
    [SerializeField] private Transform muzzle;
    [SerializeField] private EnergyOrb projectile;
    [SerializeField] private float speed = 9f;

    private InputAction fire;
    private CharacterController owner;
    private bool ready;

    private void Awake()
    {
        owner = GetComponent<CharacterController>();
        // FpsController enables the shared Player map.
        fire = controls.FindAction("Player/Fire", true);
    }

    private void LateUpdate()
    {
        // The click that returns focus to the game should not fire.
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            ready = false;
            return;
        }

        if (ready && fire.WasPressedThisFrame())
            Shoot();

        ready = true;
    }

    private void Shoot()
    {
        // The ray only selects an aim point. The orb handles collisions.
        Vector3 aim = view.position + view.forward * 50f;
        if (Physics.Raycast(view.position, view.forward, out RaycastHit hit,
                50f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            aim = hit.point;

        Vector3 start = muzzle.position;
        // Keep the orb on our side of a nearby wall.
        if (Physics.Linecast(view.position, start, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore))
            start = view.position;

        EnergyOrb orb = Instantiate(projectile, start, Quaternion.identity);
        orb.Launch(owner, (aim - start).normalized * speed);
    }
}
