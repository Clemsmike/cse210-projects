using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    // Add a new goal.
    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    // Display all goals.
    public void DisplayGoals()
    {
        Console.WriteLine("\nYour Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetStatus()} " +
                $"{_goals[i].GetName()} - " +
                $"{_goals[i].GetDescription()}"
            );
        }
    }

    // Record an event and update the score.
    public int RecordGoal(int goalNumber)
    {
        if (goalNumber < 1 || goalNumber > _goals.Count)
        {
            return 0;
        }

        int pointsEarned = _goals[goalNumber - 1].RecordEvent();

        _score += pointsEarned;

        return pointsEarned;
    }

    // Return current score.
    public int GetScore()
    {
        return _score;
    }
    // Determine the user's current quest level.
public int GetLevel()
{
    if (_score >= 6000)
        return 6;
    else if (_score >= 4000)
        return 5;
    else if (_score >= 2000)
        return 4;
    else if (_score >= 1000)
        return 3;
    else if (_score >= 500)
        return 2;
    else
        return 1;
}

// Assign a special title to each quest level.
public string GetLevelTitle()
{
    switch (GetLevel())
    {
        case 1:
            return "Beginner";

        case 2:
            return "Disciple";

        case 3:
            return "Faithful Servant";

        case 4:
            return "Spiritual Champion";

        case 5:
            return "Eternal Achiever";

        case 6:
            return "Master of the Quest";

        default:
            return "Beginner";
    }
}

    // Return total number of goals.
    public int GetGoalCount()
    {
        return _goals.Count;
    }

    // Save goals and score.
    public void SaveToFile(string filename)
    {
        List<string> lines = new List<string>();

        lines.Add(_score.ToString());

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetDetailsString());
        }

        File.WriteAllLines(filename, lines);
    }

    // Load goals and score.
    public void LoadFromFile(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("No saved file was found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0)
        {
            Console.WriteLine("The saved file is empty.");
            return;
        }

        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            switch (parts[0])
            {
                case "SimpleGoal":
                    _goals.Add(new SimpleGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        bool.Parse(parts[4])
                    ));
                    break;

                case "EternalGoal":
                    _goals.Add(new EternalGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3])
                    ));
                    break;

                case "ChecklistGoal":
                    _goals.Add(new ChecklistGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        int.Parse(parts[4]),
                        int.Parse(parts[5]),
                        int.Parse(parts[6])
                    ));
                    break;
            }
        }
    }
    // Return achievement badges earned based on the current score.
public List<string> GetAchievementBadges()
{
    List<string> badges = new List<string>();

    if (_score >= 100)
        badges.Add("First Steps");

    if (_score >= 500)
        badges.Add("Rising Star");

    if (_score >= 1000)
        badges.Add("Faithful Achiever");

    if (_score >= 2000)
        badges.Add("Quest Champion");

    if (_score >= 4000)
        badges.Add("Eternal Legend");

    if (_score >= 6000)
        badges.Add("Master of the Quest");

    return badges;
}
}