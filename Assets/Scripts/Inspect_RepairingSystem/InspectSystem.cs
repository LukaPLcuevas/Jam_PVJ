using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InspectSystem : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] Camera cam;
    [SerializeField] Transform inspectPivot;
    [SerializeField] float rotationSpeed = 0.3f;
    Key exitKey = Key.E;

    [Header("Zoom")]
    [SerializeField] float zoomSpeed = 0.02f;  
    [SerializeField] float minDistance = 0.8f;
    [SerializeField] float maxDistance = 3f; 
    [SerializeField] float zoomSmoothing = 10f;
    
    Vector2 previousMousePosition;
    float targetDistance;
    Vector3 pivotDefaultLocalPosition;
    Transform current;
    Transform originalParent;
    Vector3 originalPosition;
    Quaternion originalRotation;
    RepairingSystem currentRepair;
    
    bool isInspecting;
    // ---------------------------- TESTEO ----------------------------
    [SerializeField] Transform testItem; 

    void Start()
    {
        if (cam == null)
        {
            cam = Camera.main;
        }
        
        pivotDefaultLocalPosition = inspectPivot.localPosition;
        
        // ---------------------------- TESTEO ----------------------------
        if (testItem != null)
        {
            Inspect(testItem);
        }
    }
    
    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !isInspecting) return;

        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard[exitKey].wasPressedThisFrame)
        {
            StopInspect();
            return;
        }

        HandleRotation(mouse);
        HandleZoom(mouse);
    }


    public void Inspect(Transform item)
    {
        if (isInspecting)
        {
            return;
        }
        
        isInspecting = true;
        
        current = item;
        originalParent = item.parent;
        originalPosition = item.position;
        originalRotation = item.rotation;
        
        inspectPivot.localPosition = pivotDefaultLocalPosition;
        inspectPivot.localRotation = Quaternion.identity;
        
        Bounds b = GetBounds(item);
        item.position += inspectPivot.position - b.center;
        item.SetParent(inspectPivot, true);
        
        targetDistance = Vector3.Distance(cam.transform.position, inspectPivot.position);
        
        currentRepair = item.GetComponentInChildren<RepairingSystem>();
        
        if (currentRepair != null)
        {
            currentRepair.SetActive(true);
        }
    }

    void StopInspect()
    {
        if (!isInspecting)
        {
            return;
        }
        
        isInspecting = false;

        if (currentRepair != null)
        {
            currentRepair.SetActive(false);
        }
        
        current.SetParent(originalParent, true);
        current.position = originalPosition;
        current.rotation = originalRotation;

        current = null;
        currentRepair = null;
    }
    void HandleRotation(Mouse mouse)
    {
        if (mouse.rightButton.wasPressedThisFrame)
        {
            previousMousePosition = mouse.position.ReadValue();
        }

        if (mouse.rightButton.isPressed)
        {
            Vector2 currentMousePosition = mouse.position.ReadValue();
            Vector2 delta = currentMousePosition - previousMousePosition;

            // Gira respecto a la cámara, así "derecha" siempre es derecha.
            inspectPivot.Rotate(cam.transform.up, -delta.x * rotationSpeed, Space.World);
            inspectPivot.Rotate(cam.transform.right, delta.y * rotationSpeed, Space.World);

            previousMousePosition = currentMousePosition;
        }
    }

    void HandleZoom(Mouse mouse)
    {
        float scroll = mouse.scroll.ReadValue().y;

        if (scroll != 0f)
        {
            targetDistance -= scroll * zoomSpeed;    // rueda hacia arriba = acercar
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }

        // Mover el pivote sobre la línea cámara -> pivote, con suavizado
        Vector3 camPos = cam.transform.position;
        Vector3 dir = (inspectPivot.position - camPos).normalized;
        float currentDistance = Vector3.Distance(camPos, inspectPivot.position);

        float t = 1f - Mathf.Exp(-zoomSmoothing * Time.deltaTime);
        float newDistance = Mathf.Lerp(currentDistance, targetDistance, t);

        inspectPivot.position = camPos + dir * newDistance;
    }
    Bounds GetBounds(Transform transform)
    {
        
        // Junta los renderers del objeto y sus hijos. Si no hay, devuelve una caja vacía.
        var renderers = transform.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return new Bounds(transform.position, Vector3.zero);
        }

        // Empieza con la caja del primero y la agranda para que abarque a todos.
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        return b;
    }
}
