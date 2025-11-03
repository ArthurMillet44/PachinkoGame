using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DropBall : MonoBehaviour
{
    public GameObject dropSkullPrefab;
    public InputActionReference dropActionRef;
    public Camera mainCamera;
    public TextMeshProUGUI ballNumberText;

    public int maxBalls = 10;

    void OnEnable()
    {
        dropActionRef.action.performed += DropSkull;
    }

    void OnDisable()
    {
        dropActionRef.action.performed -= DropSkull;
    }

    private void DropSkull(InputAction.CallbackContext _obj)
    {
        // Récupère la valeur actuelle du texte
        int currentBallCount = int.Parse(ballNumberText.text);

        if (currentBallCount >= maxBalls) return;

        GameObject skull = Instantiate(
            dropSkullPrefab,
            transform.position + (Vector3.down * 1.0f),
            dropSkullPrefab.transform.rotation
        );

        currentBallCount++;
        ballNumberText.text = currentBallCount.ToString("00");

        FollowBall followScript = mainCamera.GetComponent<FollowBall>();
        if (followScript != null)
        {
            followScript.targetBall = skull.transform;
        }
    }
}
