using System;
using System.Collections.Generic;

// To exceed the requirements I made it so that the same word would not 
// be hidden more than once. I also made it so that a random number of 
// words would be hidden each time.

class Program
{
    static void Main(string[] args)
    {
        string userInput = " ";
        Random random = new Random();    

        Reference script1_ref = new Reference("John", 3, 16);
        string script1_text = "For God so loved the world, that he gave his only begotten Son, that whosoever believeth in him should not perish, but have everlasting life.";        
        Scripture script1 = new Scripture(script1_ref, script1_text);

        Reference script2_ref = new Reference("Proverbs", 3, 5, 6);
        string script2_text = "Trust in the Lord with all your heart and lean not on your own understanding; in all your ways submit to him, and he will make your paths straight."; 
        Scripture script2 = new Scripture(script2_ref, script2_text);

        Console.Clear();
        script2.DisplayText();

        while (userInput != "quit")
        {
            Console.Write("Hit enter to continue or type 'quit' to finish: ");
            userInput = Console.ReadLine();
            if( userInput == "quit")
            {
                break;
            }
            else
            {
                Console.Clear();

                int numberToHide = random.Next(1, 4);

                script2.HideRandomWords(numberToHide);
                script2.DisplayText();

                if (script2.IsCompletelyHidden())
                {
                    break;
                }
            }
        }

        
        
    }
}