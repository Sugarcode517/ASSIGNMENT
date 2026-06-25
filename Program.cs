using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentResultsProcessingSystem;

internal class Student
{
    public string FullName { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string Programme { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public int[] Scores { get; set; } = new int[5];

    public int TotalScore => Scores.Sum();

    public double AverageScore => TotalScore / 5.0;

    public string Grade
    {
        get
        {
            if (AverageScore >= 80) return "A";
            if (AverageScore >= 70) return "B";
            if (AverageScore >= 60) return "C";
            if (AverageScore >= 50) return "D";
            return "F";
        }
    }

    public string Status => AverageScore >= 50 ? "Passed" : "Failed";
}

internal class Program
{
    private static readonly List<Student> Students = new();

    private static readonly string[] Courses =
    {
        "Programming with C#",
        "Database Systems",
        "Computer Networks",
        "Web Development",
        "Mathematics for Computing"
    };

    static void Main()
    {
        int choice;

        do
        {
            Console.Clear();

            Console.WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
            Console.WriteLine();
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.WriteLine();

            Console.Write("Choose an option: ");

            while (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.Write("Invalid input. Enter a number: ");
            }

            switch (choice)
            {
                case 1:
                    EnterStudentResults();
                    break;

                case 2:
                    ViewStudentReport();
                    break;

                case 3:
                    Console.WriteLine("\nThank you for using the Student Results Processing System.");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }

        } while (choice != 3);
    }

    private static void EnterStudentResults()
    {
        Students.Clear();

        Console.Clear();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Enter details for Student {i + 1}");
            Console.WriteLine();

            Student student = new Student();

            Console.Write("Enter Full Name: ");
            student.FullName = Console.ReadLine() ?? "";

            Console.Write("Enter Student ID: ");
            student.StudentId = Console.ReadLine() ?? "";

            Console.Write("Enter Programme: ");
            student.Programme = Console.ReadLine() ?? "";

            Console.Write("Enter Level: ");
            student.Level = Console.ReadLine() ?? "";

            Console.WriteLine();

            for (int j = 0; j < Courses.Length; j++)
            {
                int score;

                do
                {
                    Console.Write($"Enter score for {Courses[j]}: ");

                    while (!int.TryParse(Console.ReadLine(), out score))
                    {
                        Console.Write("Invalid input. Enter a number: ");
                    }

                    if (score < 0 || score > 100)
                    {
                        Console.WriteLine("Invalid score. Score must be between 0 and 100.");
                    }

                } while (score < 0 || score > 100);

                student.Scores[j] = score;
            }

            Students.Add(student);

            Console.WriteLine("\nStudent record saved successfully.\n");
        }

        Console.WriteLine("All student records have been entered successfully.");
        Pause();
    }

    private static void ViewStudentReport()
    {
        Console.Clear();

        if (Students.Count == 0)
        {
            Console.WriteLine("No student records available.");
            Pause();
            return;
        }

        Console.WriteLine("===== STUDENT RESULTS REPORT =====\n");

        foreach (Student student in Students)
        {
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine($"Student Name: {student.FullName}");
            Console.WriteLine($"Student ID: {student.StudentId}");
            Console.WriteLine($"Programme: {student.Programme}");
            Console.WriteLine($"Level: {student.Level}");
            Console.WriteLine();

            for (int i = 0; i < Courses.Length; i++)
            {
                Console.WriteLine($"{Courses[i]}: {student.Scores[i]}");
            }

            Console.WriteLine();
            Console.WriteLine($"Total Score: {student.TotalScore}");
            Console.WriteLine($"Average Score: {student.AverageScore:F1}");
            Console.WriteLine($"Grade: {student.Grade}");
            Console.WriteLine($"Status: {student.Status}");
            Console.WriteLine();
        }

        double classAverage = Students.Average(s => s.AverageScore);

        Student bestStudent = Students
            .OrderByDescending(s => s.AverageScore)
            .First();

        Console.WriteLine("===== CLASS SUMMARY =====");
        Console.WriteLine($"Class Average: {classAverage:F1}");
        Console.WriteLine($"Best Student: {bestStudent.FullName} ({bestStudent.AverageScore:F1})");

        Pause();
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}