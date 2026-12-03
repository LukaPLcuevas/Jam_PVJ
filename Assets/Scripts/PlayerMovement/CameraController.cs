using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] InputActionReference lookActionReference;
    
    [Header("Movement")]
    [SerializeField] private float mouseSensitivity = 20f;
    private float clampRotation = 80f;
    private float xRotation;
    public bool canLook = true;
    
    [Header("References")]
    [SerializeField] private Transform playerBody;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; //esto es para ocultar el mouse
    }
    void Update()
    {
        if (canLook)
        {
            Vector2 lookInput = lookActionReference.action.ReadValue<Vector2>(); //guardamos cuanto se movio el mouse 
            float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime; //para despues multiplicarlo por la sensitividad, es la misma logica que el moviemiento
            float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;
                   
            xRotation -= mouseY; //se aplica el movimiento
            xRotation = Mathf.Clamp(xRotation, -clampRotation, clampRotation); //se limita el movimiento
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); //transforma el mov en rotacion
                   
            playerBody.Rotate(Vector3.up * mouseX); //rota el cuerpo del player con el mouse(en su eje y) asi puede avanzar hacia donde mire 
        }
    }
}
