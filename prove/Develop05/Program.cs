using System;
using System.IO;

// To exceed the requirements I have added a ranking system

class Program
{
    static void Main(string[] args)
    {
        bool quit = false;
        Menu theMenu = new Menu();

        while (quit == false)
        {
            theMenu.DisplayMenu();

            Console.Write("Select a choice from the menu: ");
            string userSelection = Console.ReadLine();
            Console.WriteLine();

            if (userSelection == "1")
            {//create new goal
                theMenu.CreateGoal();
            }
            else if (userSelection == "2")
            {//display goals
                theMenu.DisplayGoals();
            }
            else if (userSelection == "3")
            {//save
                Console.Write("What is the file name? ");
                string filename = Console.ReadLine();

                theMenu.Save(filename);
            }
            else if (userSelection == "4")
            {//load
                Console.Write("What is the file name? ");
                string filename = Console.ReadLine();

                theMenu.Load(filename);
            }
            else if (userSelection == "5")
            {//record event
                theMenu.RecordEvent();
            }
            else if (userSelection == "6")
            {//quit
                quit = true;
            }
            else
            {
                Console.WriteLine("Sorry, that is not a valid option.");
            }
        }
    }
}