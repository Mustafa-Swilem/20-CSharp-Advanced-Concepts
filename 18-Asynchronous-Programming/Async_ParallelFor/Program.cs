using System;
using System.Threading;
using System.Threading.Tasks;

namespace Async_ParallelForExample
{
    class Program
    {
        static void Main()
        {
            int numberOfIterations = 10;

            Parallel.For(1, numberOfIterations + 1, CheckNumber);

            Console.WriteLine("All numbers checked.");
        }

        static void CheckNumber(int number)
        {
            string result = number % 2 == 0 ? "Even" : "Odd";

            int threadId = Thread.CurrentThread.ManagedThreadId;

            Console.WriteLine(
                $"Number: {number}, Type: {result}, Thread: {threadId}"
            );
        }
    }
}