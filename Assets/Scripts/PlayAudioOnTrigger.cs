using UnityEngine;

public class PlayAudioOnTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        GetComponent<AudioSource>().Play();
    }
}
