using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class BoardNudge : MonoBehaviour
{
    [SerializeField] private float nudgeStrength = 50f;   // Plus haut = plus d'impact sur les balles
    [SerializeField] private float nudgeDuration = 0.1f;  // Durée du mouvement visuel
    [SerializeField] private InputActionReference nudgeAction;
    [SerializeField] private string ballTag = "Ball";     // Tag des balles (à définir dans Unity)

    private Vector3 originalPosition;
    private bool isNudging = false;

    private void OnEnable()
    {
        nudgeAction.action.performed += OnNudge;
    }

    private void OnDisable()
    {
        nudgeAction.action.performed -= OnNudge;
    }

    private void Start()
    {
        originalPosition = transform.position;
    }

    private void OnNudge(InputAction.CallbackContext context)
    {
        if (!isNudging)
            StartCoroutine(Nudge());
    }

    private IEnumerator Nudge()
    {
        isNudging = true;

        // 🔹 direction aléatoire mais cohérente
        Vector3 direction = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;

        // 🔹 déplace visuellement le plateau
        Vector3 targetPosition = originalPosition + direction * 0.1f;
        transform.position = targetPosition;

        // 🔹 ajoute une petite impulsion aux balles proches
        Rigidbody[] allBodies = FindObjectsOfType<Rigidbody>();
        foreach (var rb in allBodies)
        {
            if (rb.CompareTag(ballTag))
            {
                rb.AddForce(direction * nudgeStrength, ForceMode.Impulse);
            }
        }

        // 🔹 petit délai avant retour
        yield return new WaitForSeconds(nudgeDuration);
        transform.position = originalPosition;

        isNudging = false;
    }
}
