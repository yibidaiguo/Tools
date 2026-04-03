public struct TaskClaimedEvent
{
    public int TaskId;
}

public struct TaskIntProcessChange
{
    public int oldValue;
    public int newValue;
}

public struct TaskBoolProcessChange
{
    public bool oldValue;
    public bool newValue;
}