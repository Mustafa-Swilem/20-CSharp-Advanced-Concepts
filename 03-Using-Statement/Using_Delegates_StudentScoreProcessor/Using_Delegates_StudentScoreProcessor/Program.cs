using System;
using Screen = System.Console;
using static StudentGradingSystem.clsMathUtils;

namespace StudentGradingSystem
{
    public static class clsMathUtils
    {
        public static double CalculatePercentage(double totalMarks, double maxMarks)
        {
            return (totalMarks / maxMarks) * 100;
        }
    }

    class Program
    {
        static void ProcessStudentScore(double marks, double maxMarks, Func<double, double, double> calculationLogic, Action<double> outputAction)
        {
            outputAction(calculationLogic(marks, maxMarks));

        }

        static void Main(string[] args)
        {
            Screen.Clear();
            Screen.WriteLine("=== Student Grading System ===");



            ProcessStudentScore(85, 100, (x, y) => CalculatePercentage(x, y), x => Screen.WriteLine($"Result: {x:F2}% - Excellent! 🚀"));

            Screen.WriteLine("\nPress any key to exit...");
            Screen.ReadKey();
        }
    }
}