using UnityEngine;
using UnityEngine.Rendering;

public class BgChanger : MonoBehaviour
{
    private float changeWeight;
    [SerializeField] Volume globalVolume;
    [SerializeField] GameObject mushroom;
    private int percentage = 1;
    
    
    void Start()
    {
        changeWeight = percentage / MainLevelManager.Instance.maxLevels;
        if (MainLevelManager.Instance.completeLevels > 0 && globalVolume.weight > 0)
        {
           changeWeight *= MainLevelManager.Instance.completeLevels;
           
           globalVolume.weight -= changeWeight;
        }
    }
    
}
