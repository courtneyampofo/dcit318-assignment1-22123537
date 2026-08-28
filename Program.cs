using System;

namespace DCIT318Assignment1
{
    class Program
    {
        static void Main(string[] args)
        {
            bool keepRunning = true;

            while (keepRunning)
            {
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine("    DCIT 318 - ASSIGNMENT 1      ");
                Console.WriteLine("=================================");
                Console.WriteLine("    Student ID: 22123537         ");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Grade Calculator");
                Console.WriteLine("2. Ticket Price Calculator");
                Console.WriteLine("3. Triangle Type Identifier");
                Console.WriteLine("4. Exit");
                Console.Write("\nSelect an option (1-4): ");

                string? choice = Console.ReadLine();

                Console.Clear();
                switch (choice)
                {
                    case "1":
                        RunGradeCalculator();
                        break;
                    case "2":
                        RunTicketPriceCalculator();
                        break;
                    case "3":
                        Console.WriteLine("Triangle Type Identifier coming soon...");
                        break;
                    case "4":
                        keepRunning = false;
                        Console.WriteLine("Exiting application. Goodbye!");
                        continue;
                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey();
            }
        }

        // TASK 1: Grade Calculator
        static void RunGradeCalculator()
        {
            Console.WriteLine("--- Grade Calculator ---");
            Console.Write("Enter a numerical grade (0-100): ");

            if (double.TryParse(Console.ReadLine(), out double grade) && grade >= 0 && grade <= 100)
            {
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

                Console.WriteLine($"\nNumerical Grade: {grade}");
                Console.WriteLine($"Letter Grade: {letterGrade}");
            }
            else
            {
                Console.WriteLine("\nError: Please enter a valid number between 0 and 100.");
            }
        }

        // TASK 2: Ticket Price Calculator
        static void RunTicketPriceCalculator()
        {
            Console.WriteLine("--- Ticket Price Calculator ---");
            Console.Write("Enter your age: ");

            if (int.TryParse(Console.ReadLine(), out int age) && age >= 0)
            {
                int ticketPrice;

                if (age >= 65 || age <= 12)
                {
                    ticketPrice = 7;
                }
                else
                {
                    ticketPrice = 10;
                }

                Console.WriteLine($"\nAge: {age}");
                Console.WriteLine($"Ticket Price: GHC{ticketPrice}");
            }
            else
            {
                Console.WriteLine("\nError: Please enter a valid non-negative age.");
            }
        }
    }
}
