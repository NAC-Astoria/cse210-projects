public class CyclingActivity : Activity
{
    private double _speed;

    public CyclingActivity(string activityType, string date, double length, double speed)
    : base(activityType, date, length)
    {
        _speed = speed;
    }
    public override double GetDistance()
    {
        return _speed * (GetLength() / 60);
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        return 60 / _speed;
    }
}