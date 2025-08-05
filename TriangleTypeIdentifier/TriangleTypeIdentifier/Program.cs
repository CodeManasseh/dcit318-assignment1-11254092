using System;

namespace TriangleTypeIdentifier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Triangle Type Identifier");
            Console.WriteLine("Enter the lengths of three sides of a triangle:");

            try
            {
                // Get and validate three side lengths
                Console.Write("Side 1: ");
                double side1 = GetPositiveDouble();

                Console.Write("Side 2: ");
                double side2 = GetPositiveDouble();

                Console.Write("Side 3: ");
                double side3 = GetPositiveDouble();

                // First check if sides can form a valid triangle
                if (IsValidTriangle(side1, side2, side3))
                {
                    string triangleType = DetermineTriangleType(side1, side2, side3);
                    Console.WriteLine($"\nThis is a {triangleType} triangle.");
                }
                else
                {
                    Console.WriteLine("\nThese sides do not form a valid triangle.");
                    Console.WriteLine("The sum of any two sides must be greater than the third side.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static double GetPositiveDouble()
        {
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
                {
                    return value;
                }
                Console.Write("Invalid input. Please enter a positive number: ");
            }
        }

        static bool IsValidTriangle(double a, double b, double c)
        {
            return a + b > c && a + c > b && b + c > a;
        }

        static string DetermineTriangleType(double a, double b, double c)
        {
            if (a == b && b == c)
                return "Equilateral (all three sides are equal)";

            if (a == b || a == c || b == c)
                return "Isosceles (two sides are equal)";

            return "Scalene (no sides are equal)";
        }
    }
}
