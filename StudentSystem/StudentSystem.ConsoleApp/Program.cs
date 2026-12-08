
using StudentSystem.Data;
using StudentSystem.Models;
using System.Linq;
using (StudentSystemContext context = new StudentSystemContext())
{
    Console.WriteLine("Student System");

    Console.Write("Enter Student Name: ");
    string studentName = Console.ReadLine();

    Console.Write("Enter Course Name: ");
    string courseName = Console.ReadLine();

    Student student = new Student()
    {
        Name = studentName,
        RegisteredOn = DateTime.Now
    };

    Course course = new Course()
    {
        Name = courseName,
        Description = "Added from Console App",
        StartDate = DateTime.Now,
        EndDate = DateTime.Now.AddMonths(1),
        Price = 1000
    };

    context.Students.Add(student);
    context.Courses.Add(course);

    StudentCourse enrollment = new StudentCourse()
    {
        Student = student,
        Course = course
    };

    context.StudentCourses.Add(enrollment);

    context.SaveChanges();
    Console.WriteLine("Data saved successfully!");


    // Display all students, courses, and enrollments
    Console.WriteLine("\nAll Students:");

    var students = context.Students.ToList();

    for (int i = 0; i < students.Count; i++)
    {
        Console.WriteLine(students[i].Name);
    }

    Console.WriteLine("\nAll Courses:");

    var courses = context.Courses.ToList();

    for (int i = 0; i < courses.Count; i++)
    {
        Console.WriteLine(courses[i].Name);
    }


    Console.WriteLine("\nStudent Enrollments:");

    var enrollments = context.StudentCourses.ToList();

    for (int i = 0; i < enrollments.Count; i++)
    {
        Console.WriteLine(
            "Student ID: " + enrollments[i].StudentId +
            " - Course ID: " + enrollments[i].CourseId
        );
    }
}

