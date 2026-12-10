public abstract class Goal
{
    public string _goalType;
    public string _title;
    public string _description;
    public int _points;

    public Goal(string goalType, string title, string description, int points)
    {
        _goalType = goalType;
        _title = title;
        _description = description;
        _points = points;
    }
    public string GetTitle()
    {
        return _title;
    }
    public abstract bool IsComplete();
    public abstract void DisplayGoal();
    public abstract string FileEntry();
    public abstract int RecordGoalEvent();
}