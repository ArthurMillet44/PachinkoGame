using UnityEngine;

public class UpgradeBounce : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        Vector3 normal = collision.contacts[0].normal;
        rb.AddForce(normal * 3f, ForceMode.VelocityChange);     
    }
}   