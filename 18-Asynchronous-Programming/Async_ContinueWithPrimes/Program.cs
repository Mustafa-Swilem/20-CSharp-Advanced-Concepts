using System;
using System.Threading.Tasks;

namespace Async_ContinueWithPrimes
{
    class Program
    {
        static void Main(string[] args)
        {
            Task<int> task = Task.Run(() => CountPrimeNumberInRange(1, 20000));

            task.ContinueWith((completedTask) =>
            {
                Console.WriteLine($"Result: {completedTask.Result}");
            });

            Console.WriteLine("Montor");

            Console.ReadKey();
        }

        static int CountPrimeNumberInRange(int lowerBound, int upperBound)
        {
            var count = 0;
            for (int i = lowerBound; i <= upperBound; i++)
            {
                if (i < 2) continue;

                var j = 2;
                var IsPrime = true;

                while (j <= i / 2)
                {
                    if (i % j == 0)
                    {
                        IsPrime = false;
                        break;
                    }
                    j++;
                }

                if (IsPrime)
                {
                    count++;
                }
            }

            return count;
        }
    }
}