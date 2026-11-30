
using System;

public class ListingActivity : Activity
{
    // Constructor
    public ListingActivity()
        : base(
            "Listing",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }

    // Runs the listing activity
    public void Run()
    {
        DisplayStartingMessage();

        string[] prompts =
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };

        Random random = new Random();

        // Select a random listing prompt
        int promptIndex = random.Next(prompts.Length);

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompts[promptIndex]} ---");

        Console.WriteLine();
        Console.WriteLine("You may begin thinking about your responses...");
        ShowSpinner(5);

        // Start the listing period
        Console.WriteLine();
        Console.WriteLine("Start listing your responses below.");

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        int itemCount = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");

            string response = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(response))
            {
                itemCount++;
            }
        }

        // Display the number of items entered
        Console.WriteLine();
        Console.WriteLine($"You listed {itemCount} items.");

        DisplayEndingMessage();
    }
}