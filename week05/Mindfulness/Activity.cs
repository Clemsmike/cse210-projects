using System;
using System.Threading;

public class Activity
{
    // Private member variables
    private string _name;
    private string _description;
    private int _duration;

    // Constructor
    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    // Displays the starting message
    public void DisplayStartingMessage()
    {
        Console.WriteLine();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        // Validate the duration entered by the user
        bool validDuration = false;

        while (!validDuration)
        {
            Console.Write("How long, in seconds, would you like for your session? ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out _duration) && _duration > 0)
            {
                validDuration = true;
            }
            else
            {
                Console.WriteLine("Please enter a valid positive number.");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    // Displays a spinner animation
    public void ShowSpinner(int seconds)
    {
        string[] animation = { "|", "/", "-", "\\" };

        for (int i = 0; i < seconds * 4; i++)
        {
            Console.Write(animation[i % 4]);
            Thread.Sleep(250);
            Console.Write("\b \b");
        }
    }

    // Returns the activity duration
    public int GetDuration()
    {
        return _duration;
    }

    // Displays the ending message
    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Good job! You have done a great job.");

        ShowSpinner(2);

        Console.WriteLine();
        Console.WriteLine($"You have completed the {_name} activity for {_duration} seconds.");

        ShowSpinner(3);

        Console.WriteLine();
    }
}