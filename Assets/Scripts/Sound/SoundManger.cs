using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;

public class SoundManger : MonoBehaviour
{
    
    public enum SoundType
    {
        click,
        paso1,
        paso2,
        clear,
        recojer,
        trash,
        fregar,
        door,
        croak,
        
    }
    public static SoundManger Instance { get; private set; }
    
    public AudioSource audioSource;
    
    public AudioClip clickSound;
    public AudioClip paso1;
    public AudioClip paso2;
    public AudioClip clear;
    public AudioClip recojer;
    [FormerlySerializedAs("basura")] public AudioClip trash;
    public AudioClip fregar;
    public AudioClip door;
    public AudioClip croak;
    
    
    public AudioClip musicMenu;
    public AudioClip musicLevel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
     
        
        
    }
    
    public void PlaySound(SoundType sound)
    {
        if (audioSource == null) return;

        AudioClip clipToPlay = GetClip(sound);

        if (clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }
    }

    AudioClip GetClip(SoundType sound)
    {
        switch (sound)
        {
            case SoundType.paso1:
            {
                return paso1;
            }
            case SoundType.paso2:
            {
                return paso2;
            }
            case SoundType.clear:
            {
                return clear;
            }
            case SoundType.recojer:
            {
                return recojer;
            }
            case SoundType.click:
            {
                return clickSound;
            }
            case SoundType.fregar:
            {
                return fregar;
            }
            case SoundType.trash:
            {
                
                return trash;
            }
            case SoundType.door:
            {
                return door;
            }
            case SoundType.croak:
            {
                return croak;
            }
            default:
                return null;
        }
    }
    
    
  

 
    


    
    
    
    
}
