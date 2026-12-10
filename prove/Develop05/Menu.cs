using System.IO;
public class Menu
{
    private string _rank;
    private int _pointTotal = 0;
    private List<Goal> _goals = new List<Goal>();
    private List<string> _options = new List<string>
    {
        "Create new goal",
        "Display goals", 
        "Save", 
        "Load",
        "Record event",
        "Quit"
    };

    private List<string> _goalOptions = new List<string>
    {
        "Simple Goal",
        "Eternal Goal",
        "Checklist Goal"
    };
    private string _goalType;
    public Menu()
    {
        
    }
    public string GetRank()
    {
        if (_pointTotal >= 10000)
        {
            _rank = "Goal Overlord";
        }
        else if (_pointTotal >= 1000)
        {
            _rank = "Goal Master";
        }
        else if (_pointTotal >= 500)
        {
            _rank = "Goal Getter";
        }
        else
        {
            _rank = "Goal Sprout";
        }
        return _rank;
    }
    public void DisplayMenu()
    {
        Console.WriteLine($"\nYou have {_pointTotal} points.");
        Console.WriteLine($"Your current rank is: {GetRank()}\n");

        Console.WriteLine("Menu Options:");
        for (int i = 0; i < _options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_options[i]}");
        }
    }
    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are: ");
        for (int i = 0; i < _goalOptions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goalOptions[i]}");
        }

        Console.Write("Which type of goal would you like to create? ");
        string goalOption = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string title = Console.ReadLine();

        Console.Write("Give a short description of your goal: ");
        string description = Console.ReadLine();

        Console.Write("How many points is this goal worth? ");
        string pointValueInput = Console.ReadLine();
        int pointValue = int.Parse(pointValueInput);

        if (goalOption == "1")
        {   
            _goalType = "Simple";
            _goals.Add(new SimpleGoal(_goalType, title, description, pointValue));
        }
        else if (goalOption == "2")
        {
            _goalType = "Eternal";
            _goals.Add(new EternalGoal(_goalType, title, description, pointValue));
        }
        else if (goalOption == "3")
        {            
            _goalType = "Checklist";

            Console.Write("How many time does this goal need to be completed? ");
            int numberToComplete = int.Parse(Console.ReadLine());

            Console.Write("How many bonus points are associated with this goal? ");
            int bonusPoints = int.Parse(Console.ReadLine());

            _goals.Add(new ChecklistGoal(_goalType, title, description, pointValue, numberToComplete, bonusPoints));
        }
    }
    public void DisplayGoals()
    {   
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            _goals[i].DisplayGoal();
        }
    }
    public void Save(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_pointTotal);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.FileEntry());
            }
        }
    }
    public void Load(string filename)
    {
        string[] lines = System.IO.File.ReadAllLines(filename);

        _pointTotal = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split("|");
            string goalType = parts[0];

            if (goalType == "Simple")
            {
                string title = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                bool isComplete = bool.Parse(parts[4]);

                _goals.Add(new SimpleGoal(goalType, title, description, points, isComplete));
            }
            else if (goalType == "Eternal")
            {
                string title = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                _goals.Add(new EternalGoal(goalType, title, description, points));
            }
            else if (goalType == "Checklist")
            {
                string title = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                int numberToComplete = int.Parse(parts[4]);
                int bonusPoints = int.Parse(parts[5]);
                int timesCompleted = int.Parse(parts[6]);
                bool isComplete = bool.Parse(parts[7]);

                _goals.Add(new ChecklistGoal(goalType, title, description, points, numberToComplete, bonusPoints, timesCompleted, isComplete));
            }
        }
    }
    public void RecordEvent()
    {   
        Console.WriteLine("The goals are:");
        for (int i = 0 ; i < _goals.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            Console.WriteLine($"{_goals[i].GetTitle()}");
        }  
    
        Console.Write("Which goal would you like to record an event for? ");
        int goalNumber = int.Parse(Console.ReadLine()) - 1;

        Goal goalEvent = _goals[goalNumber];
        int pointsEarned = goalEvent.RecordGoalEvent();

        Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
        _pointTotal += pointsEarned;
        Console.WriteLine($"You now have {_pointTotal} points");

        if (_pointTotal >= 500)
        {
            if (_rank != "Goal Overlord")
            Console.WriteLine($"You have earned the rank of {GetRank()}!");
            else if (_rank != "Goal Master")
            Console.WriteLine($"You have earned the rank of {GetRank()}!");
            else if (_rank != "Goal Getter")
            Console.WriteLine($"You have earned the rank of {GetRank()}!");
        }
    }
}