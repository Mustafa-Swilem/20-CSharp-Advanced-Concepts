using System;
using System.Threading.Tasks;

namespace Async_TaskResult
{
    class Program
    {
        static async Task Main()
        {
            Task<int> resultTask = PerformAsyncOperation();

            Console.WriteLine("Doing some other work...");

            int result = await resultTask;

            Console.WriteLine($"Result: {result}");
        }

        static async Task<int> PerformAsyncOperation()
        {
            await Task.Delay(2000);
            return 42;
        }
    }
}