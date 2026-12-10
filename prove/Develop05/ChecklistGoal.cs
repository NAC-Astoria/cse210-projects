public class ChecklistGoal : Goal
{
    private int _bonusPoints;
    private int _timesCompleted;
    private int _numberToComplete;
    private bool _isComplete = false;

    public ChecklistGoal(string goalType, string title, string description, int points, int numberToComplete, int bonusPoints) : base(goalType, title, description, points)
    {
        _numberToComplete = numberToComplete;
        _bonusPoints = bonusPoints;
    }
        public ChecklistGoal(string goalType, string title, string description, int points, int numberToComplete, int bonusPoints, int timesCompleted, bool isComplete) : base(goalType, title, description, points)
    {
        _numberToComplete = numberToComplete;
        _bonusPoints = bonusPoints;
        _timesCompleted = timesCompleted;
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
        Console.WriteLine($"[{done}] {_title} ({_description}) -- Currently completed: {_timesCompleted}/{_numberToComplete}");
    }
    public override string FileEntry()
    {
        return $"{_goalType}|{_title}|{_description}|{_points}|{_numberToComplete}|{_bonusPoints}|{_timesCompleted}|{_isComplete}";
    }
        public override int RecordGoalEvent()
    {
        _timesCompleted += 1;
        if (_timesCompleted >= _numberToComplete)
        {
            _isComplete = true;
            return _points + _bonusPoints;
        }
        return _points;
    }
}