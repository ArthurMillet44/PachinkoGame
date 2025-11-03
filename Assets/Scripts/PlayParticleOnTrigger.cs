using UnityEngine;

public class PlayParticleOnTrigger : MonoBehaviour
{
    public GameObject particlePrefab;
    void OnTriggerEnter(Collider other)
    {
        if (particlePrefab == null) return;

        Vector3 spawnPosition = other.bounds.center;

        GameObject particles = Instantiate(particlePrefab,spawnPosition, Quaternion.identity);

        ParticleSystem ps = particles.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Play();
        }

        Destroy(particles, ps.main.duration + ps.main.startLifetime.constantMax);      
    }
}
