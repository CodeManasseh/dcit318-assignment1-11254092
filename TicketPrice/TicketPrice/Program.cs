
using System;

namespace TicketPriceCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Movie Theater Ticket Price Calculator");
            Console.WriteLine("Standard ticket price: GHC10");
            Console.WriteLine("Discount price (seniors 65+ and children 12-): GHC7");
            Console.Write("Please enter your age: ");

            // Read and validate user input
            if (int.TryParse(Console.ReadLine(), out int age) && age >= 0)
            {
                // Calculate ticket price
                int price = (age <= 12 || age >= 65) ? 7 : 10;

                Console.WriteLine($"\nYour ticket price is: GHC{price}");

                // Display additional information based on age group
                if (age <= 12)
                {
                    Console.WriteLine("Child discount applied");
                }
                else if (age >= 65)
                {
                    Console.WriteLine("Senior citizen discount applied");
                }
                else
                {
                    Console.WriteLine("Standard price applies");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid positive age.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

