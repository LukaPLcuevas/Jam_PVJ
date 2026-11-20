using UnityEngine;

public class LevelCompletion : MonoBehaviour
{
    [SerializeField] MissionList missionList;
    [SerializeField] Collider exitCollider;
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
        exitCollider.enabled = false;
        maxTasks = missionList.objectives.Count;
    }
    public void LevelChecker()
    {
        tasksDone++;
        if (tasksDone >= maxTasks)
        {
            exitCollider.enabled = true;
            //aca puedo poner un evento y llamarlo en el main level para cambiar las luces
        }
    }
}
