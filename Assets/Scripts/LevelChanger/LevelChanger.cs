using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum LevelNumber
{
    Main,
    One,
    Two,
    Three,
    Four,
}
public class LevelChanger : MonoBehaviour
{
    [SerializeField] LevelNumber levelNumber;

    void Start()
    {
        //cuando vuelva a cargar el nivel principal si el collider esta dentro de la lista de niveles visitados, se apaga
        //si el nombre fuera main, todas las puertas con ese enum se apagarian. por eso lo excluimos
        if (levelNumber != LevelNumber.Main && MainLevelManager.Instance.doneLevels.Contains(levelNumber.ToString()))
        {
            gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }
    public void ChangeLevel()
    {
        gameObject.layer = LayerMask.NameToLayer("Default");
        MainLevelManager.Instance.ChangedLevel(levelNumber);
        
        switch (levelNumber)
        {
            case LevelNumber.Main:
                SceneManager.LoadScene("MainLevel");
                break;
            case LevelNumber.One:
                SceneManager.LoadScene("Level1");
                break;
            case LevelNumber.Two:
                SceneManager.LoadScene("Level2");
                break;
            case LevelNumber.Three:
                SceneManager.LoadScene("Level3");
                break;
            case LevelNumber.Four:
                SceneManager.LoadScene("Level4");
                break;
                
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
