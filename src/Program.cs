using System;
using System.Globalization;

namespace StudentQualification
{
    internal static class Program
    {
        private static void Main()
        {
            Console.WriteLine("--- Student Exam Qualification Calculator ---");
            Console.WriteLine();
            decimal test1 = ReadMark("Enter Test 1 mark (30%): ");
            decimal test2 = ReadMark("Enter Test 2 mark (50%): ");
            decimal assignment1 = ReadMark("Enter Assignment 1 mark (10%): ");
            decimal project = ReadMark("Enter Project mark (10%): ");
            decimal finalMark = CalculateFinalMark(test1, test2, assignment1, project);
            Console.WriteLine();
            Console.WriteLine($"Final Mark: {finalMark:F2}%");
            Console.WriteLine(finalMark >= 50
                ? "Result: Student QUALIFIES to write the exam."
                : "Result: Student DOES NOT QUALIFY to write the exam.");
        }

        private static decimal CalculateFinalMark(decimal test1, decimal test2, decimal assignment1, decimal project)
        {
            ValidateMark(test1, nameof(test1));
            ValidateMark(test2, nameof(test2));
            ValidateMark(assignment1, nameof(assignment1));
            ValidateMark(project, nameof(project));
            return (test1 * 0.30m) + (test2 * 0.50m) + (assignment1 * 0.10m) + (project * 0.10m);
        }

        private static decimal ReadMark(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                    throw new EndOfStreamException("Input ended before all four marks were supplied.");
                if (TryParseMark(input, out decimal mark)) return mark;
                Console.WriteLine("Invalid mark. Enter a number from 0 to 100.");
            }
        }

        private static bool TryParseMark(string? input, out decimal mark)
        {
            bool parsed = decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out mark)
                || decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out mark);
            return parsed && mark >= 0 && mark <= 100;
        }

        private static void ValidateMark(decimal mark, string parameterName)
        {
            if (mark < 0 || mark > 100)
                throw new ArgumentOutOfRangeException(parameterName, "Marks must be between 0 and 100.");
        }
    }
}