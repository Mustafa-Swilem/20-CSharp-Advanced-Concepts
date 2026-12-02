using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Async_ParallelForEachExample
{
    public class Program
    {
        static List<string> students = new List<string>
        {
            "Ahmed",
            "Ali",
            "Mustafa",
            "Omar",
            "Youssef",
            "Mona",
            "Sara",
            "Khaled"
        };

        static void ProcessStudent(string name)
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;

            Console.WriteLine(
                $"Student {name} is being processed. Thread: {threadId}"
            );
        }

        static void Main(string[] args)
        {
            Parallel.ForEach(students, ProcessStudent);

            Console.WriteLine("All students processed!");
        }
    }
}