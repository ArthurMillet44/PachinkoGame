using UnityEngine;
using TMPro;

public class RestartGameUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI ballValue;
    public GameObject winPanel;

    public void OnRestartButtonClicked()
    {
        if (scoreText != null)
            scoreText.text = "000";

        if (ballValue != null)
            ballValue.text = "00";

        if (winPanel != null)
            winPanel.SetActive(false);

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(0.2f, 26f, -27.8f);
            mainCamera.transform.rotation = Quaternion.Euler(24.63f, 2.543f, 2.488f);
        }
    }
}
