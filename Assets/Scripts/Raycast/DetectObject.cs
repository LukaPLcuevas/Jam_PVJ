using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;


public class DetectObject : MonoBehaviour  // este script va en la camara del player
{
    LayerMask mask;

    public float distance = 1.5f;
    public float trash = 0; //inicia en 0 su "inventario"
    public float limit = 5; //capasidad de objetos maxima 
    public Texture2D pointer; // imagen del puntero
    public GameObject detectText;
    private Color originalColor;
    public bool showPointer;
    
    //--------------------------- parpadeo icono
    public Image iconTrash;
    public Color colorLimit = Color. lightBlue;
    private Color originalColorLimit;
    private Coroutine soundcorrutine;
    
    //--------------color basurero
    public Renderer Dump;
    public Color colorLimitDump = Color.red;
    private Color  originalColorLimitDump;
    
    //----------Tiempo entre colores del icono cuando llega al limite
    public float timeA = 0.5f;
    public float timeB = 0.25f;
    
    //----------Tiempo entre colores cuando recoges un objeto
    public Color colorCollect = Color. lightBlue;
    private float colorCollectTime = 0f;
        
        
    
    
    
    
    public MissionList listObjectives; // scrip mission list CAMBIADO
    
    
    GameObject previousColor = null; //es el ultimo color que reconocio (originalcolor)

    void Start()
    {
        mask = LayerMask.GetMask("Raycast Detect", "Repairable"); //deben estar en la layer Raycast Detect
        detectText.SetActive(false);
        
        
        if (Dump != null)  //nos referimos al original color 
        {
            originalColorLimitDump = Dump.material.color;
        }
        
        if (iconTrash != null)
        {
            originalColorLimit = iconTrash.color;
        }
    }

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, distance, mask))
        {
            Deselect();
            /*SelectdObject(hit.transform);*/

            if (hit.collider.gameObject.layer != LayerMask.NameToLayer("Repairable"))
            {
                SelectdObject(hit.transform);
            }
            
            else
            {
                previousColor = hit.transform.gameObject;
            }
            
            if (hit.collider.tag == "Mancha")       // AUN NO ESTA INTEGRADO EN EL SWICH, PORQUE NO ENCUENTRO DONDE PROBARLO
            {
                if (Input.GetMouseButton(0))
                {
                   
                    hit.collider.transform.GetComponent<ManchaInteract>().ActivarObjeto();
                   
                }
                if (Input.GetMouseButtonUp(0))
                {
                    hit.collider.transform.GetComponent<ManchaInteract>().DesactivarObjeto();
                }
                
            }

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                switch (hit.collider.tag)
                {
                    //----------------------------Mecanicas---------------------------
                    case "Trash":
                        if (trash < limit)
                        {
                            
                            trash++;
                            colorCollectTime = 0.5f;
                            Debug.Log($"Basura en inventario: {trash}/{limit}");
                            
                            if (trash >= limit && Dump != null)
                            {
                                Dump.material.color = colorLimitDump;
                            }

                            ColorTrashIcon();
                            
                            
                            InteracObject obj = hit.collider.GetComponent<InteracObject>();
                            if (obj != null)
                            {
                                obj.ActivateObject();
                            }
                            

                            Deselect();
                            
                        }
                        break;
                    
                    case "Dump": 
                        int dumpedAmount = Mathf.RoundToInt(trash);

                        if (dumpedAmount > 0)
                        {
                            trash = 0;
                            ColorTrashIcon();

                            if (Dump != null)
                            {
                                Dump.material.color = originalColorLimitDump;
                                originalColor = originalColorLimitDump;
                            }

                            if (listObjectives != null)
                            {
                                listObjectives.UpdateUI("Trash", dumpedAmount);
                            }

                            if (SoundManger.Instance != null)
                            {
                                SoundManger.Instance.PlaySound(SoundManger.SoundType.trash);
                            }
                            
                        }
                        break;
                    
                    case "Door":
                     
                        LevelChanger levelChanger = hit.collider.GetComponent<LevelChanger>();
                        SoundManger.Instance.PlaySound(SoundManger.SoundType.door);
                        
                        if (levelChanger != null)
                            levelChanger.ChangeLevel();
                        Deselect();
                        break;
                    
                    case "Mushroom":
                        SceneManager.LoadScene("Victory");
                        Cursor.lockState = CursorLockMode.None;
                        Cursor.visible = true;
                        break;
                    
                }
                
            }
            
        }

        else
        {
            Deselect();
        }
        
        ColorTrashIcon();
    }

    void SelectdObject(Transform transform) // seleccion del objeto y cambio de color 
    {
        
        MeshRenderer meshRenderer = transform.GetComponent<MeshRenderer>();
        if (!meshRenderer.material.HasProperty("_Color")) return;
        originalColor = meshRenderer.material.color;
        meshRenderer.material.color = Color.lightBlue;
        previousColor = transform.gameObject;
        

    }

    void Deselect() //fuera del objeto y vuelve a su color original
    {
        if(previousColor)
        {
            Renderer Render = previousColor.GetComponent<Renderer>();
            if (Render.material.HasProperty("_Color"))
            {
                Render.material.color = originalColor;
            }
            
            previousColor = null;
            //previousColor.GetComponent<Renderer>().material.color = originalColor;
            //previousColor = null;
        }
    }

    void ColorTrashIcon ()
    {
        if (iconTrash != null)
        {
            if (trash >= limit)
            {
                iconTrash.color = (Time.time % timeA < timeB) ? colorLimit : originalColorLimit;
                
                if (soundcorrutine == null)
                {
                    soundcorrutine = StartCoroutine(SoundCroak());
                }

            }
            
            else  
            {
                StopCroakRoutine();

                if (colorCollectTime > 0f)
                {
                    colorCollectTime -= Time.deltaTime;
                    iconTrash.color = colorCollect;
                }
                else
                {
                    iconTrash.color = originalColorLimit;
                }
                
            }

           
        }
    }
    
    
    
    
    
    
    

    void OnGUI() // puntero, activacion y desactivacion del texto
    {
        if (showPointer)
        {
            Rect rect = new Rect(
                (Screen.width - pointer.width) / 2f,
                (Screen.height - pointer.height) / 2f,
                pointer.width,
                pointer.height
            );
            GUI.DrawTexture(rect, pointer);
        }

        detectText.SetActive(previousColor != null);
    }
    public void SetPointerActive(bool active)
    {
        showPointer = active;
    }

    IEnumerator SoundCroak()
    {
        float interval = 1f;

        while (trash >= limit)
        {
            if (SoundManger.Instance != null)
            {
                SoundManger.Instance.PlaySound(SoundManger.SoundType.croak);
            }

            yield return new WaitForSeconds(interval);
        }

        soundcorrutine = null;;
    }

    private void StopCroakRoutine()
    {
        if (soundcorrutine != null)
        {
            StopCoroutine(soundcorrutine);
            soundcorrutine = null;
        }
    }
    void OnDisable()
    {
        StopCroakRoutine();
    }
}
