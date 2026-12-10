using System.Drawing;

public class EternalGoal : Goal
{
    public int _timesCompleted;
    public EternalGoal(string goalType, string title, string description, int points) : base(goalType, title, description, points)
    {
        
    }

    public override bool IsComplete()
    {
        return false;
    }
    public override void DisplayGoal()
    {
        Console.WriteLine($"[ ] {_title} ({_description})");
    }
    public override string FileEntry()
    {
        return $"{_goalType}|{_title}|{_description}|{_points}";
    }
    public override int RecordGoalEvent()
    {
        return _points;
    }
}