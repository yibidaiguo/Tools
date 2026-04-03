using System;
using System.Collections.Generic;

public class TaskProcessData
{
    #region 任务进度记录
    
    public Dictionary<string, int> intDic = new();
    public Dictionary<string,bool> boolDic = new();
    
    public void Init()
    {
        TaskConfig taskConfig = TaskManager.Instance.TaskConfig;
        foreach (var value in taskConfig.intLits)
        {
            intDic[value] = 0;
        }

        foreach (var value in taskConfig.boolList)
        {
            boolDic[value] = false;
        }
    } 
    
    public bool AddInt(string key, int value)
    {
        if (intDic[key] != value)
        {
            intDic[key] = value;
        }
        else
        {
            intDic[key] += value;
        }
        return true;
    }
    
    public bool SetInt(string key, int value)
    {
        if (intDic[key] != value)
        {
            intDic[key] = value;
            return true;
        }
        return false;
    }
    
    public bool SetBool(string key, bool value)
    {
        if (boolDic[key] != value)
        {
            boolDic[key] = value;
            return true;
        }
        return false;
    }
    
    public int GetInt(string key)
    {
        if (intDic.TryGetValue(key, out int value))
        {
            return value;
        }
        return 0;
    }
    
    public bool GetBool(string key)
    {
        if (boolDic.TryGetValue(key, out bool value))
        {
            return value;
        }
        return false;
    }
    
    #endregion

    #region 任务领取记录

    public Dictionary<int,bool> taskClaimRewardDic = new ();
    
    public bool SetTaskClaimRewardState(int taskId,bool state)
    {
        if (!taskClaimRewardDic.ContainsKey(taskId))
        {
            taskClaimRewardDic[taskId] = false;
        }
        if (taskClaimRewardDic[taskId] != state)
        {
            taskClaimRewardDic[taskId] = state;
            return true;
        }
        return false;
    }

    public bool GetTaskClaimRewardState(int taskId)
    {
        if(!taskClaimRewardDic.ContainsKey(taskId)) return false;
        return taskClaimRewardDic[taskId];
    }

    #endregion
    
    public void Save()
    { 
    }
    
    public void Load()
    {
        
    }
    
    public void Clear()
    {
        intDic.Clear();
        boolDic.Clear();
        taskClaimRewardDic.Clear();
    }
}
