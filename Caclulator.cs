using System;

namespace Calculator
{
    // Calculator class for performing operations
    public class Calculator
    {
        public int Addition(int a, int b)
        {
            return a + b;
        }

        public int Subtraction(int a, int b)
        {
            return a - b;
        }

        public int Multiplication(int a, int b)
        {
            return a * b;
        }

        public double Division(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return (double)a / b;
        }
    }

    // Main class
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            Console.WriteLine("Enter the first integer:");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the second integer:");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int sum = calc.Addition(num1, num2);
            int difference = calc.Subtraction(num1, num2);
            int product = calc.Multiplication(num1, num2);
            double quotient;

            try
            {
                quotient = calc.Division(num1, num2);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
                quotient = double.NaN;
            }

            Console.WriteLine("Addition: " + sum);
            Console.WriteLine("Subtraction: " + difference);
            Console.WriteLine("Multiplication: " + product);
            Console.WriteLine("Division: " + quotient);

            // If-else to check if the sum is even or odd
            if (sum % 2 == 0)
            {
                Console.WriteLine("The sum (" + sum + ") is even.");
            }
            else
            {
                Console.WriteLine("The sum (" + sum + ") is odd.");
            }
        }
    }
}
