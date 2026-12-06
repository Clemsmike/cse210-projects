using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create activities of different types.
        Running running = new Running(
            new DateTime(2026, 12, 1), 30, 5.0);

        Cycling cycling = new Cycling(
            new DateTime(2026, 12, 2), 30, 20.0);

        Swimming swimming = new Swimming(
            new DateTime(2026, 12, 3), 30, 20);

        // Store all activities in the same list.
        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display the summary of each activity.
        Console.WriteLine("EXERCISE TRACKING PROGRAM");
        Console.WriteLine("========================");

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}