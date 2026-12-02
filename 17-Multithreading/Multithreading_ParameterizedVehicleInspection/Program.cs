using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("Workshop Management System");

        Thread t1 = new Thread(InspectVehicle);

        t1.Start(105);

        Console.WriteLine("Main Thread: Waiting for other operations...");

        Console.ReadKey();
    }

    static void InspectVehicle(object VehicleID)
    {
        int ID = (int)VehicleID;

        Console.WriteLine($"Starting Inspection for Vehicle #{ID}");

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Vehicle #{ID}: Inspection Step {i}/5");

            Thread.Sleep(1000);
        }

        Console.WriteLine($"Vehicle #{ID}: Inspection Completed Successfully.");
    }
}