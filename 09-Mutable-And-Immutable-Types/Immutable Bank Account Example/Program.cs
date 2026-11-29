using System;

namespace Immutability_BankAccountComparison
{
    class BankAccount
    {
        public decimal Balance { get; private set; }

        public BankAccount(decimal balance)
        {
            Balance = balance;
        }

        public void Deposit(decimal value)
        {
            Balance += value;
        }
    }

    class ImmutableBankAccount
    {
        public decimal Balance { get; }

        public ImmutableBankAccount(decimal balance)
        {
            Balance = balance;
        }

        public ImmutableBankAccount Deposit(decimal value)
        {
            return new ImmutableBankAccount(Balance + value);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount mutableAccount = new BankAccount(400);
            mutableAccount.Deposit(200);
            mutableAccount.Deposit(500);
            Console.WriteLine($"Mutable Balance: {mutableAccount.Balance}");

            ImmutableBankAccount immutableAccount = new ImmutableBankAccount(400);
            immutableAccount = immutableAccount.Deposit(200);
            Console.WriteLine($"After adding (200): {immutableAccount.Balance}");

            immutableAccount = immutableAccount.Deposit(500);
            Console.WriteLine($"After adding (500): {immutableAccount.Balance}");
        }
    }
}