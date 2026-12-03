using System;
using System.IO;

// Working on isComplete

class Program
{
    static void Main(string[] args)
    {
        bool quit = false;
        Menu theMenu = new Menu();

        while (quit == false)
        {
            theMenu.DisplayMenu();

            Console.Write("What would you like to do? ");
            string userSelection = Console.ReadLine();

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