using System.Globalization;

public abstract class Activity
{
    private DateTime _date;
    private int _lengthMinutes;

    protected Activity(DateTime date, int lengthMinutes)
    {
        _date = date;
        _lengthMinutes = lengthMinutes;
    }

    protected int GetLengthMinutes()
    {
        return _lengthMinutes;
    }

    protected abstract string GetActivityName();

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        return string.Format(
            CultureInfo.InvariantCulture,
            "{0:dd MMM yyyy} {1} ({2} min) - Distance {3:F1} miles, Speed {4:F1} mph, Pace: {5:F1} min per mile",
            _date,
            GetActivityName(),
            _lengthMinutes,
            GetDistance(),
            GetSpeed(),
            GetPace());
    }
}