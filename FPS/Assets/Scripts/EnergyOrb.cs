using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class EnergyOrb : MonoBehaviour
{
    private Rigidbody body;
    private SphereCollider sphere;
    private Material glow;

    public void Launch(Collider owner, Vector3 velocity)
    {
        body = GetComponent<Rigidbody>();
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
        body.isKinematic = true;
        StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        glow.SetColor("_EmissionColor", new Color(4f, 1.4f, 0.1f));
        Vector3 size = transform.localScale;
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.16f)
        {
            transform.localScale = size * Mathf.Lerp(1.8f, 0f, t);
            yield return null;
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (glow != null) Destroy(glow);
    }
}
