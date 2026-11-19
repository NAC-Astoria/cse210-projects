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

    private List<string> _goalTypes = new List<string>
    {
        "Simple Goal",
        "Eternal Goal",
        "Checklist Goal"
    };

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
        for (int i = 0; i < _goalTypes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goalTypes[i]}");
        }

        Console.WriteLine("Which kind of goal would you like to create? ");
        string goalType = Console.ReadLine();

        Console.WriteLine("What is the name of your goal? ");
        string title = Console.ReadLine();

        Console.WriteLine("Give a short description of your goal: ");
        string description = Console.ReadLine();

        Console.WriteLine("How many points is this goal worth? ");
        string pointValueInput = Console.ReadLine();
        int pointValue = int.Parse(pointValueInput);

        if (goalType == "1")
        {   
            _goals.Add(new SimpleGoal(title, description, pointValue));
        }
        else if (goalType == "2")
        {
            _goals.Add(new EternalGoal(title, description, pointValue));
        }
        else if (goalType == "3")
        {
            Console.WriteLine("How many time does this goal need to be completed? ");
            string numberToCompleteInput = Console.ReadLine();
            int numberToComplete = int.Parse(numberToCompleteInput);

            _goals.Add(new ChecklistGoal(title, description, pointValue, numberToComplete));
        }
    }
    public void DispalyGoals()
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
            Goal loadedGoal = new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]));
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