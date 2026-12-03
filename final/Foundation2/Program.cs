using System;

class Program
{
    static void Main(string[] args)
    {
        //products
        Product apple = new Product("Apples", 1001, 0.60, 12);
        Product orange = new Product ("Oranges", 1002, 1.20, 12);
        Product banana = new Product("Bananas", 1003, 0.20, 7);
        Product watermelon = new Product("Watermelon", 1004, 8.00, 1);        
        Product kiwi = new Product("Kiwis", 1005, 1.60, 8);

        //customer 1 info
        Address address1 = new Address("111 abc road", "Rexburg", "Idaho", "United States");
        Customer customer1 = new Customer("Jane Doe", address1);
        Order order1 = new Order(customer1, [apple, orange, banana]);
        //customer 2 info
        Address address2 = new Address("gelato lane 46", "Milano", "Lombardy", "Italy");
        Customer customer2 = new Customer("Mario Plumb", address2);
        Order order2 = new Order(customer2, [watermelon, kiwi]);        

        //display orders
        Console.Clear();
        Console.WriteLine("Order 1:");
        Console.WriteLine($"Order Total: {order1.CalculateTotal():C}\n");
        Console.WriteLine($"Packing Label:\n{order1.GetPackingLabel()}");
        Console.WriteLine($"Shipping Address:\n{order1.GetShippingLabel()}");
        Console.WriteLine();

        Console.WriteLine("Order 2:");
        Console.WriteLine($"Order Total: {order2.CalculateTotal():C}\n");
        Console.WriteLine($"Packing Label:\n{order2.GetPackingLabel()}");
        Console.WriteLine($"Shipping Address:\n{order2.GetShippingLabel()}");
        Console.WriteLine();
    }
}