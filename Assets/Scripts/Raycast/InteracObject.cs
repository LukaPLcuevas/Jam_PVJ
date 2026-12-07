using UnityEngine;

public class InteracObject : MonoBehaviour
{
    public void ActivateObject() // lo debe tener los objetos interactuables
    {
        SoundManger.Instance.PlaySound(SoundManger.SoundType.recojer);
        Destroy(gameObject);
    }
}
