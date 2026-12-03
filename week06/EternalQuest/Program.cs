public class Program
{
    private const string DefaultFileName = "eternalquest.json";

    public static void Main()
    {
        // Creativity enhancement: the quest has a level system. Every 500 points,
        // the user advances one level; the current level and points to the next one
        // are shown with the score. Levels are based on the saved score.
        GoalManager manager = new GoalManager();
        bool quit = false;

        while (!quit)
        {
            Console.WriteLine("\nEternal Quest Menu");
            Console.WriteLine("1. Show score and level");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Create a new goal");
            Console.WriteLine("4. Record a goal event");
            Console.WriteLine("5. Save goals and score");
            Console.WriteLine("6. Load goals and score");
            Console.WriteLine("7. Quit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    DisplayScore(manager);
                    break;
                case "2":
                    DisplayGoals(manager);
                    break;
                case "3":
                    CreateGoal(manager);
                    break;
                case "4":
                    RecordGoal(manager);
                    break;
                case "5":
                    SaveGoals(manager);
                    break;
                case "6":
                    LoadGoals(manager);
                    break;
                case "7":
                    quit = true;
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 7.");
                    break;
            }
        }

        Console.WriteLine("Keep going on your Eternal Quest!");
    }

    private static void DisplayScore(GoalManager manager)
    {
        Console.WriteLine($"\nYou have {manager.GetScore()} points.");
        Console.WriteLine($"Level {manager.GetLevel()} - {manager.GetPointsToNextLevel()} points until the next level.");
    }

    private static void DisplayGoals(GoalManager manager)
    {
        Console.WriteLine("\nYour goals:");
        if (manager.GetGoals().Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        for (int i = 0; i < manager.GetGoals().Count; i++)
        {
            Console.WriteLine($"{i + 1}. {manager.GetGoals()[i].GetStatusText()}");
        }
    }

    private static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nGoal types:");
        Console.WriteLine("1. Simple goal (complete once)");
        Console.WriteLine("2. Eternal goal (repeat as often as you like)");
        Console.WriteLine("3. Checklist goal (complete a target number of times)");
        int type = ReadInt("Choose a goal type: ", 1, 3);

        Console.Write("Goal name: ");
        string name = ReadRequiredText();
        Console.Write("Goal description: ");
        string description = ReadRequiredText();
        int points = ReadInt("Points for each completion: ", 1, int.MaxValue);

        Goal goal;
        if (type == 1)
        {
            goal = new SimpleGoal(name, description, points);
        }
        else if (type == 2)
        {
            goal = new EternalGoal(name, description, points);
        }
        else
        {
            int targetCount = ReadInt("How many completions are required? ", 1, int.MaxValue);
            int bonusPoints = ReadInt("Bonus points for reaching the target: ", 0, int.MaxValue);
            goal = new ChecklistGoal(name, description, points, targetCount, bonusPoints);
        }

        manager.AddGoal(goal);
        Console.WriteLine("Goal created.");
    }

    private static void RecordGoal(GoalManager manager)
    {
        if (manager.GetGoals().Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        DisplayGoals(manager);
        int choice = ReadInt("Which goal did you accomplish? ", 1, manager.GetGoals().Count);
        int oldLevel = manager.GetLevel();
        int pointsEarned = manager.RecordGoal(choice - 1);

        if (pointsEarned == 0)
        {
            Console.WriteLine("That goal is already complete, so no points were added.");
        }
        else
        {
            Console.WriteLine($"Congratulations! You earned {pointsEarned} points.");
            DisplayScore(manager);
            if (manager.GetLevel() > oldLevel)
            {
                Console.WriteLine($"Level up! You reached level {manager.GetLevel()}!");
            }
        }
    }

    private static void SaveGoals(GoalManager manager)
    {
        string fileName = ReadFileName();
        try
        {
            manager.Save(fileName);
            Console.WriteLine($"Goals and score saved to {fileName}.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not save the file: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Could not save the file: {exception.Message}");
        }
    }

    private static void LoadGoals(GoalManager manager)
    {
        string fileName = ReadFileName();
        try
        {
            manager.Load(fileName);
            Console.WriteLine($"Goals and score loaded from {fileName}.");
            DisplayScore(manager);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Could not find {fileName}.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not load the file: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Could not load the file: {exception.Message}");
        }
        catch (System.Text.Json.JsonException)
        {
            Console.WriteLine("The file is not a valid Eternal Quest save file.");
        }
        catch (InvalidDataException exception)
        {
            Console.WriteLine($"Could not load the file: {exception.Message}");
        }
    }

    private static string ReadFileName()
    {
        Console.Write($"File name (press Enter for {DefaultFileName}): ");
        string? input = Console.ReadLine()?.Trim();
        return string.IsNullOrWhiteSpace(input) ? DefaultFileName : input;
    }

    private static string ReadRequiredText()
    {
        while (true)
        {
            string? value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.Write("Please enter some text: ");
        }
    }

    private static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine(); 
            if (int.TryParse(input, out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Enter a whole number from {minimum} to {maximum}.");
        }
    }
}