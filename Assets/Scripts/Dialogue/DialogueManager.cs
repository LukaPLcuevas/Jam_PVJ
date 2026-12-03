using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;

public enum Names
{
    Yo,
    Placehloder,
    Placeholder2,
    Placeholder3,
    Placeholder4,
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
    
    [Header("Canvas")] 
    [SerializeField] bool isInteractionVisible;
    [SerializeField] CanvasGroup interactionCanvasGroup;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI interactionText;
    public Image characterIconUI;
    
    [Header("Dialogues")] 
    [SerializeField] Dialogues dialogues;
    public List<DialogueWithEvent> actualDialogue = new List<DialogueWithEvent>();
    //queue collection 
    
    [Header("Inputs")] 
    [SerializeField] InputActionReference nextActionReference;


    private void Awake()
    {
        cameraController.canLook = false;
        playerController.canMove = false;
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
        ShowTextInteraction(dialogues.dialogueList);
    }

    public void ShowTextInteraction(List<DialogueWithEvent> dialogueWithEvent) //recibe una lista de strings con dialogos
    {
        if (isInteractionVisible) return;
        isInteractionVisible = true;
        actualDialogue.Clear();
        actualDialogue.AddRange(dialogueWithEvent); //se los agregamos 

        UpdateUI();

        interactionCanvasGroup.alpha = 1f; //lo ponemos visible
        interactionCanvasGroup.interactable = true; //y que sea intreactuable el panel
        interactionCanvasGroup.blocksRaycasts = true; //pero no el fondo
    }

    void NextTextInteraction(InputAction.CallbackContext context)
    {
        if (actualDialogue.Count == 0) return;
        actualDialogue.RemoveAt(0);//ahora el siguiente dialogo es el 0

        if (actualDialogue.Count > 0)
        {
            UpdateUI();//y actualizamos la ui
        }
        else
        {
            HideInteraction();
        }
    }

    public void HideInteraction()
    {
        isInteractionVisible = false;
        interactionCanvasGroup.alpha = 0f; //escondemos el panel
        interactionCanvasGroup.interactable = false; //y que no sea interactuable
        interactionCanvasGroup.blocksRaycasts = false; //pero ahora si podemos interactuar con el fondo
        
        cameraController.canLook = true;
        playerController.canMove = true;
    }

    private void UpdateUI()
    {
        interactionText.text = actualDialogue[0].dialogue;
        nameText.text = actualDialogue[0].names.ToString();
        characterIconUI.sprite = actualDialogue[0].characterIcon;
        characterIconUI.rectTransform.DOShakePosition(0.2f, new Vector3(12f, 3f, 0f), 18, 45, false, true);

    }
}