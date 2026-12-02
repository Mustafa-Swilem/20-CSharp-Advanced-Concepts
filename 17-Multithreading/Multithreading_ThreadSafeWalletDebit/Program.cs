using System;
using System.Threading;

namespace Multithreading_ThreadSafeWalletDebit
{
    class Wallet
    {
        public string Name { get; private set; }
        public int Bitcoins { get; private set; }

        private readonly object _lockObject = new object();

        public Wallet(string name, int bitcoins)
        {
            Name = name;
            Bitcoins = bitcoins;
        }

        public void Debit(int amount)
        {
            lock (_lockObject)
            {
                if (Bitcoins >= amount)
                {
                    Bitcoins -= amount;
                    Console.WriteLine($"[Thread Id: {Thread.CurrentThread.ManagedThreadId}, Name: {Thread.CurrentThread.Name}] -> Debit: -{amount} | Balance: {Bitcoins}");
                }
                else
                {
                    Console.WriteLine($"[Thread Id: {Thread.CurrentThread.ManagedThreadId}, Name: {Thread.CurrentThread.Name}] -> Debit Failed (Insufficient Balance): {amount}");
                }
            }
        }

        public void Credit(int amount)
        {
            lock (_lockObject)
            {
                Thread.Sleep(1000);
                Bitcoins += amount;
                Console.WriteLine($"[Thread Id: {Thread.CurrentThread.ManagedThreadId}, Name: {Thread.CurrentThread.Name}] -> Credit: +{amount} | Balance: {Bitcoins}");
            }
        }

        public override string ToString()
        {
            return $"[{Name} -> {Bitcoins} Bitcoins]";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Thread.CurrentThread.Name = "Main Thread";
            Console.WriteLine($"Current Thread: {Thread.CurrentThread.Name}\n");

            var wallet = new Wallet("Mustafa", 50);
            Console.WriteLine($"Initial State: {wallet}\n----------------------------------------");

            Thread t1 = new Thread(() => wallet.Debit(40));
            Thread t2 = new Thread(() => wallet.Debit(30));

            t1.Name = "T1";
            t2.Name = "T2";

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Final State: {wallet}");

            Console.ReadKey();
        }
    }
}