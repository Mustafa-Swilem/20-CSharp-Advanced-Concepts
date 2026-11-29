using System;
using System.Text;

namespace StringBuilder_ReportGeneratorPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            StringBuilder report = new StringBuilder();
            report.EnsureCapacity(256);

            report.AppendLine("=== SYSTEM SUMMARY REPORT ===");
            report.AppendFormat("Generated At: {0:yyyy-MM-dd HH:mm}", DateTime.Now);
            report.AppendLine();
            report.Append("Operator: ");
            report.AppendLine("Coder");

            report.AppendLine("\nModules Status:");
            report.AppendLine("- String Builder: Pending");
            report.AppendLine("- Registry: Completed");
            report.AppendLine("- EventLog: Completed");

            report.Replace("Pending", "Completed");

            int insertIndex = report.ToString().IndexOf("Modules Status:");
            if (insertIndex >= 0)
            {
                report.Insert(insertIndex, "Environment: .NET\n");
            }

            string marker = "- Registry: Completed\n";
            int removeIndex = report.ToString().IndexOf(marker);
            if (removeIndex >= 0)
            {
                report.Remove(removeIndex, marker.Length);
            }

            Console.WriteLine(report.ToString());
            Console.WriteLine($"Length: {report.Length} | Capacity: {report.Capacity}");

            report.Clear();
            Console.WriteLine($"After Clear -> Length: {report.Length}");
        }
    }
}