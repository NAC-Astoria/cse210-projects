public class SimpleGoal : Goal
{
    private bool _isComplete = false;

    public SimpleGoal(string goalType, string title, string description, int points) : base(goalType, title, description, points)
    {
        
    }
    public SimpleGoal(string goalType, string title, string description, int points, bool isComplete) : base(goalType, title, description, points)
    {
        _isComplete = isComplete;
    }
    public override bool IsComplete()
    {
        return _isComplete;
    }
    public override void DisplayGoal()
    {
        string done = " ";
        if (_isComplete)
        {
            done = "X";
        }
        Console.WriteLine($"[{done}] {_title} ({_description})");
    }
    public override string FileEntry()
    {
        return $"{_goalType}|{_title}|{_description}|{_points}|{_isComplete}";
    }
    public override int RecordGoalEvent()
    {
        _isComplete = true;
        return _points;
    }
}