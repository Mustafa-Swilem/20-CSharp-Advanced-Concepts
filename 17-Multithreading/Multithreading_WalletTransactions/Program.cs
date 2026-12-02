using System;
using System.Threading;

namespace Multithreading_WalletTransactions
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

        public void RunRandomTransactions()
        {
            int[] amounts = { 10, 20, 30, -20, 10, -10, 30, -10, 40, -20 };

            foreach (var amount in amounts)
            {
                var absValue = Math.Abs(amount);

                if (amount < 0)
                    Debit(absValue);
                else
                    Credit(absValue);

                Console.WriteLine($"[Thread: {Thread.CurrentThread.ManagedThreadId}] {amount}");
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
            Wallet myWallet = new Wallet("Coder Wallet", 100);

            Console.WriteLine($"Initial State: {myWallet}\n");

            myWallet.RunRandomTransactions();

            Console.WriteLine($"\nFinal State: {myWallet}");
        }
    }
}