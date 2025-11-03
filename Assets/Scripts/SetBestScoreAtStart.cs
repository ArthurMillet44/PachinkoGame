using UnityEngine;
using System.Collections;
using TMPro;

public class SetBestScoreAtStart : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bestScoreText.text = PlayerPrefs.GetInt("BestScore", 000).ToString();
    }
}
