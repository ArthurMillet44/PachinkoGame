using UnityEngine;
using System.Collections;

public class UpgradeScale : MonoBehaviour
{
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void OnCollisionEnter(Collision collision)
    {
        transform.localScale *= 1.2f;
        StartCoroutine(ResetScaleAfterDelay(0.5f));
    }

    IEnumerator ResetScaleAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        transform.localScale = originalScale;
    }
}
