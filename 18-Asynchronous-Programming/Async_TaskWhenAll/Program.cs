using System;
using System.Threading.Tasks;

namespace Async_TaskWhenAllExample
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Multiple Tasks with Task.Run and Task.WhenAll ===");

            Task task1 = Task.Run(() => DownloadFile("Download File 1"));
            Task task2 = Task.Run(() => DownloadFile("Download File 2"));

            await Task.WhenAll(task1, task2);

            Console.WriteLine("\nTask 1 and 2 completed");
            Console.ReadKey();
        }

        static async Task DownloadFile(string taskName)
        {
            Console.WriteLine($"{taskName}: Started!");

            await Task.Delay(5000);

            Console.WriteLine($"{taskName}: Completed!");
        }
    }
}