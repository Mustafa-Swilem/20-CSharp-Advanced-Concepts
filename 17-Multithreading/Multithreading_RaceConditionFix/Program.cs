using System;
using System.Threading;

namespace Multithreading_RaceConditionFix
{
    class Program
    {
        static int sharedCounter = 0;
        static object lockObject = new object();

        static void Main()
        {
            Thread t1 = new Thread(() => IncrementCounter("T1"));
            Thread t2 = new Thread(() => IncrementCounter("T2"));

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine("Final Counter Value: " + sharedCounter);
            Console.ReadKey();
        }

        static void IncrementCounter(string ThreadName)
        {
            for (int i = 0; i < 10; i++)
            {
                lock (lockObject)
                {
                    sharedCounter++;
                    Console.WriteLine(ThreadName + " : " + sharedCounter);
                    Thread.Sleep(500);
                }
            }
        }
    }
}