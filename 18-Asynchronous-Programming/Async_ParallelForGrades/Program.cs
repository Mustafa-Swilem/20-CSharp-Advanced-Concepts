using System;
using System.Threading;
using System.Threading.Tasks;

namespace Async_ParallelForGradesExample
{
    class Program
    {
        static void Main()
        {
            int[] grades = { 45, 80, 92, 33, 76, 88, 55, 100 };

            Parallel.For(0, grades.Length, i =>
            {
                int grade = grades[i];

                string result = grade >= 50 ? "Passed" : "Failed";

                int threadId = Thread.CurrentThread.ManagedThreadId;

                Console.WriteLine($"Student {i + 1}: Grade = {grade}, Result = {result}, Thread = {threadId}");
            });

            Console.WriteLine("All students processed.");
        }
    }
}