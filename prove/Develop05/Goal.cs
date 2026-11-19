public abstract class Goal
{
    public string _title;
    public string _description;
    public int _points;

    public Goal(string title, string description, int points)
    {
        _title = title;
        _description = description;
        _points = points;
    }

    public abstract bool IsComplete();
    public abstract void DisplayGoal();
    public abstract string FileEntry();
}