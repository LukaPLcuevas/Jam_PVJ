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
    public Collider triggerCollider;
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            switch (levelNumber)
            {
                case LevelNumber.Main:
                    //comprobar si tiene las variables necesarias para irse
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
            triggerCollider.enabled = false;
        }
    }
}
