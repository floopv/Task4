using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
     class StudentManager
    {
        List<Student> Students = new List<Student>();
        List<Courses> Courses = new List<Courses>();
        List<Instructor> Instructors = new List<Instructor>();

        public bool addStudent(Student student)
        {
            if (student.Age <= 0)
            {
                return false;
            }
            else
            {
                Students.Add(student);
                return true;
            }
        }
        public bool addCourse(Courses course)
        {
            Courses.Add(course);
            return true;
        }
        public bool addInstructor(Instructor instructor)
        {
            Instructors.Add(instructor);
            return true;
        }
        public Student findStudent(int studentId)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].getId() == studentId)
                    return Students[i];
            }
            return null;
        }
        public Courses findCourse(int courseId)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].getId() == courseId)
                    return Courses[i];
            }
            return null;
        }
        public Instructor findInstructor(int instructorId)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].getId() == instructorId)
                    return Instructors[i];
            }
            return null;
        }
        public bool enrollStudentInCourse(int studentId, int courseId)
        {
            if (findStudent(studentId) != null)
            {
                if (findCourse(courseId) != null)
                {
                    Student student = findStudent(studentId);
                    if (student.enroll(findCourse(courseId)))
                        //findStudent(studentId).Courses.Add(findCourse(courseId));
                        return true;
                }
            }
            return false;
        }

        public void printStudents(List<Student> students)
        {
            if (students.Count == 0)
                Console.WriteLine("No Data to show");
            else
                for (int i = 0; i < students.Count; i++)
                {
                    Console.WriteLine(students[i].printDetails());
                }
        }

        public void printCourses(List<Courses> courses)
        {
            if (courses.Count == 0)
                Console.WriteLine("No Data to show");
            else
                for (int i = 0; i < courses.Count; i++)
                {
                    Console.WriteLine(courses[i].printDetails());
                }
        }

        public void printInstructors(List<Instructor> instructors)
        {
            if (instructors.Count == 0)
                Console.WriteLine("No Data to show");
            else
                for (int i = 0; i < instructors.Count; i++)
                {
                    Console.WriteLine(instructors[i].printDetails());
                }
        }

        public Student findStudentByName(string name)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].Name == name)
                    return Students[i];
            }
            return null;
        }

        public Courses findCourseByName(string name)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].getTitle() == name)
                    return Courses[i];
            }
            return null;
        }

        public void findStudentByNameOrId(int wayToFind)
        {
            switch (wayToFind)
            {
                case 1:
                    Console.Write("Enter Student ID : ");
                    int studentId = Convert.ToInt32(Console.ReadLine());
                    if (findStudent(studentId) != null)
                        Console.WriteLine(findStudent(studentId).printDetails());
                    else
                        Console.WriteLine("Student Not Found");
                    break;
                case 2:
                    Console.Write("Enter Student Name : ");
                    string name = Console.ReadLine().ToLower();
                    if (findStudentByName(name) != null)
                        Console.WriteLine(findStudentByName(name).printDetails());
                    else Console.WriteLine("Student Not Found");
                    break;
                default:
                    Console.WriteLine("Wrong Choice");
                    break;
            }
        }

        public void findCoursebyNameOrId(int wayToFind)
        {
            switch (wayToFind)
            {
                case 1:
                    Console.Write("Enter Course ID : ");
                    int courseId = Convert.ToInt32(Console.ReadLine());
                    if (findCourse(courseId) != null)
                        Console.WriteLine(findCourse(courseId).printDetails());
                    else
                        Console.WriteLine("Course Not Found");
                    break;
                case 2:
                    Console.Write("Enter Course Name : ");
                    string name = Console.ReadLine().ToLower();
                    if (findCourseByName(name) != null)
                        Console.WriteLine(findCourseByName(name).printDetails());
                    else Console.WriteLine("Course Not Found");
                    break;
                default:
                    Console.WriteLine("Wrong Choice");
                    break;
            }
        }

        public void updateOrDeleteStudent(int whatToDo, int studentId)
        {
            switch (whatToDo)
            {
                case 1:
                    if (findStudent(studentId) != null)
                    {
                        Console.WriteLine("Enter Updated Name : ");
                        findStudent(studentId).Name = Console.ReadLine();
                        Console.WriteLine("Enter Updated Age : ");
                        findStudent(studentId).Age = Convert.ToInt32(Console.ReadLine());
                    }
                    else
                        Console.WriteLine("Student Not Found");
                    break;
                case 2:
                    bool removed = false;
                    for (int i = 0; i < Students.Count; i++)
                    {
                        if (Students[i].getId() == studentId)
                        {
                            Students.Remove(Students[i]);
                            removed = true;
                        }
                    }
                    if (removed) Console.WriteLine("Student Removed");
                    else Console.WriteLine("Student not found");
                    break;
                default:
                    Console.WriteLine("Wrong Choice");
                    break;
            }
        }

        public void menu()
        {
            int choice = 0;
            while (choice != 10)
            {
                Console.WriteLine("0. Add Student :");
                Console.WriteLine("1. Add Instructor :");
                Console.WriteLine("2. Add Course :");
                Console.WriteLine("3. Enroll Student in Course :");
                Console.WriteLine("4. Show All Students :");
                Console.WriteLine("5. Show All Courses :");
                Console.WriteLine("6. Show All Instructors :");
                Console.WriteLine("7. Update Or Delete Student :");
                Console.WriteLine("8. Find the student by id or name :");
                Console.WriteLine("9. Find the course by id or name :");
                Console.WriteLine("10.Exit");
                Console.Write("Enter Your Choice : ");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 0:
                        Student std = new Student();
                        Console.WriteLine("Enter Student Name :");
                        std.Name = Console.ReadLine();
                        Console.WriteLine("Enter Student Age :");
                        std.Age = Convert.ToInt32(Console.ReadLine());
                        if (this.addStudent(std))
                            Console.WriteLine("Student Added Successfully");
                        else
                            Console.WriteLine("Error Adding Student");
                        break;
                    case 1:
                        Instructor inst = new Instructor();
                        Console.WriteLine("Enter Instructor Name :");
                        inst.Name = Console.ReadLine();
                        Console.WriteLine("Enter Instructor's Specialization :");
                        inst.Specialization = Console.ReadLine();
                        if (this.addInstructor(inst))
                            Console.WriteLine("Instructor Added Successfully");
                        else
                            Console.WriteLine("Error Adding Instructor");
                        break;
                    case 2:
                        Console.WriteLine("Enter Course Title :");
                        string courseTitle = Console.ReadLine();
                        Console.WriteLine("Enter Instructor's ID Assigned to this course :");
                        int instId = Convert.ToInt32(Console.ReadLine());
                        if (findInstructor(instId) != null)
                        {
                            Courses course = new Courses(courseTitle, findInstructor(instId));
                            if (this.addCourse(course))
                                Console.WriteLine("Course Added Successfully");
                            else
                                Console.WriteLine("Error Adding Course");
                        }
                        else
                            Console.WriteLine("Instructor's id not found");
                        break;
                    case 3:
                        Console.WriteLine("Enter Course Id :");
                        int courseId = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter Student Id :");
                        int studentId = Convert.ToInt32(Console.ReadLine());
                        if (enrollStudentInCourse(studentId, courseId))
                            Console.WriteLine("Student Enrolled into course");
                        else
                            Console.WriteLine("error enrolling student");
                        break;
                    case 4:
                        printStudents(Students);
                        break;
                    case 5:
                        printCourses(Courses);
                        break;
                    case 6:
                        printInstructors(Instructors);
                        break;
                    case 7:
                        Console.WriteLine("1. Update Student Information.");
                        Console.WriteLine("2. Delete Student.");
                        Console.Write("Enter Your Choice : ");
                        int whatToDo = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter Student ID : ");
                        int stdId = Convert.ToInt32(Console.ReadLine());
                        updateOrDeleteStudent(whatToDo, stdId);
                        break;
                    case 8:
                        Console.WriteLine("1. Find Student by ID.");
                        Console.WriteLine("2. Find Student by Name.");
                        Console.Write("Enter Your Choice : ");
                        int wayToFindStudent = Convert.ToInt32(Console.ReadLine());
                        findStudentByNameOrId(wayToFindStudent);
                        break;
                    case 9:
                        Console.WriteLine("1. Find Course by ID.");
                        Console.WriteLine("2. Find Course by Name.");
                        Console.Write("Enter Your Choice : ");
                        int wayToFindCourse = Convert.ToInt32(Console.ReadLine());
                        findCoursebyNameOrId(wayToFindCourse);
                        break;
                    case 10:
                        Console.WriteLine("Bye");
                        break;
                    default:
                        Console.WriteLine("Wrong Choice");
                        break;
                }
            }

        }
    }
}
