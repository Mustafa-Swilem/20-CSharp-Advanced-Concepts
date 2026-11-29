using System;
using static UsingStatic_MathHelperOperations.MathHelper;

namespace UsingStatic_MathHelperOperations
{
    public static class MathHelper
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
                return 0;
            }

            return a / b;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            double x = 20;
            double y = 5;

            Console.WriteLine($"Add: {Add(x, y)}");
            Console.WriteLine($"Subtract: {Subtract(x, y)}");
            Console.WriteLine($"Multiply: {Multiply(x, y)}");
            Console.WriteLine($"Divide: {Divide(x, y)}");
        }
    }
}