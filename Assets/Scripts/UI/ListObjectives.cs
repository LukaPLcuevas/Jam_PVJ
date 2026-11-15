using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class ListObjectives : MonoBehaviour
{
    [System.Serializable]
    public class Objective
    {
        public string tagObject;
        public string Description;
        public int amountCollected = 0;
        public int totalCollection = 10;
        public TextMeshProUGUI textUI; 
        
        
        
    }
    
    public List<Objective> listObjectives = new List<Objective>();

    void Start()
    {
        
    }

    public void AddProgres(string tagObject, int amount = 1)
    {
        foreach (Objective objective in listObjectives)
        {
            if (objective.tagObject == tagObject && objective.amountCollected < objective.totalCollection)
            {
                objective.amountCollected += amount;
                UpdateText(objective);
                break;
            }
        }
    }

    public void UpdateUI(string trash)
    {
        foreach (Objective objective in listObjectives)
        {
            UpdateText(objective);
        }
    }

    private void UpdateText(Objective objective)
    {
        if (objective.textUI != null)
        {
            objective.textUI.text = $"(objective.Description): {objective.amountCollected} /{objective.totalCollection}";
            
            if (objective.amountCollected >= objective.totalCollection)
            {
                objective.textUI.color = Color. green;
            }

            else
            {
                objective.textUI.color = Color. white;
            }
        }
    }
   
    
}
