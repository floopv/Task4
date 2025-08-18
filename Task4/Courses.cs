using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    class Courses
    {
        private static int counter = 0;

        int courseId;

        string title;

        Instructor instructor;

        public Courses(string title, Instructor instructor)
        {
            counter++;
            this.courseId = counter;
            this.title = title;
            this.instructor = instructor;
            instructor.assignCourse(this);
        }

        public int getId()
        {
            return this.courseId;
        }

        public string getTitle()
        {
            return this.title;
        }

        public int getInstructorId()
        {
            return this.instructor.getId();
        }


        public string printDetails()
        {
            string info = "";
            info += $"Course ID : {getId()} , Course Title : {getTitle()} , Course Instructor : {instructor.Name}";
            return info;
        }
    }
}
