using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum LevelNumber
{
    MainLevel,
    Level1,
    Level2,
    Level3,
    Level4,
}
public class LevelChanger : MonoBehaviour
{
    [SerializeField] LevelNumber levelNumber;

    void Start()
    {
        //cuando vuelva a cargar el nivel principal si el collider esta dentro de la lista de niveles visitados, se apaga
        //si el nombre fuera main, todas las puertas con ese enum se apagarian. por eso lo excluimos
        if (levelNumber != LevelNumber.MainLevel && MainLevelManager.Instance.doneLevels.Contains(levelNumber.ToString()))
        {
            gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }
    public void ChangeLevel()
    {
        gameObject.layer = LayerMask.NameToLayer("Default");
        MainLevelManager.Instance.ChangedLevel(levelNumber);
        
        SceneManager.LoadScene($"{levelNumber.ToString()}");
    }
}
