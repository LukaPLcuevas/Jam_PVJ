using UnityEngine;

using UnityEngine.InputSystem;


public class DetectObject : MonoBehaviour  // este script va en la camara del player
{
    LayerMask mask;

    public float distance = 1.5f;
    public float trash = 0; //inicia en 0 su "inventario"
    public float limit = 5; //capasidad de objetos maxima 
    public Texture2D pointer; // imagen del puntero
    public GameObject detectText;
    private Color originalColor;
    
    
    public ListObjectives listObjectives;
    
    
    GameObject previousColor = null; //es el ultimo color que reconocio (originalcolor)

    void Start()
    {
        mask = LayerMask.GetMask("Raycast Detect"); //deben estar en la layer Raycast Detect
        detectText.SetActive(false);
    }

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, distance, mask))
        {
            Deselect();
            SelectdObject(hit.transform);
            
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
                            Debug.Log("trash");

                            if (listObjectives != null) listObjectives.UpdateUI("Trash");
                            
                            
                            Object obj = hit.collider.GetComponent<Object>();
                            if (obj != null)
                            {
                                obj.ActivateObject();
                            }
                            
                            Deselect();
                            
                        }
                        break;
                    
                    case "Dump": 
                        trash = 0; 
                        break;
                    
                    
                    
                    
                    //--------------------------Cambio de escenas por Clikc--------------------------------------
                    
                    //case "Door_1":
                       // SceneManager.LoadScene("Scenes/Level1"); 
                       // break;
                    
                   //case "Door_2":
                       // SceneManager.LoadScene("Scenes/Level2"); 
                       // break;
                    
                    //case "Door_3":
                       // SceneManager.LoadScene("Scenes/Level3"); 
                       // break;
                    
                    //case "Door_4":
                       // SceneManager.LoadScene("Scenes/Level4"); 
                       // break;
                    
                    //case "Door_Menu":
                       // SceneManager.LoadScene("Scenes/MainLevel");  
                       // break;
                        
                    
                    
                }
                
            }
            
        }

        else
        {
            Deselect();
        }
    }

    void SelectdObject(Transform transform) // seleccion del objeto y cambio de color 
    {
        originalColor = transform.GetComponent<MeshRenderer>().material.color;
        transform.GetComponent<MeshRenderer>().material.color = Color.lightBlue;
        previousColor = transform.gameObject;
    }

    void Deselect() //fuera del objeto y vuelve a su color original
    {
        if(previousColor)
        {
            previousColor.GetComponent<Renderer>().material.color = originalColor;
            previousColor = null;
        }
    }

    void OnGUI() // puntero, activacion y desactivacion del texto
    {
        Rect rect = new Rect(Screen.width / 2, Screen.height / 2, pointer.width, pointer.height);
        GUI.DrawTexture(rect, pointer);
        if (previousColor)
        {
            detectText.SetActive(true);
        }

        else
        {
            detectText.SetActive(false);
        }
    }
    
}
