using UnityEngine;

public class LevelCompletion : MonoBehaviour
{
    [SerializeField] MissionList missionList;
    [SerializeField] int tasksDone = 0;
    [SerializeField] int maxTasks;
    private bool minTasksDone = false;
    

    void OnEnable()
    {
        missionList.OnTaskComplete += LevelChecker;
    }
    void OnDisable()
    {
        missionList.OnTaskComplete -= LevelChecker;
    }

    void Start()
    {
        gameObject.layer = LayerMask.NameToLayer("Default");
        maxTasks = missionList.objectives.Count; //el maximo de tareas es determinado por la lista de tareas
    }
    public void LevelChecker()
    {
        tasksDone++; //cada vez que una tarea de la lista se completa el contador sube
        if (!minTasksDone && tasksDone >= maxTasks) //si se completan todas las tareas
        {
            minTasksDone = true;
            
            SoundManger.Instance.PlaySound(SoundManger.SoundType.clear);
            gameObject.layer = LayerMask.NameToLayer("Raycast Detect"); //se cambia la layer para que el jugador se vaya
            MainLevelManager.Instance.completeLevels++;
        }
    }
}
