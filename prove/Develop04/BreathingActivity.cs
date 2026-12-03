public class BreathingActivity: Activity
{
    private int _breathLength;
    public BreathingActivity()
    {
        _activityName = "Breathing";
        _description = "This Activity weill help you relax by walking you through breathing in and out slowly. Clear your mind and focus on you breathing";
        _breathLength = 5;
    }
    public void RunBreathingActivity()
    {
        DisplayStartingMessage();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);  

        while (DateTime.Now < endTime)
        {
            Console.Write("\nBreath in...");
            DisplayCountdown(_breathLength);
            Console.WriteLine("");
            Console.Write("Breath out...");
            DisplayCountdown(_breathLength);
            Console.WriteLine("");        
        }
        
        DisplayEndingMessage();
        Console.Clear();
    }
}