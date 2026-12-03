public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    protected Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    protected string GetShortName() => _shortName;
    protected string GetDescription() => _description;
    protected int GetPoints() => _points;

    public abstract bool IsComplete();
    public abstract int RecordEvent();
    public abstract string GetStatusText();
    public abstract GoalSaveData ToSaveData();

    protected GoalSaveData CreateBaseSaveData(string type)
    {
        return new GoalSaveData
        {
            Type = type,
            Name = _shortName,
            Description = _description,
            Points = _points
        };
    }

    public static Goal FromSaveData(GoalSaveData data)
    {
        return data.Type switch
        {
            "simple" => new SimpleGoal(data.Name, data.Description, data.Points, data.IsComplete),
            "eternal" => new EternalGoal(data.Name, data.Description, data.Points),
            "checklist" => new ChecklistGoal(
                data.Name,
                data.Description,
                data.Points,
                data.TargetCount,
                data.BonusPoints,
                data.CompletedCount),
            _ => throw new InvalidDataException($"Unknown goal type: {data.Type}")
        };
    }
}