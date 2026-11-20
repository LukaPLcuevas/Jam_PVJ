using System;
using UnityEngine;

public class SpawnerController : MonoBehaviour
{
    [Serializable]
    public struct SpawnPoints //agrupa dos variables, como un diccionario serializable
    {
        public LevelNumber originLevel; 
        public Transform spawnPosition;        
    }
    
    [SerializeField] private Transform playerTransform;
    [SerializeField] private SpawnPoints[] spawnPoints;

    void Start()
    {
        string idAsked = MainLevelManager.Instance.idActualSpawn; //pregunta cual es el spawn actual 
        if (string.IsNullOrEmpty(idAsked)) return; //si esta vacio es la primera vez que iniciamos el nivel, se carga el spawn og

        foreach (SpawnPoints point in spawnPoints)
        {
            if (point.originLevel.ToString() == idAsked) //compara el enum con el punto de spawn y si calzan el player hace tp
            {
                playerTransform.position = point.spawnPosition.position;
                playerTransform.rotation = point.spawnPosition.rotation;
                break;
            }
        }
    }
}
