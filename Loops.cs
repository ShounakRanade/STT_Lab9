using System;
using System.Collections.Generic;

namespace Loops
{
    public class NumberUtils
    {
        public void PrintWithForLoop()
        {
            Console.WriteLine("For loop:");
            for (int i = 1; i <= 10; i++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }

        public void PrintWithForEachLoop()
        {
            Console.WriteLine("Foreach loop:");
            List<int> numbers = new List<int>();
            for (int i = 1; i <= 10; i++) numbers.Add(i);
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }

        public int CalculateFactorial(int n)
        {
            int result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            NumberUtils utils = new NumberUtils();

            utils.PrintWithForLoop();
            utils.PrintWithForEachLoop();

            string input;
            do
            {
                Console.WriteLine("Enter any command (type 'exit' to stop):");
                input = Console.ReadLine();
            } while (input != "exit");

            Console.WriteLine("Enter a number to calculate its factorial:");
            if (int.TryParse(Console.ReadLine(), out int number) && number >= 0)
            {
                int factorial = utils.CalculateFactorial(number);
                Console.WriteLine("Factorial of " + number + " is " + factorial);
            }
            else
            {
                Console.WriteLine("Invalid input, please enter a non-negative integer.");
            }
        }
    }
}
