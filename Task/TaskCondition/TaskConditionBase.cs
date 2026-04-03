using System;

[Serializable]
public class TaskConditionBase
{
    public virtual bool CheckConditionEnough()
    {
        return true;
    }
}

