using UnityEngine;

public class ParticleOnCollision : MonoBehaviour
{
    public GameObject particlePrefab;

    void OnCollisionEnter(Collision collision)
    {
        if (particlePrefab == null) return;

        ContactPoint contact = collision.contacts[0];
        GameObject particles = Instantiate(particlePrefab, contact.point, Quaternion.identity);

        ParticleSystem ps = particles.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Play();
        }

        Destroy(particles, ps.main.duration + ps.main.startLifetime.constantMax);
    }
}
