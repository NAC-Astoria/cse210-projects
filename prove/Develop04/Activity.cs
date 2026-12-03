public class Activity
{
    protected string _activityName;
    protected string _description;
    protected int _duration;
    private List<int> _numbers = new List<int>();
    Random _random = new Random();

    public Activity()
    {
        _activityName = "";
        _description = "";
        _duration = 0;
    }
    public Activity(string activityName, string description, int duration)
    {
        _activityName = activityName;
        _description = description;
        _duration = duration;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_activityName} Activity.\n");
        Console.WriteLine(_description);
        _duration = GetDuration();

        Console.Clear();
        Console.Write("Get ready...");
        DisplaySpinner(3);
        Console.WriteLine();
    }
    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!!");
        DisplaySpinner(1);
        Console.WriteLine($"\nYou have completed another {_duration} seconds of the {_activityName} Activity");
        DisplaySpinner(2);
    }
    public int GetDuration()
    {
        Console.Write("\nHow long, in seconds, would you like your session to be? ");
        string userDuration = Console.ReadLine();
        _duration = int.Parse(userDuration);
        return _duration;
    }
    public string GetPrompt(List<string> list)
    {
        if (_numbers.Count >= list.Count)
        {
            _numbers.Clear();
        }

        int index;
        do
        {
            index = _random.Next(0, list.Count);
        } while (_numbers.Contains(index));

        _numbers.Add(index);
        return list[index];
    }
    public void DisplaySpinner(int seconds)
    {
        List<string> animationStrings = new List<string>();
        animationStrings.Add("|");
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);

        int num = 0;

        while (DateTime.Now < endTime)
        {
            string s = animationStrings[num];
            Console.Write(s);
            Thread.Sleep(200);
            Console.Write("\b \b"); 

            num++;

            if (num >= animationStrings.Count)
                {
                    num = 0;
                }
            
        }
    }
    public void DisplayCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }       
    }


}

