using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Starting order processing...");

        Parallel.Invoke(
            () => Console.WriteLine($"Sending Confirmation - Thread: {Thread.CurrentThread.ManagedThreadId}"),

            () => Console.WriteLine($"Updating Inventory - Thread: {Thread.CurrentThread.ManagedThreadId}"),

            () => Console.WriteLine($"Processing Payment - Thread: {Thread.CurrentThread.ManagedThreadId}")
        );

        Console.WriteLine("All order operations completed!");
    }
}