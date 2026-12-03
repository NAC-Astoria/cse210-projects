using System.Reflection;

public class ListingActivity: Activity
{
    private List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"    
    };
    private int _itemCount;
    public ListingActivity()
    {
        _activityName = "Listing";
        _description = "This Activity weill help you reflect on the good things in your life by having you list as many things as you can in a certain area.";   
    }

    public List<string> GetUserList()
    {
        return [];
    }
    public void RunListingActivity()
    {
        DisplayStartingMessage();

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($" --- {GetPrompt(_prompts)} ---");
        Console.Write("\nYou may being in: ");
        DisplayCountdown(3);
        Console.WriteLine();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration); 
        while (DateTime.Now < endTime)
        {
            Console.Write($"> ");
            Console.ReadLine();  
            _itemCount++;      
        }
        Console.WriteLine($"You listed {_itemCount} items!");

        DisplayEndingMessage();
        Console.Clear();
    }
}