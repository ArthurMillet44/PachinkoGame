using UnityEngine;
using UnityEngine.InputSystem;

public class FollowBall : MonoBehaviour
{
    public Transform targetBall;
    public Transform specialView; // ton GameObject pour la 2e vue
    public Vector3 followOffset = new Vector3(0, 5f, -3f);
    public float followSpeed = 6f;
    public float cameraXRotation = 70f;

    public InputActionReference toggleCameraAction;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private int cameraMode = 0; // 0 = follow, 1 = special, 2 = initial

    void OnEnable()
    {
        toggleCameraAction.action.performed += OnToggleCamera;
        toggleCameraAction.action.Enable();
    }

    void OnDisable()
    {
        toggleCameraAction.action.performed -= OnToggleCamera;
        toggleCameraAction.action.Disable();
    }

    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    void LateUpdate()
    {
        switch (cameraMode)
        {
            case 0: // Suivi de la balle
                if (targetBall != null)
                {
                    transform.rotation = Quaternion.Euler(cameraXRotation, 0f, 0f);
                    Vector3 desiredPos = targetBall.position + followOffset;
                    transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);
                }
                break;

            case 1: // Vue spéciale
                if (specialView != null)
                {
                    transform.position = Vector3.Lerp(transform.position, specialView.position, followSpeed * Time.deltaTime);
                    transform.rotation = Quaternion.Lerp(transform.rotation, specialView.rotation, followSpeed * Time.deltaTime);
                }
                break;

            case 2: // Vue initiale
                transform.position = Vector3.Lerp(transform.position, initialPosition, followSpeed * Time.deltaTime);
                transform.rotation = Quaternion.Lerp(transform.rotation, initialRotation, followSpeed * Time.deltaTime);
                break;
        }
    }

    private void OnToggleCamera(InputAction.CallbackContext ctx)
    {
        cameraMode = (cameraMode + 1) % 3;
    }
}
