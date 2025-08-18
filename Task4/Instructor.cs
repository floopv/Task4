using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
     class Instructor
    {
            private static int counter = 0;
            int instructorId { get; set; }
            public string Name { get; set; }
            public string Specialization { get; set; }

            List<Courses> assignedCourses = new List<Courses>();

            public void assignCourse(Courses course)
            {
                this.assignedCourses.Add(course);
            }

            public int getId()
            {
                return this.instructorId;
            }



            public Instructor()
            {
                counter++;
                this.instructorId = counter;
            }


            public string printDetails()
            {
                string courses = "";
                if (assignedCourses.Count != 0)
                {
                    for (int i = 0; i < assignedCourses.Count; i++)
                    {
                        courses += assignedCourses[i].getTitle() + ",";
                    }
                }
                string info = "";
                info += $"Instructor ID : {getId()} , Instructor Name : {Name} , Instructor Specialization : {Specialization} , " +
                    $"Assigned Courses : {courses} ";
                return info;
            }
        }
    }

