public class QuestSaveData
{
    public int Score { get; set; }
    public List<GoalSaveData> Goals { get; set; } = new List<GoalSaveData>();
}

public class GoalSaveData
{
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Points { get; set; }
    public bool IsComplete { get; set; }
    public int TargetCount { get; set; }
    public int CompletedCount { get; set; }
    public int BonusPoints { get; set; }
}