
using System;
using System.Threading;

public class BreathingActivity : Activity
{
    // Constructor
    public BreathingActivity()
        : base(
            "Breathing",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    // Runs the breathing activity
    public void Run()
    {
        DisplayStartingMessage();

        int duration = GetDuration();
        int elapsedTime = 0;

        while (elapsedTime < duration)
        {
            Console.WriteLine();
            Console.WriteLine("Breathe in...");
            ShowCountdown(4);

            elapsedTime += 4;

            if (elapsedTime < duration)
            {
                Console.WriteLine();
                Console.WriteLine("Breathe out...");
                ShowCountdown(4);

                elapsedTime += 4;
            }
        }

        DisplayEndingMessage();
    }

    // Displays a countdown animation
    private void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }

        Console.WriteLine();
    }
}