using System;

class StudentGradeReport
{
    static void Main()
    {
        string studentName, admissionNumber;
        int maths, english, biology, average;

        Console.Write("Enter Student Name: ");
        studentName = Console.ReadLine()!;

        Console.Write("Enter Admission Number: ");
        admissionNumber = Console.ReadLine()!;

        Console.WriteLine("\nEnter marks for Maths, English, and Biology:");

        Console.Write("Maths: ");
        maths = int.Parse(Console.ReadLine()!);

        Console.Write("English: ");
        english = int.Parse(Console.ReadLine()!);

        Console.Write("Biology: ");
        biology = int.Parse(Console.ReadLine()!);

        average = (maths + english + biology) / 3;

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