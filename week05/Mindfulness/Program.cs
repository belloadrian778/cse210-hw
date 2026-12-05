using System;

// Exceeding requirements:
// 1. Reflection questions do not repeat until all questions have been used.
// 2. The program tracks completed activities and total mindfulness time.
// 3. The listing activity ends automatically when time expires.
// 4. The program validates the session duration.

class Program
{
    static void Main(string[] args)
    {
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;
        long totalSeconds = 0;

        string choice = "";

        while (choice != "5")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity statistics");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();

                    breathing.Run();

                    breathingCount++;
                    totalSeconds += breathing.GetDuration();
                    break;

                case "2":
                    ReflectingActivity reflecting = new ReflectingActivity();

                    reflecting.Run();

                    reflectingCount++;
                    totalSeconds += reflecting.GetDuration();
                    break;

                case "3":
                    ListingActivity listing = new ListingActivity();

                    listing.Run();

                    listingCount++;
                    totalSeconds += listing.GetDuration();
                    break;

                case "4":
                    Console.Clear();

                    Console.WriteLine("===== Activity Statistics =====");
                    Console.WriteLine();
                    Console.WriteLine($"Breathing activities: {breathingCount}");
                    Console.WriteLine($"Reflecting activities: {reflectingCount}");
                    Console.WriteLine($"Listing activities: {listingCount}");
                    Console.WriteLine();

                    Console.WriteLine($"Total activities: {breathingCount + reflectingCount + listingCount}");
                    Console.WriteLine($"Total mindfulness time: {totalSeconds} seconds");

                    Console.WriteLine();
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    break;

                case "5":
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}