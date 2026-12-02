using System;
using System.Threading.Tasks;

namespace Async_ProgressCallback
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Action<int> progress = (p) =>
            {
                Console.Clear();
                Console.WriteLine($"{p}%");
            };

            await Copy(progress);

            Console.WriteLine("Task Completed!");
            Console.ReadKey();
        }

        static async Task Copy(Action<int> onProgressPercentChanged)
        {
            await Task.Run(() =>
            {
                for (int i = 0; i <= 100; i++)
                {
                    Task.Delay(50).Wait();

                    if (i % 10 == 0)
                    {
                        onProgressPercentChanged(i);
                    }
                }
            });
        }
    }
}