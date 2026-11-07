using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class DetectObject : MonoBehaviour
{
    LayerMask mask;

    public float distance = 1.5f;
    public float trash = 0; //inicia en 0 su inventario
    public float limit = 5; //maximo de objetos en el invetario
    public Texture2D pointer; // imagen del puntero
    public GameObject detectText;
    private Color originalColor;
    
    
    GameObject previousColor = null; //es el ultimo color que reconocio 

    void Start()
    {
        mask = LayerMask.GetMask("Raycast Detect");
        // TextDectect.SetActive(false);
    }

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, distance, mask))
        {
            Deselect();
            SelectdObject(hit.transform);

            if (hit.collider.tag == "Trash" && Keyboard.current.eKey.isPressed)
            {
                if(hit.collider.name == "Dump")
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
            
        }

        else
        {
            Deselect();
        }
    }

    void SelectdObject(Transform transform)
    {
        originalColor = transform.GetComponent<MeshRenderer>().material.color;
        transform.GetComponent<MeshRenderer>().material.color = Color.lightBlue;
        previousColor = transform.gameObject;
    }

    void Deselect()
    {
        if(previousColor)
        {
            previousColor.GetComponent<Renderer>().material.color = originalColor;
            previousColor = null;
        }
    }

    void OnGUI()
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
