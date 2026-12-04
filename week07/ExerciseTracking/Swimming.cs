public class Swimming : Activity
{
    private int _laps;
    private const double MetersPerLap = 50;
    private const double MilesPerKilometer = 0.62;

    public Swimming(DateTime date, int lengthMinutes, int laps)
        : base(date, lengthMinutes)
    {
        _laps = laps;
    }

    protected override string GetActivityName() => "Swimming";

    public override double GetDistance()
    {
        double distanceKilometers = (_laps * MetersPerLap) / 1000;
        return distanceKilometers * MilesPerKilometer;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetLengthMinutes()) * 60;
    }

    public override double GetPace()
    {
        return GetLengthMinutes() / GetDistance();
    }
}