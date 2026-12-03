public class ChecklistGoal : Goal
{
    public int _bonusPoints;
    public int _timesCompleted;
    public int _numberToComplete;
    public ChecklistGoal(string goalType, string title, string description, int points, int numberToComplete) : base(goalType, title, description, points)
    {
        _numberToComplete = numberToComplete;
    }

    public override bool IsComplete()
    {
        return false;
    }
    public override void DisplayGoal()
    {
        Console.WriteLine($"[ ] {_title} ({_description}) -- Currently completed: ");
    }
    public override string FileEntry()
    {
        return $"{_goalType}|{_title}|{_description}|{_points}|{_numberToComplete}";
    }
}