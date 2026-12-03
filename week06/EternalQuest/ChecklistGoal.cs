public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _completedCount;
    private int _bonusPoints;

    public ChecklistGoal(
        string shortName,
        string description,
        int points,
        int targetCount,
        int bonusPoints,
        int completedCount = 0)
        : base(shortName, description, points)
    {
        _targetCount = targetCount;
        _bonusPoints = bonusPoints;
        _completedCount = Math.Min(completedCount, targetCount);
    }

    public override bool IsComplete() => _completedCount >= _targetCount;

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _completedCount++;
        int awardedPoints = GetPoints();

        if (IsComplete())
        {
            awardedPoints += _bonusPoints;
        }

        return awardedPoints;
    }

    public override string GetStatusText()
    {
        string marker = IsComplete() ? "X" : " ";
        return $"[{marker}] {GetShortName()} ({GetDescription()}) - Completed {_completedCount}/{_targetCount} times";
    }

    public override GoalSaveData ToSaveData()
    {
        GoalSaveData data = CreateBaseSaveData("checklist");
        data.TargetCount = _targetCount;
        data.CompletedCount = _completedCount;
        data.BonusPoints = _bonusPoints;
        return data;
    }
}