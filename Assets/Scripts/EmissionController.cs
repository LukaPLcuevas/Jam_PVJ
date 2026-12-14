using UnityEngine;
using DG.Tweening;

public class EmissionController : MonoBehaviour
{
    [Header("Material")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private float emissionIntensity;
    
    [Header("DOTween")]
    [SerializeField] private float flickerLowestIntensity = 0.5f;
    [SerializeField] private float flickerDuration = 0.30f;
    [SerializeField] private Ease flickerEase = Ease.InOutSine;
    
    private static readonly int emissionIntensityId = Shader.PropertyToID("_EmissionIntensity"); //busca una vez por clase el id interno del float emisivo
    private Material material;
    private Tween flickerTween; //referencia al DOTween actual
    private float maxLevelAmmount;
    
    private void Start()
    {
        maxLevelAmmount = MainLevelManager.Instance.maxLevels;
        material = targetRenderer.material;
        emissionIntensity = MainLevelManager.Instance.completeLevels;
        material.SetFloat(emissionIntensityId, emissionIntensity);

        if (MainLevelManager.Instance.completeLevels >= maxLevelAmmount)
        {
            FlickerLoop();
        }
    }

    void FlickerLoop()
    {
        flickerTween = DOTween.To(
                () => emissionIntensity, //donde comienza la anim
                value => //actualiza la intensidad y luego la mete al float del material
                {
                    emissionIntensity = value;
                    material.SetFloat(emissionIntensityId, emissionIntensity);
                },flickerLowestIntensity, flickerDuration).SetEase(flickerEase).SetLoops(-1, LoopType.Yoyo);
    }
    
}
