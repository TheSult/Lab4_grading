using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;


namespace Lab4_grading
{
    class Program
    {
        static void Main()
        {
            string studentsPath = "students.txt";
            string coursesPath = "courses.txt";

            var students = LoadStudents(studentsPath);
            var courses = LoadCourses(coursesPath);

            foreach (var course in courses)
            {
                var student = students.FirstOrDefault(s => s.StudentId == course.StudentId);
                if (student != null)
                {
                    student.Courses.Add(course);
                }
            }

            Console.WriteLine("Champlain College Advanced Grading Report");
            Console.WriteLine("=========================================\n");

            foreach (var s in students)
            {
                s.DisplayInfo();

                double average = s.CalculateAverage();
                double gpa = s.CalculateGPA();
                double avgIrg = s.Courses.Count > 0 ? s.Courses.Average(c => c.IRG) : 0;
                double rScore = s.CalculateRScore(s.ZScore, avgIrg);

                Console.WriteLine($"Average: {average:F2} | GPA: {gpa:F1} | R-Score: {rScore:F2}");
                Console.WriteLine("-----------------------------------------");
            }

            Console.WriteLine("\nProcessing complete. Press any key to exit.");
            Console.ReadKey();
        }

        static List<ChamplainStudent> LoadStudents(string path)
        {
            var list = new List<ChamplainStudent>();

            foreach (var line in File.ReadAllLines(path).Skip(1))
            {
                var parts = line.Split(',');
                int id = int.Parse(parts[0]);
                string name = parts[1].Trim();
                int age = int.Parse(parts[2]);
                DateTime dob = DateTime.Parse(parts[3]);
                string gender = parts[4].Trim();
                int year = int.Parse(parts[5]);
                double z = double.Parse(parts[6]);

                list.Add(new ChamplainStudent(id, name, age, dob, gender, year, z));
            }

            return list;
        }

        static List<Course> LoadCourses(string path)
        {
            var list = new List<Course>();

            foreach (var line in File.ReadAllLines(path).Skip(1))
            {
                var parts = line.Split(',');

                int studentId = int.Parse(parts[0]);
                string courseId = parts[1].Trim();
                string courseName = parts[2].Trim();
                double score = double.Parse(parts[3]);
                string groupId = parts[4].Trim();
                double irg = double.Parse(parts[5]);

                list.Add(new Course(studentId, courseId, courseName, score, groupId, irg));
            }

            return list;
        }
    }
}
