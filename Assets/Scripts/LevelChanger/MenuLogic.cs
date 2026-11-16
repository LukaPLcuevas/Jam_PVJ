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
}
