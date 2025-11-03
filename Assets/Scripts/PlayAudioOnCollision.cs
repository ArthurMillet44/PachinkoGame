using UnityEngine;

public class PlayAudioOnCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        GetComponent<AudioSource>().Play();
    }
}