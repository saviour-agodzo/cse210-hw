using System.Text.Json;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private const int PointsPerLevel = 500;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public int GetScore() => _score;
    public int GetLevel() => (_score / PointsPerLevel) + 1;
    public int GetPointsToNextLevel() => PointsPerLevel - (_score % PointsPerLevel);
    public IReadOnlyList<Goal> GetGoals() => _goals.AsReadOnly();

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public int RecordGoal(int zeroBasedIndex)
    {
        int pointsEarned = _goals[zeroBasedIndex].RecordEvent();
        _score += pointsEarned;
        return pointsEarned;
    }

    public void Save(string fileName)
    {
        QuestSaveData saveData = new QuestSaveData
        {
            Score = _score,
            Goals = _goals.Select(goal => goal.ToSaveData()).ToList()
        };

        string json = JsonSerializer.Serialize(saveData, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(fileName, json);
    }

    public void Load(string fileName)
    {
        string json = File.ReadAllText(fileName);
        QuestSaveData saveData = JsonSerializer.Deserialize<QuestSaveData>(json)
            ?? throw new InvalidDataException("The save file did not contain quest data.");

        _score = saveData.Score;
        _goals = (saveData.Goals ?? new List<GoalSaveData>())
            .Select(Goal.FromSaveData)
            .ToList();
    }
}