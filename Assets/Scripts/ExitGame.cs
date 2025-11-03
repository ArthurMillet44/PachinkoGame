using UnityEngine;
using UnityEngine.InputSystem;

public class ExitGame : MonoBehaviour
{
    public InputActionReference exitActionRef;

    // Update is called once per frame
    void Update()
    {
        exitActionRef.action.performed += OnExit;
    }

    private void OnExit(InputAction.CallbackContext context)
    {
        Debug.Log("Test");
        Application.Quit();
    }
}
