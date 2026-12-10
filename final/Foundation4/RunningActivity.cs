public class RunningActivity : Activity
{
    private double _distance;

    public RunningActivity(string activityType, string date, double length, double distance)
    : base(activityType, date, length)
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        return _distance / GetLength() * 60;
    }
    public override double GetPace()
    {
        return GetLength() / _distance;
    }
}