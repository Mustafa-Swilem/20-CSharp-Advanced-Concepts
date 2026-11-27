using System;

namespace Delegates_FuncAndAction_Operations
{
    public class clsOperation
    {
        public void PerformCalculation(int x, int y, Func<int, int, int> operation, Action<int> action)
        {
            action(operation(x, y));
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            clsOperation operation = new clsOperation();

            operation.PerformCalculation(5, 7, (x, y) => x + y, x => Console.WriteLine($"Result Of Adding is: {x}"));
            operation.PerformCalculation(5, 7, (x, y) => x - y, x => Console.WriteLine($"Result Os Subtracting is: {x}"));
        }
    }
}