using System;
using System.Threading.Tasks;

namespace AsynchronousProgramming_AsyncEventCallback
{
    public class CustomEventArgs : EventArgs
    {
        public int Parameter1 { get; }
        public string Parameter2 { get; }

        public CustomEventArgs(int param1, string param2)
        {
            Parameter1 = param1;
            Parameter2 = param2;
        }
    }

    class Program
    {
        public static event EventHandler<CustomEventArgs> CallbackEvent;

        static async Task Main()
        {
            CallbackEvent += OnCallbackReceived;

            Task performTask = PerformAsyncOperation();

            Console.WriteLine("Doing some other work...");

            await performTask;

            Console.WriteLine("Done!");
            Console.ReadKey();
        }

        static async Task PerformAsyncOperation()
        {
            await Task.Delay(2000);

            CustomEventArgs eventArgs = new CustomEventArgs(42, "Hello from event");

            CallbackEvent?.Invoke(null, eventArgs);
        }

        static void OnCallbackReceived(object sender, CustomEventArgs e)
        {
            Console.WriteLine($"Event received: Parameter 1 - {e.Parameter1}, Parameter 2 - {e.Parameter2}");
        }
    }
}