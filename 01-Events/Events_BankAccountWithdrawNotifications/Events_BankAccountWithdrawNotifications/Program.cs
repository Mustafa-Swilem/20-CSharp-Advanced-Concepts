using System;

namespace Events_BankAccountWithdrawNotifications
{
    public class TransactionEventArgs : EventArgs
    {
        public decimal Amount { get; }
        public decimal RemainingBalance { get; }
        public string Message { get; }

        public TransactionEventArgs(decimal amount, decimal remainingBalance, string message)
        {
            Amount = amount;
            RemainingBalance = remainingBalance;
            Message = message;
        }
    }

    public class Customer
    {
        public string AccountName { get; }
        public decimal Balance { get; }

        public Customer(string accountName, decimal balance)
        {
            AccountName = accountName;
            Balance = balance;
        }
    }

    public class BankAccountManager
    {
        public event EventHandler<TransactionEventArgs> OnTransactionCompleted;

        private Customer _customer;

        public BankAccountManager(Customer customer)
        {
            _customer = customer;
        }

        private void OnWithdrawCompleted(TransactionEventArgs e)
        {
            OnTransactionCompleted?.Invoke(this, e);
        }

        public void Withdraw(decimal amount)
        {
            if (amount > _customer.Balance)
            {
                Console.WriteLine($"{_customer.AccountName}: Amount is larger than Account Balance!");
                return;
            }

            decimal remainingBalance = _customer.Balance - amount;

            Console.WriteLine($"{_customer.AccountName} withdrew successfully!");

            OnWithdrawCompleted(new TransactionEventArgs(amount, remainingBalance, "Withdrawal successful."));
        }
    }

    class Display
    {
        public void Subscribe(BankAccountManager bankAccount)
        {
            bankAccount.OnTransactionCompleted += displayInfo;
        }

        public void displayInfo(object sender, TransactionEventArgs transactionEventArgs)
        {
            Console.WriteLine($"Amount: {transactionEventArgs.Amount}");
            Console.WriteLine($"RemainingBalance: {transactionEventArgs.RemainingBalance}");
            Console.WriteLine($"Messaage: {transactionEventArgs.Message}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccountManager bankAccountManager = new BankAccountManager(new Customer("Mustafa Elsayed", 5000m));
            Display display = new Display();
            display.Subscribe(bankAccountManager);

            Console.WriteLine("First Operation");
            bankAccountManager.Withdraw(6000);

            Console.WriteLine("\n\nSecond Operation");
            bankAccountManager.Withdraw(2000);
        }
    }
}