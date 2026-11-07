using UnityEngine;

public class Object : MonoBehaviour
{
    public void ActivateObject() // lo debe tener los objetos interactuables
    {
        Destroy(gameObject);
    }
}
