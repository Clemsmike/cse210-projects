using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("          ETERNAL QUEST");
            Console.WriteLine("==================================");

            Console.WriteLine($"Your Score: {manager.GetScore()}");
            Console.WriteLine($"Quest Level: {manager.GetLevel()}");
            Console.WriteLine($"Achievement Title: {manager.GetLevelTitle()}");

            // Display achievement badges.
            Console.WriteLine("\nACHIEVEMENT BADGES:");

            List<string> badges = manager.GetAchievementBadges();

            if (badges.Count == 0)
            {
                Console.WriteLine("No badges earned yet. Keep going!");
            }
            else
            {
                foreach (string badge in badges)
                {
                    Console.WriteLine($"🏆 {badge}");
                }
            }

            Console.WriteLine("\nMENU OPTIONS");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. Display Goals");
            Console.WriteLine("3. Record Goal Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Exit");

            Console.Write("\nSelect an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    manager.DisplayGoals();
                    break;

                case "3":
                    RecordGoal(manager);
                    break;

                case "4":
                    manager.SaveToFile("goals.txt");
                    Console.WriteLine("Goals saved successfully!");
                    break;

                case "5":
                    manager.LoadFromFile("goals.txt");
                    Console.WriteLine("Goals loaded successfully!");
                    break;

                case "6":
                    running = false;
                    Console.WriteLine("\nThank you for playing Eternal Quest!");
                    Console.WriteLine("Keep growing. Every achievement matters!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please select 1–6.");
                    break;
            }
        }
    }

    // Create goals of different types.
    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\n===== CREATE NEW GOAL =====");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("\nChoose a goal type: ");
        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine();

        Console.Write("Enter points: ");

        if (!int.TryParse(Console.ReadLine(), out int points) || points <= 0)
        {
            Console.WriteLine("Please enter a valid positive number of points.");
            return;
        }

        Goal goal = null;

        switch (type)
        {
            case "1":
                goal = new SimpleGoal(name, description, points);
                break;

            case "2":
                goal = new EternalGoal(name, description, points);
                break;

            case "3":
                Console.Write("Enter target completion count: ");

                if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
                {
                    Console.WriteLine("Target must be a positive number.");
                    return;
                }

                Console.Write("Enter bonus points: ");

                if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
                {
                    Console.WriteLine("Bonus cannot be negative.");
                    return;
                }

                goal = new ChecklistGoal(
                    name,
                    description,
                    points,
                    target,
                    bonus
                );
                break;
        }

        manager.AddGoal(goal);
        Console.WriteLine("\nGoal created successfully!");
    }

    // Record goal completion and award points.
    static void RecordGoal(GoalManager manager)
    {
        if (manager.GetGoalCount() == 0)
        {
            Console.WriteLine("\nYou have no goals to record.");
            return;
        }

        manager.DisplayGoals();

        Console.Write("\nEnter the goal number to record: ");

        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Please enter a valid number.");
            return;
        }

        int previousLevel = manager.GetLevel();
        int previousScore = manager.GetScore();

        int points = manager.RecordGoal(number);

        if (points > 0)
        {
            Console.WriteLine($"\nCongratulations! You earned {points} points.");
            Console.WriteLine($"Your new score is {manager.GetScore()}.");

            // Notify the user when a new level is reached.
            if (manager.GetLevel() > previousLevel)
            {
                Console.WriteLine("\n*** LEVEL UP! ***");
                Console.WriteLine($"You are now Level {manager.GetLevel()}!");
                Console.WriteLine($"New Title: {manager.GetLevelTitle()}");
            }

            // Notify the user when a new badge is earned.
            List<string> badges = manager.GetAchievementBadges();

            if (previousScore < 100 && manager.GetScore() >= 100)
                Console.WriteLine("New Achievement Unlocked: First Steps!");

            if (previousScore < 500 && manager.GetScore() >= 500)
                Console.WriteLine("New Achievement Unlocked: Rising Star!");

            if (previousScore < 1000 && manager.GetScore() >= 1000)
                Console.WriteLine("New Achievement Unlocked: Faithful Achiever!");

            if (previousScore < 2000 && manager.GetScore() >= 2000)
                Console.WriteLine("New Achievement Unlocked: Quest Champion!");

            if (previousScore < 4000 && manager.GetScore() >= 4000)
                Console.WriteLine("New Achievement Unlocked: Eternal Legend!");

            if (previousScore < 6000 && manager.GetScore() >= 6000)
                Console.WriteLine("New Achievement Unlocked: Master of the Quest!");
        }
        else
        {
            Console.WriteLine("\nNo points awarded.");
            Console.WriteLine("Check your goal selection or completion status.");
        }
    }
}