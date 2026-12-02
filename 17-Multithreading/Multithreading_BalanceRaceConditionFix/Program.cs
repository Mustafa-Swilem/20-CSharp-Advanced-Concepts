using System;
using System.Threading;

namespace Multithreading_BalanceRaceConditionFix
{
    class Program
    {
        static int Balance = 1000;
        static object LockObject = new object();

        static void Main()
        {
            Thread t1 = new Thread(Withdraw100);
            Thread t2 = new Thread(Withdraw200);

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine($"After withdraw: {Balance}");

            Console.ReadKey();
        }

        static void Withdraw100()
        {
            lock (LockObject)
            {
                int temp = Balance;

                Thread.Sleep(100);

                Balance = temp - 100;

                Console.WriteLine("Withdraw 100: " + Balance);
            }
        }

        static void Withdraw200()
        {
            lock (LockObject)
            {
                int temp = Balance;

                Thread.Sleep(100);

                Balance = temp - 200;

                Console.WriteLine("Withdraw 200: " + Balance);
            }
        }
    }
}