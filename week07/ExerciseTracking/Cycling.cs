public class Cycling : Activity
{
    private double _speedMph;

    public Cycling(DateTime date, int lengthMinutes, double speedMph)
        : base(date, lengthMinutes)
    {
        _speedMph = speedMph;
    }

    protected override string GetActivityName() => "Cycling";

    public override double GetDistance()
    {
        return (_speedMph * GetLengthMinutes()) / 60;
    }

    public override double GetSpeed()
    {
        return _speedMph;
    }

    public override double GetPace()
    {
        return GetLengthMinutes() / GetDistance();
    }
}