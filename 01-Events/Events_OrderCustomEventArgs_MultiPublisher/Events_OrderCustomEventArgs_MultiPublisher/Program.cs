using System;

namespace CustomDataExample2
{
    public class OrderEventArgs : EventArgs
    {
        public int OrderId { get; set; }
        public string OrderName { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class OrderManager
    {
        public event EventHandler<OrderEventArgs> OnOrderPlaced;

        public string BranchName { get; set; } // اسم الفرع (الناشر)

        public void CreateOrder(int orderid, string ordername, decimal totalprice)
        {
            OrderEventArgs orderEventArgs = new OrderEventArgs()
            {
                OrderId = orderid,
                OrderName = ordername,
                TotalPrice = totalprice
            };

            Console.WriteLine($"[{BranchName} Branch]: Order processing...");

            OnOrderPlaced?.Invoke(this, orderEventArgs);
        }
    }

    public class InventoryService
    {
        public void SendOrderConfirmation(object sender, OrderEventArgs e)
        {

            OrderManager publisher = sender as OrderManager;

            if (publisher != null)
            {
                Console.WriteLine($"[Inventory Log]: Received an order from branch -> {publisher.BranchName}");
            }

            Console.WriteLine($"-> Order ID: {e.OrderId}");
            Console.WriteLine($"-> Order Name: {e.OrderName}");
            Console.WriteLine($"-> Total Price: {e.TotalPrice} EGP\n");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            OrderManager cairoBranch = new OrderManager() { BranchName = "Cairo" };
            OrderManager alexBranch = new OrderManager() { BranchName = "Alexandria" };

            InventoryService inventoryService = new InventoryService();

            cairoBranch.OnOrderPlaced += inventoryService.SendOrderConfirmation;
            alexBranch.OnOrderPlaced += inventoryService.SendOrderConfirmation;

            cairoBranch.CreateOrder(1, "Laptop", 35000);
            alexBranch.CreateOrder(2, "Smartphone", 20000);
        }
    }
}