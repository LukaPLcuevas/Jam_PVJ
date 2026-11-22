using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuLogic : MonoBehaviour
{
    public void StartGame()
    {
        SoundManger.Instance.PlaySound(SoundManger.SoundType.click);
        SceneManager.LoadScene("MainLevel");
    }
    
    public void BackToMenu()
    {
        SceneManager.LoadScene("StartMenu");
    }
}
