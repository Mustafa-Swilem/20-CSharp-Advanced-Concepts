using System;
using System.Collections.Generic;

namespace Delegates_StudentGradingSystem_FuncPredicateAction
{
    class Student
    {
        public string Name { get; set; }
        public double Score { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student { Name = "Ali", Score = 92 },
                new Student { Name = "Mona", Score = 76 },
                new Student { Name = "Omar", Score = 48 }
            };

            Predicate<Student> isPassed = s => s.Score >= 50;
            Func<double, string> getGrade = score =>
            {
                if (score >= 90) return "A";
                if (score >= 80) return "B";
                if (score >= 70) return "C";
                if (score >= 50) return "D";
                return "F";
            };
            Action<string> notifyResult = message => Console.WriteLine(message);

            foreach (var student in students)
            {
                string grade = getGrade(student.Score);
                string status = isPassed(student) ? "Passed" : "Failed";
                notifyResult($"Student: {student.Name} | Score: {student.Score} | Grade: {grade} | Status: {status}");
            }

            Console.ReadKey();
        }
    }
}