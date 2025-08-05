using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Grade Calculator");
            Console.Write("Enter a numerical grade (0-100): ");

            // Read user input
            string input = Console.ReadLine();
            int grade;

            // Validate input
            if (int.TryParse(input, out grade) && grade >= 0 && grade <= 100)
            {
                // Determine letter grade
                char letterGrade;
                if (grade >= 90)
                {
                    letterGrade = 'A';
                }
                else if (grade >= 80)
                {
                    letterGrade = 'B';
                }
                else if (grade >= 70)
                {
                    letterGrade = 'C';
                }
                else if (grade >= 60)
                {
                    letterGrade = 'D';
                }
                else
                {
                    letterGrade = 'F';
                }

                // Display the result
                Console.WriteLine($"Your letter grade is: {letterGrade}");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
            }

            // Wait for user to press a key before closing
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
