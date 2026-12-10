public class SwimmingActivity : Activity
{
    private double _laps;
    public SwimmingActivity(string activityType, string date, double length, int laps)
    : base(activityType, date, length)
    {
        _laps = laps;
    }
    public override double GetDistance()
    {
        return _laps * 50 / 1000 * 0.62;
    }
    public override double GetSpeed()
    {
        return GetDistance() / GetLength() * 60;
    }
    public override double GetPace()
    {
        return GetLength() / GetDistance();
    }
}