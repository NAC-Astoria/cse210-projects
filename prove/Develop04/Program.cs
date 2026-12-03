using System;

// To exceed the requirements I have made it so that no prompt will be repeated.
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
            string userChoice = Console.ReadLine();

            if (userChoice == "1")
            {
                BreathingActivity ba = new BreathingActivity();
                ba.RunBreathingActivity();
            }
            else if (userChoice == "2")
            {
                ReflectingActivity ra = new ReflectingActivity();
                ra.RunRelectingActivity();
            }
            else if (userChoice == "3")
            {
                ListingActivity la = new ListingActivity();
                la.RunListingActivity();
            }
            else if (userChoice == "4")
            {
                quit = true;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Sorry, that is not an option");
            }
        }        
    }
}