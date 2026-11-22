using TMPro;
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
    [SerializeField] TextMeshProUGUI progressText;
    [SerializeField] TextMeshProUGUI exitText;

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

        // Los textos empiezan ocultos.
        if (progressText != null) progressText.gameObject.SetActive(false);
        if (exitText != null) exitText.gameObject.SetActive(false);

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

        // Texto de progreso
        if (progressText != null && currentRepair != null)
            progressText.text = $"Reparado: {currentRepair.RepairedPercent * 100f:0}%";

        // Aviso de salida: aparece al llegar al porcentaje mínimo
        if (exitText != null && currentRepair != null)
            exitText.gameObject.SetActive(currentRepair.IsRepairedEnough);

        HandleRotation(mouse);
        HandleZoom(mouse);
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

        if (progressText != null) progressText.gameObject.SetActive(true);
    }

    void StopInspect()
    {
        if (!isInspecting) return;

        // Si hay algo que reparar y no se llegó al mínimo, no deja salir.
        if (currentRepair != null && !currentRepair.IsRepairedEnough)
        {
            Debug.Log("Falta llegar al mínimo");
            return;
        }

        isInspecting = false;

        if (progressText != null) progressText.gameObject.SetActive(false);
        if (exitText != null) exitText.gameObject.SetActive(false);

        if (currentRepair != null)
        {
            currentRepair.SetActive(false);
            currentRepair.FinishRepair();

            if (!currentRepair.counted)
            {
                currentRepair.counted = true;
                if (missionList != null) missionList.UpdateUI(currentRepair.missionKey);
            }
        }

        current.SetParent(originalParent, true);
        current.position = originalPosition;
        current.rotation = originalRotation;

        current = null;
        currentRepair = null;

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

        // Mouse libre para reparar. Al salir vuelve a bloquearse.
        Cursor.lockState = freeze ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = freeze;
    }

    // Pone el pivote delante de la cámara, en el centro de la pantalla.
    void PlacePivot()
    {
        inspectPivot.position = cam.transform.position + cam.transform.forward * currentDistance;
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