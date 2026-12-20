using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BombObject : MonoBehaviour
{
    private float explosionForce = 5000f;
    private float explosionRadius = 5f;
    private float explosionDuration = 3f;

    void Start()
    {
        Invoke("Explode", explosionDuration);
    }

    void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in colliders)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null && hit.GetComponent<MatchObject>() != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }
        }
        Destroy(gameObject);
    }
}
