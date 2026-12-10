using System;

class Program
{
    static void Main(string[] args)
    {
        // Exceeding requirements:
        // I added a ranking system based on the player's total score.
        // Players can progress from Beginner to Legend.
        // The program displays a congratulatory message when
        // the player reaches a new rank.
        // I also added input validation and file error handling.

        Console.WriteLine("=========================");
        Console.WriteLine("      ETERNAL QUEST");
        Console.WriteLine("=========================");

        GoalManager manager = new GoalManager();
        manager.Start();
    }
}