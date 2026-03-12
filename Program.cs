using System;

namespace TechCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Title of the app
            Console.WriteLine("------------------------------");
            Console.WriteLine("  Simple .NET Console Calc    ");
            Console.WriteLine("------------------------------\n");

            // Variables to store numbers
            double num1 = 0; double num2 = 0;

            // Step 1: Input first number
            Console.Write("Enter your first number: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            // Step 2: Input second number
            Console.Write("Enter your second number: ");
            num2 = Convert.ToDouble(Console.ReadLine());

            // Step 3: Choose operation
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("+ : Add");
            Console.WriteLine("- : Subtract");
            Console.WriteLine("* : Multiply");
            Console.WriteLine("/ : Divide");
            Console.Write("Your choice: ");

            string operation = Console.ReadLine();

            // Step 4: Perform calculation
            switch (operation)
            {
                case "+":
                    Console.WriteLine($"Result: {num1} + {num2} = " + (num1 + num2));
                    break;
                case "-":
                    Console.WriteLine($"Result: {num1} - {num2} = " + (num1 - num2));
                    break;
                case "*":
                    Console.WriteLine($"Result: {num1} * {num2} = " + (num1 * num2));
                    break;
                case "/":
                    if (num2 != 0)
                        Console.WriteLine($"Result: {num1} / {num2} = " + (num1 / num2));
                    else
                        Console.WriteLine("Error: Cannot divide by zero!");
                    break;
                default:
                    Console.WriteLine("Invalid operation selected.");
                    break;
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}