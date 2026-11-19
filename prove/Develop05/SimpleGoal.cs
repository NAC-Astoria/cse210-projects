public class SimpleGoal : Goal
{
    //private bool _isComplete;

    public SimpleGoal(string title, string description, int points) : base(title, description, points)
    {
        
    }
    public override bool IsComplete()
    {
        return false;
    }
    public override void DisplayGoal()
    {
        Console.WriteLine($"{_title} ({_description}).");
    }
    public override string FileEntry()
    {
        return $"{_title}|{_description}|{_points}";
    }
}