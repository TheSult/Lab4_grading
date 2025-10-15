using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab4_grading
{
    public partial class ChamplainStudent : Person, IGrading
    {
        public int StudentId { get; set; }
        public int YearOfRegister { get; set; }
        public double ZScore { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();

        public ChamplainStudent(int id, string name, int age, DateTime dob, string gender, int year, double z)
            : base(name, age, gender, dob)
        {
            StudentId = id;
            YearOfRegister = year;
            ZScore = z;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"\nID: {StudentId} | Name: {Name} | Age: {Age} | Gender: {Gender} | Registered: {YearOfRegister}");
        }

        public double CalculateAverage()
        {
            return Courses.Count > 0 ? Courses.Average(c => c.Score) : 0;
        }

        public double CalculateGPA()
        {
            double avg = CalculateAverage();
            if (avg >= 90) return 4.0;
            if (avg >= 80) return 3.5;
            if (avg >= 70) return 3.0;
            if (avg >= 60) return 2.5;
            if (avg >= 50) return 2.0;
            return 0;
        }
    }
}
