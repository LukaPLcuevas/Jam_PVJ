using UnityEngine;
using UnityEngine.InputSystem;

public class InspectSystem : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] Transform objectToInspect;
    [SerializeField] float rotationSpeed = 100f;

    [Header("Zoom")]
    [SerializeField] float zoomSpeed = 0.02f;   // sensibilidad de la rueda
    [Tooltip("Lo más cerca que puede estar")]
    [SerializeField] float minDistance = 0.8f;
    [SerializeField] float maxDistance = 3f;     // lo más lejos
    [SerializeField] float zoomSmoothing = 10f;

    Vector2 previousMousePosition;
    float targetDistance;

    void Start()
    {
        targetDistance = Vector3.Distance(cam.transform.position, objectToInspect.position);
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        HandleRotation(mouse);
        HandleZoom(mouse);
    }

    void HandleRotation(Mouse mouse)
    {
        // Clic derecho gira; el izquierdo queda libre para reparar
        if (mouse.rightButton.wasPressedThisFrame)
        {
            previousMousePosition = mouse.position.ReadValue();
        }

        if (mouse.rightButton.isPressed)
        {
            Vector2 currentMousePosition = mouse.position.ReadValue();
            Vector2 deltaMousePosition = currentMousePosition - previousMousePosition;

            float rotationX = deltaMousePosition.y * rotationSpeed * Time.deltaTime;
            float rotationY = deltaMousePosition.x * rotationSpeed * Time.deltaTime;

            Quaternion rotation = Quaternion.Euler(rotationX, rotationY, 0);
            objectToInspect.rotation = rotation * objectToInspect.rotation;

            previousMousePosition = currentMousePosition;
        }
    }

    void HandleZoom(Mouse mouse)
    {
        float scroll = mouse.scroll.ReadValue().y;   // ~120 por "click" de rueda

        if (scroll != 0f)
        {
            targetDistance -= scroll * zoomSpeed;    // rueda hacia arriba = acercar
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }

        // Mover el objeto sobre la línea cámara -> objeto, con suavizado
        Vector3 camPos = cam.transform.position;
        Vector3 dir = (objectToInspect.position - camPos).normalized;
        float currentDistance = Vector3.Distance(camPos, objectToInspect.position);
        float newDistance = Mathf.Lerp(currentDistance, targetDistance, zoomSmoothing * Time.deltaTime);

        objectToInspect.position = camPos + dir * newDistance;
    }
}
