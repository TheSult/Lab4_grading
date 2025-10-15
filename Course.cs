using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_grading
{
    public class Course
    {

        public int StudentId { get; set; }


        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public double Score { get; set; }
        public string GroupId { get; set; }
        public double IRG { get; set; }


        public Course(int studentId, string courseId, string courseName, double score, string groupId, double irg)
        {
            StudentId = studentId;
            CourseId = courseId;
            CourseName = courseName;
            Score = score;
            GroupId = groupId;
            IRG = irg;
        }
    }
}
