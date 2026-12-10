public abstract class Activity
{
    private string _activityType;
    private string _date;
    private double _length;

    public Activity(string activityType, string date, double length)
    {
        _activityType = activityType;
        _date = date;
        _length = length;
    }
    public double GetLength()
    {
        return _length;
    }
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public string GetSummary()
    {
        return $"{_date} {_activityType} ({_length} min)- Distance {GetDistance():F1} miles, Speed {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }
}