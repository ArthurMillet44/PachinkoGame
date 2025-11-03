using UnityEngine;

public class ToggleCommandes : MonoBehaviour
{
    public GameObject panelCommandes;

    public void Toggle()
    {
        panelCommandes.SetActive(!panelCommandes.activeSelf);
    }
}
