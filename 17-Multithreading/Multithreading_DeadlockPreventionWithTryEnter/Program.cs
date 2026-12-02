using System;
using System.Threading;

namespace Multithreading_DeadlockPreventionWithTryEnter
{
    class Wallet
    {
        public string Name { get; private set; }
        public int Bitcoins { get; private set; }

        public Wallet(string name, int bitcoins)
        {
            Name = name;
            Bitcoins = bitcoins;
        }

        public void Debit(int amount)
        {
            Bitcoins -= amount;
        }

        public void Credit(int amount)
        {
            Bitcoins += amount;
        }

        public override string ToString()
        {
            return $"[{Name} -> {Bitcoins} Bitcoins]";
        }
    }

    class TransferManager
    {
        public Wallet From { get; set; }
        public Wallet To { get; set; }
        public int AmountToTransfer { get; set; }

        public TransferManager(Wallet from, Wallet to, int amountToTransfer)
        {
            From = from;
            To = to;
            AmountToTransfer = amountToTransfer;
        }

        public void Transfer()
        {
            Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock ... {From}");

            lock (From)
            {
                Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired ... {From}");
                Thread.Sleep(1000);
                Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock ... {To}");

                if (Monitor.TryEnter(To, 1000))
                {
                    try
                    {
                        Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired ... {To}");

                        if (From.Bitcoins >= AmountToTransfer)
                        {
                            From.Debit(AmountToTransfer);
                            To.Credit(AmountToTransfer);
                            Console.WriteLine($"{Thread.CurrentThread.Name}: Transfer successful!");
                        }
                        else
                        {
                            Console.WriteLine($"{Thread.CurrentThread.Name}: Transfer failed, insufficient balance.");
                        }
                    }
                    finally
                    {
                        Monitor.Exit(To);
                    }
                }
                else
                {
                    Console.WriteLine($"{Thread.CurrentThread.Name}: Could not acquire lock on {To.Name}, transaction aborted to prevent Deadlock.");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Thread.CurrentThread.Name = "Main Thread";

            var wallet1 = new Wallet("Issam", 100);
            var wallet2 = new Wallet("Reem", 50);

            Console.WriteLine("\nBefore Transaction");
            Console.WriteLine("\n----------------------------------------");
            Console.Write(wallet1 + ", "); Console.Write(wallet2); Console.WriteLine();

            Console.WriteLine("\nAfter Transaction");
            Console.WriteLine("\n----------------------------------------");

            var transferManager1 = new TransferManager(wallet1, wallet2, 50);
            var transferManager2 = new TransferManager(wallet2, wallet1, 30);

            Thread t1 = new Thread(transferManager1.Transfer);
            t1.Name = "T1";

            Thread t2 = new Thread(transferManager2.Transfer);
            t2.Name = "T2";

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("Final Balances:");
            Console.WriteLine(wallet1);
            Console.WriteLine(wallet2);

            Console.ReadKey();
        }
    }
}