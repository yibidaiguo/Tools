using System;
using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "Task_00000", menuName = "Task/LevelTaskConfig")]
public class TaskItemConfig : ScriptableObject
{
    [Header("基础配置")]
    [Tooltip("唯一数字ID")]
    public int taskID;

    [Tooltip("任务类型")]
    public TaskType taskType = TaskType.LevelTask;

    [Header("任务解锁条件类型")]
    public ConditionType unlockConditionType = ConditionType.And;

    [Tooltip("解锁条件列表")]
    [ShowInInspector]
    [SerializeReference] 
    [ListDrawerSettings(DraggableItems = true, Expanded = true)]
    public List<TaskConditionBase> unlockList;

    [Tooltip("任务标题")]
    public string taskTitle;

    [Tooltip("任务简介")]
    [TextArea]
    public string taskDesc;

    [Tooltip("是否关键任务")]
    public bool isKeyTask;

    [Tooltip("任务目标描述")]
    [TextArea]
    public string condition;

    [Tooltip("任务完成效果描述")]
    [TextArea]
    public string completeEffect;

    [Header("任务条件类型")]
    public ConditionType conditionType = ConditionType.And;

    [Header("任务目标配置")]
    [ShowInInspector]
    [SerializeReference] 
    [ListDrawerSettings(DraggableItems = true, Expanded = true)]
    public List<TaskConditionBase> conditionList; //任务具体条件

    [Header("完成效果配置")]
    [ShowInInspector]
    [SerializeReference] 
    [ListDrawerSettings(DraggableItems = true, Expanded = true)]
    public List<TaskCompleteEffectBase> completeEffectList; //完成后触发的效果序列

    public bool Finished
    {
        get
        {
            if (!Unlock) return false;
            return CheckConditionEnough();
        }
    }

    public bool Unlock { get { return CheckUnlock(); } }

    private bool CheckConditionEnough()
    {
        if (conditionList == null) return true;
        if (conditionType == ConditionType.And)
        {
            foreach (var condition in conditionList)
            {
                if (!condition.CheckConditionEnough())
                {
                    return false;
                }
            }
            return true;
        }
        if (conditionType == ConditionType.Or)
        {
            foreach (var condition in conditionList)
            {
                if (condition.CheckConditionEnough())
                {
                    return true;
                }
            }
        }
        return false;
    }

    private bool CheckUnlock()
    {
        if (unlockList == null) return true;
        if (unlockConditionType == ConditionType.And)
        {
            foreach (var unlock in unlockList)
            {
                if (!unlock.CheckConditionEnough())
                {
                    return false;
                }
            }
            return true;
        }
        if (unlockConditionType == ConditionType.Or)
        {
            foreach (var unlock in unlockList)
            {
                if (unlock.CheckConditionEnough())
                {
                    return true;
                }
            }
        }
        return true;
    }

    public void TriggerEffect()
    {
        if (completeEffectList == null) return;
        foreach (var effect in completeEffectList)
        {
            effect.Excute();
        }
    }
}
