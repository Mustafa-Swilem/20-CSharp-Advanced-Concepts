using System;
using System.Threading;
using System.Threading.Tasks;

namespace AsynchronousProgramming_TaskDelayVsThreadSleep
{
    class Program
    {
        static void Main(string[] args)
        {
            DelayUsingTask(5000);
            SleepUsingThread(5000);
        }

        static void DelayUsingTask(int ms)
        {
            Task.Delay(ms).GetAwaiter().OnCompleted(() => Console.WriteLine($"Complete after Task.Delay :{ms}"));
        }

        static void SleepUsingThread(int ms)
        {
            Thread.Sleep(ms);
            Console.WriteLine($"Complete after  Thread.Sleep :{ms}");
        }
    }
}