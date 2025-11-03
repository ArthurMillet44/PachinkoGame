using UnityEngine;
using TMPro;
using System.Collections;
public class DestroyBallOnTrigger : MonoBehaviour
{
    public TextMeshProUGUI ballCountText;
    public GameObject winPanel;

    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI currentScoreText;

    public TextMeshProUGUI increaseScoreObjective;
    public TextMeshProUGUI get200Score;
    public TextMeshProUGUI get200ScoreIn5Balls;
    public TextMeshProUGUI getMaxScore;
    public AudioSource ObjectiveCompleteSound;

    void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        StartCoroutine(DestroyAndUpdate(other.gameObject));
    }

    IEnumerator DestroyAndUpdate(GameObject ball)
    {
        yield return new WaitForSeconds(0.1f);
        Destroy(ball);

        if (ballCountText == null) yield break;

        if (int.TryParse(ballCountText.text, out int currentCount))
        {
            currentCount = Mathf.Max(0, currentCount - 1);
            ballCountText.text = currentCount.ToString();

            if (currentCount == 0 && winPanel != null)
            {
                ShowScoreOnWin showScoreScript = winPanel.GetComponent<ShowScoreOnWin>();
                if (showScoreScript != null)
                    showScoreScript.ShowWinPanel();
                ballCountText.text = 10.ToString();
                int.TryParse(currentScoreText.text, out int currentScore);
                int.TryParse(bestScoreText.text, out int bestScore);
                if (currentScore == 500)
                {
                    getMaxScore.color = Color.gray;
                    ObjectiveCompleteSound.Play();
                }

                if (currentCount <= 5 && currentScore >= 150)
                {
                    get200ScoreIn5Balls.color = Color.gray;
                    ObjectiveCompleteSound.Play();
                }

                if (currentScore >= 200)
                {
                    get200Score.color = Color.gray;
                    ObjectiveCompleteSound.Play();
                }

                if (currentScore > bestScore)
                {
                    bestScoreText.text = currentScoreText.text;
                    PlayerPrefs.SetInt("BestScore", currentScore);
                    if (bestScore != 0)
                    {
                        increaseScoreObjective.color = Color.gray;
                        ObjectiveCompleteSound.Play();
                    }
                }

                        
            }
        }
    }
}
