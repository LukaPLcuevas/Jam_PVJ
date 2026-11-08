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

            if (hit.collider.tag == "Trash" && Keyboard.current.eKey.wasPressedThisFrame) //debe tener el tag Trash
            {
                if(hit.collider.name == "Dump") //el Nombre debe ser el mismo que el objeto
                {
                    trash = 0;
                    Debug.Log("clear");
                }
                else if (trash < limit)
                {
                    trash++;
                    hit.collider.GetComponent<Object>().ActivateObject();
                    Deselect();
                }
            }

            if (hit.collider.tag == "Mancha")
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
