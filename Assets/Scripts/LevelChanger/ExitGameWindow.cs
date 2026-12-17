using UnityEngine;
using UnityEngine.InputSystem;

public class ExitGameWindow : MonoBehaviour
{
    [Header("Scripts")] 
    [SerializeField] PlayerController playerController;
    [SerializeField] CameraController cameraController;
    [SerializeField] DetectObject detectObject;
    [SerializeField] DialogueManager dialogueManager;
    
    [Header("Canvas")] 
    [SerializeField] public bool isCanvasVisible;
    [SerializeField] CanvasGroup exitCanvasGroup;
    
    [Header("Inputs")] 
    [SerializeField] InputActionReference keyActionReference;
    
    void Start()
    {
        SetCanvasVisible(false);
    }
    
    private void OnEnable()
    {
        keyActionReference.action.started += OpenUI;
    }

    private void OnDisable()
    {
        keyActionReference.action.started -= OpenUI;
    }

    void OpenUI(InputAction.CallbackContext context)
    {
        isCanvasVisible = !isCanvasVisible;

        if (isCanvasVisible)
        {
            SetCanvasVisible(true);
            CanMove(false);
            Cursor.lockState = CursorLockMode.Confined;
            detectObject.SetPointerActive(false);
        }
        else
        {
            SetCanvasVisible(false);
            if (dialogueManager != null && dialogueManager.isInteractionVisible)
            {
                CanMove(false);
                Cursor.lockState = CursorLockMode.Locked;
                detectObject.SetPointerActive(false);
            }
            else
            {
                CanMove(true);
                Cursor.lockState = CursorLockMode.Locked;
                detectObject.SetPointerActive(true);
            }
        }
    }
    
    public void SetCanvasVisible(bool visible)
    {
        exitCanvasGroup.alpha = visible ? 1f : 0f; 
        exitCanvasGroup.interactable = visible; 
        exitCanvasGroup.blocksRaycasts = visible; 
    }

    public void CanMove(bool canMove)
    {
        cameraController.canLook = canMove;
        playerController.SetCanMove(canMove);
    }
}
