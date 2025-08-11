using System;
using System.Collections.Generic;
using System.IO;
using SchoolGradingSystem;

namespace SchoolGradingSystem
{
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string? inputFilePath)
        {
            if (inputFilePath == null)
                throw new ArgumentNullException(nameof(inputFilePath));

            List<Student> students = new List<Student>();

            using (StreamReader reader = new StreamReader(inputFilePath!))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length != 3)
                        throw new SchoolGradingSystem.MissingFieldException($"Line format incorrect: {line}");

                    try
                    {
                        int id = int.Parse(parts[0].Trim());
                        string name = parts[1].Trim();
                        int score;
                        if (!int.TryParse(parts[2].Trim(), out score))
                        {
                            Console.WriteLine($"Warning: Invalid score format in line: {line}. Skipping this line.");
                            continue;
                        }

                        students.Add(new Student
                        {
                            Id = id,
                            FullName = name,
                            Score = score
                        });
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine($"Warning: Invalid data format in line: {line}. Skipping this line.");
                        continue;
                    }
                }
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (StreamWriter writer = new StreamWriter(outputFilePath))
            {
                foreach (var student in students)
                {
                    writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
                }
            }
        }
    }
}
