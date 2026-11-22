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
        MainLevelManager.Instance.ResetData();
        SoundManger.Instance.PlaySound(SoundManger.SoundType.click);
        SceneManager.LoadScene("StartMenu");
    }

    public void QuitGame()
    {
        SoundManger.Instance.PlaySound(SoundManger.SoundType.click);
        Application.Quit();
    }
}
