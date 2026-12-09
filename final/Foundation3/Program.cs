using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Event 1");
        Address address1 = new Address("123 Lecture Lane", "Rexburg", "Id");
        LectureEvent e1 = new LectureEvent("Lecture", "What's in a Name?", "A look into how a name can affect your life.", "January 1, 2027", "5:00pm", address1, "John Doe", 50);
        Console.WriteLine(e1.GetStandardDetails());
        Console.WriteLine(e1.GetFullDetails());
        Console.WriteLine(e1.GetShortDescription());

        Console.WriteLine("\n\nEvent 2");
        Address address2 = new Address("111 Wedding Way", "Rexburg", "Id");
        ReceptionEvent e2 = new ReceptionEvent("Reception", "Tom and Mindy's Wedding", "A party celebrating the union of Tom and Mindy", "June 8, 2028", "4:00pm", address2, true);
        Console.WriteLine(e2.GetStandardDetails());
        Console.WriteLine(e2.GetFullDetails());
        Console.WriteLine(e2.GetShortDescription());

        Console.WriteLine("\n\nEvent 3");
        Address address3 = new Address("585 Hike Place", "Rexburg", "Id");
        OutdoorEvent e3 = new OutdoorEvent("Outdoor Gathering", "Trek", "A pioneer experience", "July 17-21, 2027", "10:00am", address3, "Sunny");
        Console.WriteLine(e3.GetStandardDetails());
        Console.WriteLine(e3.GetFullDetails());
        Console.WriteLine(e3.GetShortDescription());
    }
}