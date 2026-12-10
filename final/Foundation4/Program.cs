using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        RunningActivity ra = new RunningActivity("Running", "09 Dec 2026", 30, 3);
        Console.WriteLine($"{ra.GetSummary()}");

        CyclingActivity ca = new CyclingActivity("Cycling", "24 Oct 2026", 45, 13);
        Console.WriteLine($"\n{ca.GetSummary()}");

        SwimmingActivity sa = new SwimmingActivity("Swimming", "08 Jul 2026", 20, 18);
        Console.WriteLine($"\n{sa.GetSummary()}");

        Console.WriteLine();
    }
}