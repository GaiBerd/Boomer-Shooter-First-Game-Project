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

            // 1. Try to find the KCC Example Controller
            var kccController = hit.GetComponent<ExampleCharacterController>();

            if (kccController != null)
            {
                Vector3 dir = hit.transform.position - transform.position;
                float proximity = 1f - (dir.magnitude / explosionRadius);

                // Boost the Y slightly so the player actually "pops" into the air
                dir.y += 0.5f;

                Vector3 explosionVel = dir.normalized * (explosionForce * proximity);
                kccController.AddExplosionVelocity(explosionVel);
            }

            // 2. Standard Rigidbody support for boxes/barrels
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce * 20f, transform.position, explosionRadius);
            }
        }

        //if (explosionEffect) Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    

}

