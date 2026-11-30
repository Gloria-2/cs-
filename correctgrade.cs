using System;
using System.Collections.Generic;

class StudentGradeReport
{
    static void Main()
    {
        Console.Write("How many students are you entering? ");
        int studentCount = int.Parse(Console.ReadLine()!);

        // Tracks admission numbers already used so no two students share one
        HashSet<string> usedAdmissionNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i <= studentCount; i++)
        {
            Console.WriteLine($"\n=== Student {i} ===");

            Console.Write("Enter Student Name: ");
            string studentName = Console.ReadLine()!.Trim();

            string admissionNumber;
            while (true)
            {
                Console.Write("Enter Admission Number: ");
                admissionNumber = Console.ReadLine()!.Trim();

                if (string.IsNullOrWhiteSpace(admissionNumber))
                {
                    Console.WriteLine("Admission number cannot be empty. Please try again.");
                }
                else if (usedAdmissionNumbers.Contains(admissionNumber))
                {
                    Console.WriteLine($"Admission number '{admissionNumber}' is already in use. Please enter a unique admission number.");
                }
                else
                {
                    usedAdmissionNumbers.Add(admissionNumber);
                    break;
                }
            }

            Console.WriteLine("\nEnter marks for Maths, English, and Biology:");

            Console.Write("Maths: ");
            int maths = int.Parse(Console.ReadLine()!);

            Console.Write("English: ");
            int english = int.Parse(Console.ReadLine()!);

            Console.Write("Biology: ");
            int biology = int.Parse(Console.ReadLine()!);

            int average = (maths + english + biology) / 3;

            Console.WriteLine("\n--- Student Grade Report ---");
            Console.WriteLine($"Student Name: {studentName}");
            Console.WriteLine($"Admission Number: {admissionNumber}");
            Console.WriteLine($"Average Score: {average}");

            if (average >= 70 && average <= 100)
            {
                Console.WriteLine("Grade is A");
            }
            else if (average >= 60 && average <= 69)
            {
                Console.WriteLine("Grade is B");
            }
            else if (average >= 50 && average <= 59)
            {
                Console.WriteLine("Grade is C");
            }
            else if (average >= 40 && average <= 49)
            {
                Console.WriteLine("Grade is D");
            }
            else if (average >= 30 && average <= 39)
            {
                Console.WriteLine("Grade is E");
            }
            else if (average >= 0 && average < 30)
            {
                Console.WriteLine("Fail");
            }
            else
            {
                Console.WriteLine("Invalid marks entered.");
            }
        }
    }
}