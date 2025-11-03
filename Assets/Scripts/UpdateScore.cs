using UnityEngine;
using TMPro;

public class UpdateScore : MonoBehaviour
{
    
    public TextMeshProUGUI scoreText;
    public int points;

    void OnTriggerEnter(Collider other)
    {
        int currentScore = int.Parse(scoreText.text);
        currentScore += points;
        scoreText.text = currentScore.ToString();
    }
}
