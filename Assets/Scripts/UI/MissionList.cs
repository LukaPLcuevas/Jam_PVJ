using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System.Collections;
using System;

public class MissionList : MonoBehaviour
{
     [System.Serializable]
    public class Mission
    {
        public string tagObjec; //va el tag del objeto
        public string description; //Ejemplo, recolectar basura
        public int current; //cantidad que lleva
        public int target; //cantidad que necesita
        public float donePercentage;
        public bool completed;

        public Image iconsImage; //ponemos la imagen del icono

    }

    [Header("Objetivo")] 
    public List<Mission> objectives = new List<Mission>();

    public TextMeshProUGUI missionText;

    public Color iconsColor = Color.yellow; //cambio color icono, cuando e usa la mecanica

    private Dictionary<string, Mission> missionDicti = new Dictionary<string, Mission>();
    private Dictionary<Image, Coroutine> activeColor = new Dictionary<Image, Coroutine>();

    public event Action OnTaskComplete;

    void Awake()
    {
        foreach (var obj in objectives)
        {
            if (!missionDicti.ContainsKey(obj.tagObjec)) 
            {
                missionDicti.Add(obj.tagObjec, obj);
            }
        }

        RefreshDisplay();
    }
    
    public void UpdateUI(string key, int amount = 1)
    {
        if (missionDicti.ContainsKey(key))
        {
            Mission obj = missionDicti[key];
            obj.current = Mathf.Min(obj.current + amount, obj.target);

            RefreshDisplay();
            
            if (obj.iconsImage != null)
            {
                TriggerIconColor(obj.iconsImage);
            }

            if (!obj.completed && obj.current >= obj.target * obj.donePercentage) //la primera vez que el player sobrepase el % minimo
            {
                obj.completed = true;
                OnTaskComplete?.Invoke(); //invocamos el evento que usaremos en level completion
                
            }
        }
        else
        {
            Debug.LogWarning($"no esta bien escrito'{key}'revisa "); //evita que crachee si el nombre esta mal escrito
        }
        
    }

    private void TriggerIconColor(Image targetImage) //verifica el "parpadeo" del icono
    {
        
        if (activeColor.ContainsKey(targetImage) && activeColor[targetImage] != null)
        {
            StopCoroutine(activeColor[targetImage]);
        }

        activeColor[targetImage] = StartCoroutine(ColorCorrutine(targetImage));
    }

    private IEnumerator ColorCorrutine(Image targetImage) //timpo de espera de cambio de color 
    {
        Color originalColor = targetImage.color;
        targetImage.color = iconsColor ;

        yield return new WaitForSeconds(0.15f);

        targetImage.color = originalColor;
        activeColor[targetImage] = null;
    }

    private void RefreshDisplay()  //lo que aparese en patalla de la UI
    {
        if (missionText == null) return;

        string displayText = "<b>Misiones:</b>\n";
        foreach (var obj in objectives)
        {
            displayText += $"- {obj.description}: {obj.current} / {obj.target}\n";
        }

        missionText.text = displayText;
    }
}
