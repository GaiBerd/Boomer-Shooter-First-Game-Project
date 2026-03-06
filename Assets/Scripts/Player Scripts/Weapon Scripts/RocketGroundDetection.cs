using KinematicCharacterController.Examples;
using UnityEngine;

public class ManualExplosion : MonoBehaviour
{
    public float explosionRadius = 5f;
    public float explosionForce = 700f; 

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) return;
        Explode();
    }

    void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider hit in colliders)
        {
            var health = hit.GetComponentInParent<Health>();
            if (health != null && hit.gameObject.CompareTag("Enemy"))
            {
                health.TakeDamage(1); // Apply damage to the health component
            }

            var kccController = hit.GetComponent<ExampleCharacterController>();
            if (kccController != null)
            {
                // Calculate direction from explosion to player center
                Vector3 dir = hit.transform.position - transform.position;
                float distance = dir.magnitude;

                // Normalize proximity (1 at center, 0 at edge)
                float proximity = Mathf.Clamp01(1f - (distance / explosionRadius));

                // THE SECRET SAUCE: 
                // We want the force to be mostly UP if the player is near the explosion
                // This creates the "Rocket Jump" effect.
                dir.y += 0.8f; // Increase the vertical bias
                dir = dir.normalized;

                // Apply the force scaled by proximity
                // We use a high multiplier because KCC impulses need to be strong
                Vector3 explosionVel = dir * (explosionForce * proximity);

                kccController.AddExplosionVelocity(explosionVel);
            }

            // Standard physics for props
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null && !hit.CompareTag("Player"))
            {
                rb.AddExplosionForce(explosionForce * 10f, transform.position, explosionRadius);
            }
        }

        Destroy(gameObject);
    }



}

