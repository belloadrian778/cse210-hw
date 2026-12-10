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

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine() ?? "6";

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    SaveGoals();
                    break;

                case "4":
                    LoadGoals();
                    break;

                case "5":
                    RecordEvent();
                    break;

                case "6":
                    Console.WriteLine("Thank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Your current rank: {GetRank()}");
    }

    private string GetRank()
    {
        if (_score >= 5000)
        {
            return "Legend";
        }
        else if (_score >= 2000)
        {
            return "Champion";
        }
        else if (_score >= 1000)
        {
            return "Adventurer";
        }
        else if (_score >= 500)
        {
            return "Explorer";
        }

        return "Beginner";
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string type = Console.ReadLine() ?? "";

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        string name = ReadText("What is the name of your goal? ");

        string description = ReadText(
            "What is a short description of it? ");

        int points = ReadNumber(
            "What is the amount of points associated with this goal? ", 1);

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ReadNumber(
                "How many times does this goal need to be accomplished? ", 1);

            int bonus = ReadNumber(
                "What is the bonus for accomplishing it that many times? ", 0);

            _goals.Add(new ChecklistGoal(
                name, description, points, target, bonus));
        }

        Console.WriteLine("Goal created successfully!");
    }

    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(value) && !value.Contains("|"))
            {
                return value;
            }

            Console.WriteLine("Enter text without the | character.");
        }
    }

    private int ReadNumber(string prompt, int minimum)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int number)
                && number >= minimum)
            {
                return number;
            }

            Console.WriteLine($"Please enter a number of at least {minimum}.");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You need to create a goal first.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();

        int choice = ReadNumber(
            "Which goal did you accomplish? ", 1);

        if (choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[choice - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already completed.");
            return;
        }

        string previousRank = GetRank();

        int earnedPoints = goal.RecordEvent();
        _score += earnedPoints;

        Console.WriteLine(
            $"Congratulations! You have earned {earnedPoints} points!");

        Console.WriteLine($"You now have {_score} points.");

        if (previousRank != GetRank())
        {
            Console.WriteLine();
            Console.WriteLine("*** LEVEL UP! ***");
            Console.WriteLine($"You reached the {GetRank()} rank!");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(
                        goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved successfully!");
        }
        catch (Exception)
        {
            Console.WriteLine("Unable to save the file.");
        }
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            int loadedScore = int.Parse(lines[0]);
            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                string type = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                if (type == "SimpleGoal")
                {
                    bool isComplete = bool.Parse(parts[4]);

                    loadedGoals.Add(new SimpleGoal(
                        name, description, points, isComplete));
                }
                else if (type == "EternalGoal")
                {
                    loadedGoals.Add(new EternalGoal(
                        name, description, points));
                }
                else if (type == "ChecklistGoal")
                {
                    int target = int.Parse(parts[4]);
                    int bonus = int.Parse(parts[5]);
                    int amountCompleted = int.Parse(parts[6]);

                    loadedGoals.Add(new ChecklistGoal(
                        name, description, points,
                        target, bonus, amountCompleted));
                }
                else
                {
                    throw new FormatException("Unknown goal type.");
                }
            }

            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine("Goals loaded successfully!");
        }
        catch (Exception)
        {
            Console.WriteLine("Unable to load the goal file.");
        }
    }
}