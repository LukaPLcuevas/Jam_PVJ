using TMPro;
using UnityEngine;

public class VictoryCondition : MonoBehaviour
{
    [SerializeField] GameObject mushroom;
    [SerializeField] TextMeshProUGUI levelText;
    private int levelsNeeded;
    private int levelsDone;
    void Start()
    {
        levelsDone = MainLevelManager.Instance.completeLevels; 
        levelsNeeded = MainLevelManager.Instance.maxLevels;
        levelText.text = $"Limpiar casas {levelsDone}/{levelsNeeded}";
        if (levelsDone >= levelsNeeded)
        {
            mushroom.layer = LayerMask.NameToLayer("Raycast Detect");
        }
    }
    
}
