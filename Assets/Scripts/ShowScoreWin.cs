using UnityEngine;
using TMPro;

public class ShowScoreOnWin : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public GameObject winPanel;
    public TextMeshProUGUI panelScoreText;

    public void ShowWinPanel()
    {
        if (winPanel != null)
            winPanel.SetActive(true);

        if (scoreText != null && panelScoreText != null)
        {
            panelScoreText.text = scoreText.text;
        }
    }
}
