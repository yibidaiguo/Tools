using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Task", menuName = "Task/TaskProcessConfig")]
public class TaskConfig : ScriptableObject
{
    [Header("int类型")]
    public List<string> intLits = new();
    [Header("bool类型")]
    public List<string> boolList = new();

    [Header("AllyVehicle到达目标点任务触发器预制体")] 
    public GameObject AllyVehicleArrivedPositionTaskTriggerPrefab;
    
    public List<TaskItemConfig> TaskList = new List<TaskItemConfig>();
}