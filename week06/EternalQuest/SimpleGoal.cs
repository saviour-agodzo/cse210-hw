public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string shortName, string description, int points, bool isComplete = false)
        : base(shortName, description, points)
    {
        _isComplete = isComplete;
    }

    public override bool IsComplete() => _isComplete;

    public override int RecordEvent()
    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;
        return GetPoints();
    }

    public override string GetStatusText()
    {
        string marker = _isComplete ? "X" : " ";
        return $"[{marker}] {GetShortName()} ({GetDescription()})";
    }

    public override GoalSaveData ToSaveData()
    {
        GoalSaveData data = CreateBaseSaveData("simple");
        data.IsComplete = _isComplete;
        return data;
    }
}