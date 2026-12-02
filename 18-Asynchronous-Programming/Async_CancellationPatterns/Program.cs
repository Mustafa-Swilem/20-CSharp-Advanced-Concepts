using System;
using System.Threading;
using System.Threading.Tasks;

namespace Async_CancellationPatterns
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var cts3 = new CancellationTokenSource();
            await DoCheck03(cts3);
        }

        static async Task DoCheck01(CancellationTokenSource cancellationTokenSource)
        {
            Task.Run(() =>
            {
                var input = Console.ReadKey();
                if (input.Key == ConsoleKey.Q)
                {
                    cancellationTokenSource.Cancel();
                    Console.WriteLine("\nTask has been cancelled !!!");
                }
            });

            while (!cancellationTokenSource.Token.IsCancellationRequested)
            {
                Console.Write("Checking ...");
                await Task.Delay(4000);
                Console.Write($" Completed on {DateTime.Now}");
                Console.WriteLine();
            }

            Console.WriteLine("Check was Terminated");
            cancellationTokenSource.Dispose();
        }

        static async Task DoCheck02(CancellationTokenSource cancellationTokenSource)
        {
            Task.Run(() =>
            {
                var input = Console.ReadKey();
                if (input.Key == ConsoleKey.Q)
                {
                    cancellationTokenSource.Cancel();
                    Console.WriteLine("\nTask has been cancelled !!!");
                }
            });

            while (true)
            {
                Console.Write("Checking ...");

                try
                {
                    await Task.Delay(4000, cancellationTokenSource.Token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }

                Console.Write($" Completed on {DateTime.Now}");
                Console.WriteLine();
            }

            Console.WriteLine("Check was Terminated");
            cancellationTokenSource.Dispose();
        }

        static async Task DoCheck03(CancellationTokenSource cancellationTokenSource)
        {
            Task.Run(() =>
            {
                var input = Console.ReadKey();
                if (input.Key == ConsoleKey.Q)
                {
                    cancellationTokenSource.Cancel();
                    Console.WriteLine("\nTask has been cancelled !!!");
                }
            });

            try
            {
                while (true)
                {
                    cancellationTokenSource.Token.ThrowIfCancellationRequested();
                    Console.Write("Checking ...");
                    await Task.Delay(4000);
                    Console.Write($" Completed on {DateTime.Now}");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Check was Terminated");
            cancellationTokenSource.Dispose();
        }
    }
}