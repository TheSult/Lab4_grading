using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_grading
{
    public abstract class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }

        protected Person(string name, int age, string gender, DateTime dob)
        {
            Name = name;
            Age = age;
            Gender = gender;
            DateOfBirth = dob;
        }

        public abstract void DisplayInfo();
    }
}
