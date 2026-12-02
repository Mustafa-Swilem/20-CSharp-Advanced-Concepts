using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Starting workshop operations...");

        Parallel.Invoke(
            LoadCustomers,
            LoadVehicles,
            GenerateReport
        );

        Console.WriteLine("All workshop operations completed!");
    }

    static void LoadCustomers()
    {
        Console.WriteLine($"Loading Customers - Thread: {Thread.CurrentThread.ManagedThreadId}");
    }

    static void LoadVehicles()
    {
        Console.WriteLine($"Loading Vehicles - Thread: {Thread.CurrentThread.ManagedThreadId}");
    }

    static void GenerateReport()
    {
        Console.WriteLine($"Generating Report - Thread: {Thread.CurrentThread.ManagedThreadId}");
    }
}