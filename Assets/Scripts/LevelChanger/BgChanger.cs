using UnityEngine;
using UnityEngine.Rendering;

public class BgChanger : MonoBehaviour
{
    private float changeWeight;
    [SerializeField] Volume globalVolume;
    [SerializeField] GameObject mushroom;
    private float percentage = 1f;
    
    
    void Start()
    {
        changeWeight = percentage / MainLevelManager.Instance.maxLevels;
        if (MainLevelManager.Instance.completeLevels > 0 && globalVolume.weight > 0)
        { 
            Debug.Log($"CompleteLevels {MainLevelManager.Instance.completeLevels}");
           changeWeight *= MainLevelManager.Instance.completeLevels;
           
           globalVolume.weight -= changeWeight;
           Debug.Log($"changeWeight {changeWeight}");
        }
    }
    
}
