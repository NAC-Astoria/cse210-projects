using System;
using System.Collections.Generic;
using System.IO;

// I have exceeded the requirements on this project by programming the random prompt generator so 
// that it will not give the same prompt twice.

class Program
{
    static void Main(string[] args)
    {
        bool quit = false;

        Journal myJournal = new Journal();
        PromptGenerator prompt1 = new PromptGenerator();

        List<string> _options = new List<string>
        {
            "Create new entry", 
            "Display journal", 
            "Save journal", 
            "Load journal",
            "Quit"
        };

        while (quit == false)
        {
            

            Console.WriteLine("Please select one of the following");
                
            for (int i = 0; i < _options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_options[i]}");
            }   

            Console.Write("What would you like to do? ");
            string _userSelection = Console.ReadLine();

            if (_userSelection == "1")
            {//create new entry 
                string _prompt = prompt1.GetPrompt();
                Console.WriteLine(_prompt);

                Console.Write("Write: ");
                Entry entry1 = new Entry();
                entry1._userEntry = Console.ReadLine();
                entry1._givenPrompt = _prompt;
                
                myJournal._entries.Add(entry1);               
            }
            else if (_userSelection == "2")
            {//display journal
                myJournal.Display();
            }
            else if (_userSelection == "3")
            {//save
                Console.Write("What is the file name? ");
                string _filename = Console.ReadLine();
                myJournal.Save(_filename);
            }
            else if (_userSelection == "4")
            {//load
                Console.Write("What is the file name? ");
                string _filename = Console.ReadLine();
                myJournal.Load(_filename);
            }
            else if (_userSelection == "5")
            {//quit
                quit = true;
            }
            else
            {
                Console.WriteLine("Sorry, that is not a valid input");
            }
        }
        Console.WriteLine("Have a nice day!");
    }
}