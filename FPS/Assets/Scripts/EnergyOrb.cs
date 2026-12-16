using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class EnergyOrb : MonoBehaviour
{
    [SerializeField] private ParticleSystem impactEffect;

    private SphereCollider sphere;
    private Material glow;

    public void Launch(Collider owner, Vector3 velocity)
    {
        Rigidbody body = GetComponent<Rigidbody>();
        sphere = GetComponent<SphereCollider>();
        Physics.IgnoreCollision(sphere, owner);
        body.linearVelocity = velocity;

        glow = GetComponent<Renderer>().material;
        glow.EnableKeyword("_EMISSION");
        glow.SetColor("_EmissionColor", new Color(0.05f, 2f, 4f));
        Destroy(gameObject, 6f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!sphere.enabled) return;


        sphere.enabled = false;
        ContactPoint contact = collision.GetContact(0);

        Rigidbody target = collision.rigidbody;

        if (target != null)
        {
            Debug.Log($"Contact: {contact.point}");
            Debug.Log($"Center: {target.worldCenterOfMass}");
            Debug.Log($"Impulse: {collision.impulse}");
            Debug.Log($"Angular velocity: {target.angularVelocity}");
        }

        Instantiate(impactEffect, contact.point, Quaternion.LookRotation(contact.normal));
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        Destroy(glow);
    }
}
