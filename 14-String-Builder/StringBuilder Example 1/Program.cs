using System;
using System.Text;

namespace  Builder_CoreOperations
{
    class Program
{
    static void Main(string[] args)
    {
        StringBuilder builder = new StringBuilder(128);

        builder.AppendLine("Developer Profile");
        builder.AppendFormat("Name: {0} | Age: {1}", "Coder", 20);
        builder.AppendLine();
        builder.Append("Stack: C#, SQL, .NET");

        builder.Replace("SQL", "T-SQL");
        builder.Insert(0, "[CORE SUMMARY]\n");

        string unwantedPart = " | Age: 20";
        int index = builder.ToString().IndexOf(unwantedPart);
        if (index >= 0)
        {
            builder.Remove(index, unwantedPart.Length);
        }

        Console.WriteLine(builder.ToString());
        Console.WriteLine($"Length: {builder.Length}, Capacity: {builder.Capacity}");
    }
}
}