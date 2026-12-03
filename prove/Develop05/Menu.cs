using System.IO;
public class Menu
{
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
    public void DisplayMenu()
    {
        Console.WriteLine($"\nYou have {_pointTotal} points.\n");

        for (int i = 0; i < _options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_options[i]}");
        }
    }
    public void CreateGoal()
    {
        Console.WriteLine("The goal types are: ");
        for (int i = 0; i < _goalOptions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goalOptions[i]}");
        }

        Console.WriteLine("Which kind of goal would you like to create? ");
        string goalOption = Console.ReadLine();

        Console.WriteLine("What is the name of your goal? ");
        string title = Console.ReadLine();

        Console.WriteLine("Give a short description of your goal: ");
        string description = Console.ReadLine();

        Console.WriteLine("How many points is this goal worth? ");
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
            Console.WriteLine("How many time does this goal need to be completed? ");
            string numberToCompleteInput = Console.ReadLine();
            int numberToComplete = int.Parse(numberToCompleteInput);

            _goals.Add(new ChecklistGoal(_goalType, title, description, pointValue, numberToComplete));
        }
    }
    public void DisplayGoals()
    {   
        foreach (Goal goal in _goals)
        {
            goal.DisplayGoal();
        }
        
    }
    public void Save(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.FileEntry());
            }
        }
    }
    public void Load(string filename)
    {
        string[] lines = System.IO.File.ReadAllLines(filename);

        foreach (string line in lines)
        {
            string[] parts = line.Split("|");
            string goalType = parts[0];

            if (goalType == "Simple")
            {
                string title = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                _goals.Add(new SimpleGoal(goalType, title, description, points));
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
                

                _goals.Add(new ChecklistGoal(goalType, title, description, points, numberToComplete));
            }
        }
    }
    public void RecordEvent()
    {   
        Console.WriteLine("The goals are:");
        for (int i = 0 ; i < _goals.Count; i++)
        {
            Console.Write($"{i + 1}.");
            _goals[i].DisplayGoal();
        }  
            Console.WriteLine("Which goal would you like to record an event for? ");
            string goalEvent = Console.ReadLine();

        
    }
}