using System.Xml.Linq;
using task3;

namespace task3
{

    class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; }

        public Student()
        {
            Courses = new List<Course>();
        }
        public bool Enroll(Course course)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == course.CourseId)
                {
                    return false;
                }
            }
            return true;
        }

        public string PrintDetails()
        {
            return $"ID: {StudentId}, Name: {Name}, Age: {Age}";
        }
    }

    // Instructor Class
    class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public string PrintDetails()
        {
            return $"ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
        }
        class Course
        {
            public int CourseId { get; set; }
            public string Title { get; set; }
            public Instructor Instructor { get; set; }

            public string PrintDetails()
            {
                return $"ID: {CourseId}, Title: {Title}, Instructor: {Instructor.Name}";
            }
            class StudentManager
            {
                public List<Student> Students { get; set; }
                public List<Course> Courses { get; set; }
                public List<Instructor> 
                    Instructors { get; set; }
                public StudentManager()
                {
                    Students = new List<Student>();
                    Courses = new List<Course>();
                    Instructors = new List<Instructor>();
                }

                public bool AddStudent(Student student)
                {
                    if (FindStudent(student.StudentId) != null)
                        return false;

                    Students.Add(student);
                    return true;
                    public bool AddCourse(Course course)
                {
                    if (FindCourse(course.CourseId) != null)
                        return false;

                    Courses.Add(course);
                    return true;
                }

                public bool AddInstructor(Instructor instructor)
                {
                    if (FindInstructor(instructor.InstructorId) != null)
                        return false;

                    Instructors.Add(instructor);
                    return true;
                }

                public bool AddInstructor(Instructor instructor)
                {
                    if (FindInstructor(instructor.InstructorId) != null)
                        return false;

                    Instructors.Add(instructor);
                    return true;
                }

                public Student FindStudent(int studentId)
                {
                    for (int i = 0; i < Students.Count; i++)
                    {
                        if (Students[i].StudentId == studentId)
                            return Students[i];
                    }

                    return null;
                }

                public Course FindCourse(int courseId)
                {
                    for (int i = 0; i < Courses.Count; i++)
                    {
                        if (Courses[i].CourseId == courseId)
                            return Courses[i];
                    }

                    return null;
                }

                public Instructor FindInstructor(int instructorId)
                {
                    for (int i = 0; i < Instructors.Count; i++)
                    {
                        if (Instructors[i].InstructorId == instructorId)
                            return Instructors[i];
                    }

                    return null;
                }

                public bool EnrollStudentInCourse(int studentId, int courseId)
                {
                    Student student = FindStudent(studentId);
                    Course course = FindCourse(courseId);

                    if (student == null || course == null)
                        return false;

                    return student.Enroll(course);
                    internal class Program
                {
                    static void Main(string[] args)
                    {
                        StudentManager manager = new StudentManager();

                        string choice = "";

                        do
                            Console.WriteLine("\n===== STUDENT MANAGEMENT SYSTEM =====");
                      Console.WriteLine("1. Add New Student");
                        Console.WriteLine("2. View All Students");
                        Console.WriteLine("3. Search Student By ID");
                        Console.WriteLine("4. Update Student Information");
                        Console.WriteLine("5. Delete Student");
                        Console.WriteLine("6. Add New Course");
                        Console.WriteLine("7. Add New Instructor");
                        Console.WriteLine("8. Enroll Student In A Course");
                        Console.WriteLine("9. View All Courses");
                        Console.WriteLine("10. View All Instructors");
                        Console.WriteLine("0. Exit");

                        Console.Write("\nEnter Your Choice: ");
                        choice = Console.ReadLine();
                        switch (choice)
                        {
                            // Add Student
                            case "1":
                                Console.Write("Enter Student ID: ");
                                int id = int.Parse(Console.ReadLine());

                                Console.Write("Enter Student Name: ");
                                string name = Console.ReadLine();

                                Console.Write("Enter Student Age: ");
                                int age = int.Parse(Console.ReadLine());

                                Student student = new Student
                                {
                                    StudentId = id,
                                    Name = name,
                                    Age = age
                                };
                                if (manager.AddStudent(student))
                                    Console.WriteLine("Student Added Successfully!");
                                else
                                    Console.WriteLine("Student ID Already Exists!");
                                break;

                            case "2":
                                for (int i = 0; i < manager.Students.Count; i++)
                                {
                                    Console.WriteLine(manager.Students[i].PrintDetails());
                                    Console.WriteLine("----------------------");
                                }
                                break;
                            case "3":
                                Console.Write("Enter Student ID: ");
                                int searchId = Convert.ToInt32(Console.ReadLine());

                                Student foundStudent = manager.FindStudent(searchId);

                                if (foundStudent != null)
                                    Console.WriteLine(foundStudent.PrintDetails());
                                else
                                    Console.WriteLine("Student Not Found!");

                                break;
                            case "4":
                                Console.Write("Enter Student ID: ");
                                int updateId = Convert.ToInt32(Console.ReadLine());

                                Student updateStudent = manager.FindStudent(updateId);

                                if (updateStudent != null)
                                {
                                    Console.Write("Enter New Name: ");
                                    updateStudent.Name = Console.ReadLine();

                                    Console.Write("Enter New Age: ");
                                    updateStudent.Age = Convert.ToInt32(Console.ReadLine());

                                    Console.WriteLine("Student Updated Successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("Student Not Found!");
                                }

                                break;

                            case "5":
                                Console.Write("Enter Student ID: ");
                                int deleteId = Convert.ToInt32(Console.ReadLine());

                                Student deleteStudent = manager.FindStudent(deleteId);

                                if (deleteStudent != null)
                                {
                                    manager.Students.Remove(deleteStudent);
                                    Console.WriteLine("Student Deleted Successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("Student Not Found!");
                                }

                                break;

                            case "6":
                                Console.Write("Enter Course ID: ");
                                int courseId = Convert.ToInt32(Console.ReadLine());

                                Console.Write("Enter Course Title: ");
                                string title = Console.ReadLine();

                                Console.Write("Enter Instructor ID: ");
                                int courseInstructorId = Convert.ToInt32(Console.ReadLine());

                                Instructor courseInstructor =
                                    manager.FindInstructor(courseInstructorId);

                                if (courseInstructor != null)
                                {
                                    Course course = new Course(
                                        courseId,
                                        title,
                                        courseInstructor
                                    );

                                    if (manager.AddCourse(course))
                                        Console.WriteLine("Course Added Successfully!");
                                    else
                                        Console.WriteLine("Course ID Already Exists!");
                                }
                                else
                                {
                                    Console.WriteLine("Instructor Not Found!");
                                }

                                break;
                            case "7":
                                Console.Write("Enter Instructor ID: ");
                                int instructorId = Convert.ToInt32(Console.ReadLine());

                                Console.Write("Enter Instructor Name: ");
                                string instructorName = Console.ReadLine();

                                Console.Write("Enter Specialization: ");
                                string specialization = Console.ReadLine();

                                Instructor instructor = new Instructor(
                                    instructorId,
                                    instructorName,
                                    specialization
                                );

                                if (manager.AddInstructor(instructor))
                                    Console.WriteLine("Instructor Added Successfully!");
                                else
                                    Console.WriteLine("Instructor ID Already Exists!");

                                break;
                            case "8":
                                Console.Write("Enter Student ID: ");
                                int enrollStudentId = Convert.ToInt32(Console.ReadLine());

                                Console.Write("Enter Course ID: ");
                                int enrollCourseId = Convert.ToInt32(Console.ReadLine());

                                if (manager.EnrollStudentInCourse(
                                    enrollStudentId, enrollCourseId))
                                {
                                    Console.WriteLine("Enrollment Successful!");
                                }
                                else
                                {
                                    Console.WriteLine(
                                        "Student or Course Not Found, or Already Enrolled!"
                                    );
                                }

                                break;
                            case "9":
                                for (int i = 0; i < manager.Courses.Count; i++)
                                {
                                    Console.WriteLine(manager.Courses[i].PrintDetails());
                                    Console.WriteLine("----------------------");
                                }
                                break;
                            case "10":
                                for (int i = 0; i < manager.Instructors.Count; i++)
                                {
                                    Console.WriteLine(
                                        manager.Instructors[i].PrintDetails()
                                    );

                                    Console.WriteLine("----------------------");
                                }
                                break;
                            case "0":
                                Console.WriteLine("Goodbye!");
                                break;

                            default:
                                Console.WriteLine("Invalid Choice!");
                                break;
                        }

                    } while (choice != 0);
    }
            }
                               
                        }
            }
        }
            
            
            

    










        internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
} 
