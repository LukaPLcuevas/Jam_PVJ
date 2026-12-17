using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;

public enum Names
{
    Yo,
    Pablo,
    Placeholder2,
    Joaquin,
    Placeholder4,
    Kass,
}

[System.Serializable]
public class DialogueWithEvent
{
    public Sprite characterIcon;
    public Names names;
    [TextArea (3, 10)] public string dialogue;
}

public class DialogueManager : MonoBehaviour
{
    [Header("Scripts")] 
    [SerializeField] PlayerController playerController;
    [SerializeField] CameraController cameraController;
    [SerializeField] DetectObject detectObject;
    [SerializeField] ExitGameWindow exitGameWindow;
    
    [Header("Canvas")] 
    [SerializeField] public bool isInteractionVisible;
    [SerializeField] CanvasGroup interactionCanvasGroup;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI interactionText;
    public Image characterIconUI;
    [SerializeField] GameObject gameUI;
    
    [Header("Dialogues")] 
    [SerializeField] Dialogues dialogues;
    public Queue<DialogueWithEvent> dialogueQueue = new Queue<DialogueWithEvent>();
    
    [Header("Inputs")] 
    [SerializeField] InputActionReference nextActionReference;


    private void Awake()
    {
        CanMove(false);
    }

    private void OnEnable()
    {
        nextActionReference.action.started += NextTextInteraction;
    }

    private void OnDisable()
    {
        nextActionReference.action.started -= NextTextInteraction;
    }

    private void Start()
    {
        if (dialogues != null && dialogues.dialogueList.Count > 0)
        {
            ShowTextInteraction(dialogues.dialogueList);
        }
        else
        {
            CanMove(true);
        }
    }

    public void ShowTextInteraction(List<DialogueWithEvent> dialogueWithEvent) //recibe una lista de strings con dialogos
    {
        if (isInteractionVisible) return;
        isInteractionVisible = true;
        gameUI.SetActive(false);
        detectObject.SetPointerActive(false);
        
        dialogueQueue.Clear();
        foreach (DialogueWithEvent dialogue in dialogueWithEvent)
        {
            dialogueQueue.Enqueue(dialogue); //se los agregamos
        }
        
        UpdateUI(dialogueQueue.Peek());
        SetCanvasVisible(true);
    }

    void NextTextInteraction(InputAction.CallbackContext context)
    {
        if (dialogueQueue.Count == 0 || exitGameWindow.isCanvasVisible) return;
        dialogueQueue.Dequeue();//ahora el siguiente dialogo es el 0

        if (dialogueQueue.Count > 0)
        {
            UpdateUI(dialogueQueue.Peek());//y actualizamos la ui
        }
        else
        {
            HideInteraction();
        }
    }

    public void HideInteraction()
    {
        isInteractionVisible = false;
        SetCanvasVisible(false);
        gameUI.SetActive(true);
        detectObject.SetPointerActive(true);
        
        CanMove(true);
    }

    private void UpdateUI(DialogueWithEvent actualDialogue)
    {
        interactionText.text = actualDialogue.dialogue;
        nameText.text = actualDialogue.names.ToString();
        characterIconUI.sprite = actualDialogue.characterIcon;
        characterIconUI.rectTransform.DOShakePosition(0.2f, new Vector3(12f, 3f, 0f), 18, 45, false, true);
    }
    
    public void SetCanvasVisible(bool visible)
    {
        interactionCanvasGroup.alpha = visible ? 1f : 0f; //el alfa es visible? si=1, no=0, para esconder el panel
        interactionCanvasGroup.interactable = visible; //que el panel sea interactuable
        interactionCanvasGroup.blocksRaycasts = visible; //que bloquee el raycast del fondo
    }
    
    public void CanMove(bool canMove)
    {
        cameraController.canLook = canMove;
        playerController.canMove = canMove;
    }
}