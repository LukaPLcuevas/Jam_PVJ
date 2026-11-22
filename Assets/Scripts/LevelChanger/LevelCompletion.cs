using UnityEngine;

public class LevelCompletion : MonoBehaviour
{
    [SerializeField] MissionList missionList;
    [SerializeField] int tasksDone = 0;
    [SerializeField] int maxTasks;
    

    void OnEnable()
    {
        missionList.OnTaskComplete += LevelChecker;
    }
    void OnDisable()
    {
        missionList.OnTaskComplete += LevelChecker;
    }

    void Start()
    {
        gameObject.layer = LayerMask.NameToLayer("Default");
        maxTasks = missionList.objectives.Count; //el maximo de tareas es determinado por la lista de tareas
    }
    public void LevelChecker()
    {
        tasksDone++; //cada vez que una tarea de la lista se completa el contador sube
        if (tasksDone >= maxTasks) //si se completan todas las tareas
        {
            gameObject.layer = LayerMask.NameToLayer("Raycast Detect"); //se cambia la layer para que el jugador se vaya
            MainLevelManager.Instance.completeLevels++;
            //poner un sonido que indique que se puede salir del nivel
            //aca puedo poner un evento y llamarlo en el main level para cambiar las luces
        }
    }
}
