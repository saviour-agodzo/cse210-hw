public class EternalGoal : Goal
{
    public EternalGoal(string shortName, string description, int points)
        : base(shortName, description, points)
    {
    }

    public override bool IsComplete() => false;

    public override int RecordEvent()
    {
        return GetPoints();
    }

    public override string GetStatusText()
    {
        return $"[ ] {GetShortName()} ({GetDescription()}) - Eternal";
    }

    public override GoalSaveData ToSaveData()
    {
        return CreateBaseSaveData("eternal");
    }
}