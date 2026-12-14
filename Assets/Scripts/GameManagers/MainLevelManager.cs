using UnityEngine;
using System.Collections.Generic;

public class MainLevelManager : MonoBehaviour
{
    public static MainLevelManager Instance { get; private set; }
    public List<string> doneLevels = new List<string>(); //lista "negra" donde se guardan los niveles ya visitados
    
    public int maxLevels;
    
    public string idActualSpawn = "";

    public int completeLevels = 0; 

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void ChangedLevel(LevelNumber level)
    {
        if (level == LevelNumber.MainLevel) return; //para que no sobreescriba el nombre del nivel que se le puso al entrar
        string levelName = level.ToString(); //convierte el enum del nivel al que vamos en string

        if (!doneLevels.Contains(levelName))
        {
            doneLevels.Add(levelName); //y lo suma a la lista de niveles ya visitados (para despues borrarle el collider)
        }
        
        idActualSpawn = levelName; //y el spawn va a corresponder al numero del nivel del que acaban de salir
    }

    public void ResetData()
    {
        completeLevels = 0;
        doneLevels.Clear();
        idActualSpawn = "";
    }
}
