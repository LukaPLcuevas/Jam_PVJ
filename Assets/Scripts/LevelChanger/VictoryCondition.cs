using UnityEngine;

public class VictoryCondition : MonoBehaviour
{
    [SerializeField] GameObject mushroom;
    public int levelsNeeded;
    void Start()
    {
        if (MainLevelManager.Instance.completeLevels >= levelsNeeded)
        {
            mushroom.layer = LayerMask.NameToLayer("Raycast Detect");
        }
    }
    
}
