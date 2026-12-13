using UnityEngine;
using UnityEngine.Rendering;

public class BgChanger : MonoBehaviour
{
    private float changeWeight;
    [SerializeField] private float levelAmmount; //linkeada a la variable de niveles maximos o hacer una nueva
    [SerializeField] Volume globalVolume;
    [SerializeField] GameObject mushroom;
    
    
    void Start()
    {
        changeWeight = 1 / levelAmmount;
        if (MainLevelManager.Instance.completeLevels > 0 && globalVolume.weight > 0)
        {
           changeWeight *= MainLevelManager.Instance.completeLevels;
           
           globalVolume.weight -= changeWeight;
        }
    }
    
}
