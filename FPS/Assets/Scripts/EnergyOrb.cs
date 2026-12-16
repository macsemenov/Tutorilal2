using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class EnergyOrb : MonoBehaviour
{
    [SerializeField] private ParticleSystem impactEffect;

    private SphereCollider sphere;

    public void Launch(Collider owner, Vector3 velocity)
    {
        Rigidbody body = GetComponent<Rigidbody>();
        sphere = GetComponent<SphereCollider>();
        Physics.IgnoreCollision(sphere, owner);
        body.linearVelocity = velocity;

        Destroy(gameObject, 6f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!sphere.enabled) return;

        sphere.enabled = false;
        ContactPoint contact = collision.GetContact(0);

        Instantiate(impactEffect, contact.point, Quaternion.LookRotation(contact.normal));
        Destroy(gameObject);
    }
}
