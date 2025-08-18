using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
     class Student
    {
        private static int counter = 0;
        int studentId { get; set; }
        public string Name { get; set; }

        int age;

        public int getId()
        {
            return this.studentId;
        }

        public int Age
        {
            get
            { return age; }
            set
            {
                if (value <= 0)
                {
                    return;
                }
                else
                {
                    age = value;
                    counter++;
                    this.studentId = counter;
                }
                }
        }

        public List<Courses> Courses { get; set; }

        public Student()
        {
            
            this.Courses = new List<Courses>();
        }

        public bool enroll(Courses course)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].getId() == course.getId())
                    Console.WriteLine("already enrolled");
                //return false;
            }
            this.Courses.Add(course);
            return true;
        }
        public string printDetails()
        {
            string courses = "";
            if (Courses.Count != 0)
            {
                for (int i = 0; i < Courses.Count; i++)
                {
                    courses += Courses[i].getTitle() + ",";
                }
            }
            string info = $"The Student ID is :{getId()} \n Name : {Name} \n Age : {Age} \n Courses : {courses} ";
            return info;
        }
    }
}
