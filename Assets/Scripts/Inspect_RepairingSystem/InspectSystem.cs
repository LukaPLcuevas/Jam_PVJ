using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InspectSystem : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] Camera cam;
    [SerializeField] Transform inspectPivot;   
    [SerializeField] float rotationSpeed = 0.3f;
    Key exitKey = Key.E;

    [Header("Zoom")]
    [SerializeField] float startDistance = 1.2f;   
    [SerializeField] float zoomSpeed = 0.02f;
    [SerializeField] float minDistance = 0.5f;
    [SerializeField] float maxDistance = 2.5f;
    [SerializeField] float zoomSmoothing = 10f;
    
    [Header("Script References")]
    [SerializeField] CameraController cameraController;
    [SerializeField] PlayerController playerController;
    [SerializeField] DetectObject detectObject;
    [SerializeField] MissionList missionList;

    [Header("UI")]
    [SerializeField] TextMeshProUGUI inspectText;

    Vector2 previousMousePosition;
    float targetDistance;
    float currentDistance;
    Transform current;
    Transform originalParent;
    Vector3 originalPosition;
    Quaternion originalRotation;
    RepairingSystem currentRepair;

    Rigidbody playerRb;
    RigidbodyConstraints savedConstraints;
    float lastProgress;

    public bool isInspecting;

    // ---------------------------- TESTEO ----------------------------
    [SerializeField] Transform testItem;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        if (cameraController == null) cameraController = GetComponent<CameraController>();
        if (detectObject == null) detectObject = GetComponent<DetectObject>();
        if (playerController == null) playerController = GetComponentInParent<PlayerController>();
        if (missionList == null && detectObject != null) missionList = detectObject.listObjectives;

        playerRb = playerController.GetComponent<Rigidbody>();

        if (inspectText != null) inspectText.gameObject.SetActive(false);

        // ---------------------------- TESTEO ----------------------------
        if (testItem != null) Inspect(testItem);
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
        RefreshText();
    }

    public void Inspect(Transform item)
    {
        if (isInspecting) return;

        isInspecting = true;
        FreezePlayer(true);

        current = item;
        originalParent = item.parent;
        originalPosition = item.position;
        originalRotation = item.rotation;

        // La cámara queda congelada. Coloco el pivote en el mundo, al centro.
        currentDistance = Mathf.Clamp(startDistance, minDistance, maxDistance);
        targetDistance = currentDistance;
        inspectPivot.rotation = Quaternion.identity;
        PlacePivot();

        // Centro el modelo en el pivote para que gire por el centro.
        Bounds b = GetBounds(item);
        item.position += inspectPivot.position - b.center;
        item.SetParent(inspectPivot, true);

        currentRepair = item.GetComponentInChildren<RepairingSystem>();
        if (currentRepair != null) currentRepair.SetActive(true);

        lastProgress = -1f;
        if (inspectText != null)
        {
            inspectText.gameObject.SetActive(true);
            inspectText.text = "E para salir";
        }
    }

    void StopInspect()
    {
        if (!isInspecting) return;

        isInspecting = false;

        if (currentRepair != null)
        {
            currentRepair.SetActive(false);
            
            if (currentRepair.IsComplete())
            {
                currentRepair.FinishRepair();

                if (!currentRepair.counted)
                {
                    currentRepair.counted = true;
                    if (missionList != null) missionList.UpdateUI(currentRepair.missionKey);
                }
            }
        }

        current.SetParent(originalParent, true);
        current.position = originalPosition;
        current.rotation = originalRotation;

        current = null;
        currentRepair = null;

        if (inspectText != null) inspectText.gameObject.SetActive(false);
        FreezePlayer(false);
    }
    
    void FreezePlayer(bool freeze)
    {
        cameraController.canLook = !freeze;
        playerController.canMove = !freeze;
        detectObject.enabled = !freeze;

        if (freeze)
        {
            detectObject.detectText.SetActive(false);

            // Congelo el Rigidbody.
            playerRb.linearVelocity = Vector3.zero;
            savedConstraints = playerRb.constraints;
            playerRb.constraints = RigidbodyConstraints.FreezeAll;
        }
        else
        {
            playerRb.constraints = savedConstraints;
            playerRb.linearVelocity = Vector3.zero;
        }

        // Mouse libre para reparar. Al salir vuelve a bloquearse
        Cursor.lockState = freeze ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = freeze;
    }

    // Pone el pivote delante de la cámara, en el centro de la pantalla.
    void PlacePivot()
    {
        inspectPivot.position = cam.transform.position + cam.transform.forward * currentDistance;
    }

    void RefreshText()
    {
        if (inspectText == null || currentRepair == null) return;
        
        float progress = currentRepair.GetProgress();
        if (progress == lastProgress) return;
        lastProgress = progress;

        if (currentRepair.IsComplete()) inspectText.text = "¡Listo! Presiona E para terminar";
        else inspectText.text = $"Reparado: {Mathf.RoundToInt(progress * 100f)}%   (E para salir)";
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

            // Gira respecto a la cámara.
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
            targetDistance -= scroll * zoomSpeed;
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }

        float t = 1f - Mathf.Exp(-zoomSmoothing * Time.deltaTime);
        currentDistance = Mathf.Lerp(currentDistance, targetDistance, t);

        PlacePivot();
    }

    Bounds GetBounds(Transform t)
    {
        var renderers = t.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return new Bounds(t.position, Vector3.zero);
        }

        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        return b;
    }
}