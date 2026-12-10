using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running("10 Dec 2026", 30, 3.0));
        activities.Add(new Cycling("10 Dec 2026", 45, 15.0));
        activities.Add(new Swimming("10 Dec 2026", 40, 30));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}