using UnityEngine;
using TMPro;

public class DestroyBallOnTriggerTerrain : MonoBehaviour
{
    public TextMeshProUGUI ballCountText;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("ballCountText" + ballCountText.text);
        int.TryParse(ballCountText.text, out int currentCount);
        Debug.Log("currentCount" + currentCount);
        currentCount--;
        Debug.Log("currentCount" + currentCount);
        ballCountText.text = currentCount.ToString();
        Debug.Log("ballCountText" + ballCountText.text);
        Destroy(other.gameObject);
    }
}
