using System;
using System.Collections.Generic;
using System.IO;

namespace SchoolGradingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            string baseDir = AppContext.BaseDirectory;
            string inputFile = Path.Combine(baseDir, "../../input/Student.txt");
            string outputFile = Path.Combine(baseDir, "../../output/report.txt");

            StudentResultProcessor processor = new StudentResultProcessor();

            try
            {
                List<Student> students = processor.ReadStudentsFromFile(inputFile);
                processor.WriteReportToFile(students, outputFile);
                Console.WriteLine("Report generated successfully.");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Error: The input file was not found.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (SchoolGradingSystem.MissingFieldException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
