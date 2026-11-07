using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuLogic : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("MainLevel");
    }
    
    public void BackToMenu()
    {
        SceneManager.LoadScene("StartMenu");
    }

    public void RestartGame()
    {
        //clear de las variables
        SceneManager.LoadScene("MainLevel");
    }
}
