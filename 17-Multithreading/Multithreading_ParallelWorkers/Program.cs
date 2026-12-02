using System;
using System.Threading;

namespace Thread_ParallelWorkers
{
    class Program
    {
        static void Main(string[] args)
        {
            Thread t1 = new Thread(PrintEvenNumbers);
            Thread t2 = new Thread(PrintOddNumbers);
            Thread t3 = new Thread(PrintMultiplicationTable);

            t1.Start();
            t2.Start();
            t3.Start();

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("Main Thread: " + i);
                Thread.Sleep(500);
            }

            Console.ReadKey();
        }

        static void PrintEvenNumbers()
        {
            for (int i = 1; i <= 20; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine("Even Number: " + i);
                    Thread.Sleep(500);
                }
            }
        }

        static void PrintOddNumbers()
        {
            for (int i = 1; i <= 10; i++)
            {
                if (i % 2 != 0)
                {
                    Console.WriteLine("Odd Number: " + i);
                    Thread.Sleep(500);
                }
            }
        }

        static void PrintMultiplicationTable()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Multiplication Table of 5({i}) is: " + i * 5);
                Thread.Sleep(500);
            }
        }
    }
}