using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        int completedActivities = 0;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("Welcome to the Mindfulness Program!");
            Console.WriteLine();
            Console.WriteLine("Please select an activity:");
            Console.WriteLine();
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine();
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    completedActivities++;
                    break;

                case "2":
                    ReflectionActivity reflection = new ReflectionActivity();
                    reflection.Run();
                    completedActivities++;
                    break;

                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    completedActivities++;
                    break;

                case "4":
                    running = false;

                    Console.WriteLine();
                    Console.WriteLine("Thank you for using the Mindfulness Program.");
                    Console.WriteLine();
                    Console.WriteLine("SESSION COMPLETION SUMMARY");
                    Console.WriteLine("--------------------------");
                    Console.WriteLine($"Activities completed: {completedActivities}");

                    if (completedActivities == 0)
                    {
                        Console.WriteLine("You haven't completed any activities yet. Come back and give them a try!");
                    }
                    else if (completedActivities == 1)
                    {
                        Console.WriteLine("Well done! Every step towards mindfulness matters.");
                    }
                    else
                    {
                        Console.WriteLine("Outstanding! You have made a great commitment to your well-being.");
                    }

                    Console.WriteLine();
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Invalid selection. Please choose 1, 2, 3, or 4.");
                    Console.WriteLine("Press Enter to continue.");
                    Console.ReadLine();
                    break;
            }

            if (running && choice != "4")
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the main menu.");
                Console.ReadLine();
            }
        }
    }
}

/*
CREATIVITY AND EXCEEDING REQUIREMENTS:
I added a session completion summary that tracks the number
of mindfulness activities completed and provides encouraging
feedback when the user exits the program. This enhancement
makes the program more interactive and encourages users
to maintain their mindfulness practice.
*/