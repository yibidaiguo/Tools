using System.Collections.Generic;
using UnityEngine;

public class TaskManager : Singleton<TaskManager>
{
    public Dictionary<int, TaskItemConfig> TaskDic = new();
    //应该走加载逻辑，未做存档系统，暂时new
    public TaskProcessData taskProcessData = new();

    public LevelTaskSubManager LevelTaskSubManager;

    public TaskConfig TaskConfig;

    public void Init()
    {
        TaskConfig = ConfigManage.Instance.GetTaskConfig();
        InitDic();
        InitTaskData();
        LevelTaskSubManager = new LevelTaskSubManager();
        LevelTaskSubManager.Init();
    }

    private void InitTaskData()
    {
        taskProcessData.Init();
    }

    private void InitDic()
    {
        TaskDic.Clear();
        List<TaskItemConfig> taskList = ConfigManage.Instance.GetTaskConfigList();
        foreach (var task in taskList)
        {
            TaskDic.Add(task.taskID, task);
        }
    }

    public bool GetTaskClaimRewardState(int taskId)
    {
        return taskProcessData.GetTaskClaimRewardState(taskId);
    }

    /// <summary>
    /// 领取任务奖励
    /// </summary>
    /// <param name="taskId"></param>
    public void TryClaimTaskReward(int taskId)
    {
        if (!TaskDic[taskId].Finished)
        {
            return;
        };
        bool success = taskProcessData.SetTaskClaimRewardState(taskId, true);
        EventSystem.TypeEventTrigger(new TaskClaimedEvent() { TaskId = taskId });
        if (success)
        {
            TaskDic[taskId].TriggerEffect();
            //TODO:后面需要删除
            Debug.Log($"完成并领取任务{taskId}成功");
        }
    }

    /// <summary>
    /// 更新任务进度
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    public void UpdateIntTaskProcess(string key, int value)
    {
        int oldValue = taskProcessData.GetInt(key);
        taskProcessData.AddInt(key, value);
        EventSystem.TypeEventTrigger(new TaskIntProcessChange() { oldValue = oldValue, newValue = taskProcessData.GetInt(key) });
    }

    /// <summary>
    /// 更新任务进度
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    public void UpdateBoolTaskProcess(string key, bool value)
    {
        bool oldValue = taskProcessData.GetBool(key);
        taskProcessData.SetBool(key, value);
        EventSystem.TypeEventTrigger(new TaskBoolProcessChange() { oldValue = oldValue, newValue = taskProcessData.GetBool(key) });
    }

    public void SaveGame()
    {

    }

    public void LoadGame()
    {

    }
}