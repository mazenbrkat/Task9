using StudentSystem.Models;
using StudentSystem.Data;
using System.Linq;

namespace StudentSystem.Data
{
    public static class SeedData
    {
        public static void Initialize(StudentSystemContext context)
        {
            if (context.Students.Any())
            {
                return;
            }

            // Seed students
            Student student1 = new Student()
            {
                Name = "Ahmed",
                PhoneNumber = "0123456789",
                RegisteredOn = DateTime.Now,
                Birthday = new DateTime(2003, 5, 10)
            };

            Student student2 = new Student()
            {
                Name = "Mohamed",
                PhoneNumber = "0112345678",
                RegisteredOn = DateTime.Now,
                Birthday = new DateTime(2002, 8, 15)
            };

            Student student3 = new Student()
            {
                Name = "Ali",
                PhoneNumber = "0101234567",
                RegisteredOn = DateTime.Now,
                Birthday = null
            };

            context.Students.AddRange(student1, student2, student3);

           

            // Seed courses
            Course course1 = new Course()
            {
                Name = "C# Programming",
                Description = "Learn C# from basics",
                StartDate = new DateTime(2026, 12, 1),
                EndDate = new DateTime(2027, 1, 1),
                Price = 1500
            };

            Course course2 = new Course()
            {
                Name = "SQL Server",
                Description = "Learn SQL Server",
                StartDate = new DateTime(2026, 12, 5),
                EndDate = new DateTime(2027, 1, 5),
                Price = 1200
            };

            context.Courses.AddRange(course1, course2);

         

            // Seed enrollments
            StudentCourse enrollment1 = new StudentCourse()
            {
                Student = student1,
                Course = course1
            };

            StudentCourse enrollment2 = new StudentCourse()
            {
                Student = student2,
                Course = course1
            };

            StudentCourse enrollment3 = new StudentCourse()
            {
                Student = student1,
                Course = course2
            };
            context.StudentCourses.AddRange(
              enrollment1, enrollment2,enrollment3);


            // Seed resources
            Resource resource1 = new Resource()
            {
                Name = "C# Lecture",
                Url = "https://example.com/csharp",
                ResourceType = ResourceType.Video,
                Course = course1
            };

            Resource resource2 = new Resource()
            {
                Name = "SQL Presentation",
                Url = "https://example.com/sql",
                ResourceType = ResourceType.Presentation,
                Course = course2
            };

            Resource resource3 = new Resource()
            {
                Name = "C# Documentation",
                Url = "https://example.com/docs",
                ResourceType = ResourceType.Document,
                Course = course1
            };

            context.Resources.AddRange(resource1,resource2,resource3);

            // Seed homeworks
            Homework homework1 = new Homework()
            {
                Content = "homework1.pdf",
                ContentType = ContentType.Pdf,
                SubmissionTime = DateTime.Now,
                Student = student1,
                Course = course1
            };

            Homework homework2 = new Homework()
            {
                Content = "homework2.zip",
                ContentType = ContentType.Zip,
                SubmissionTime = DateTime.Now,
                Student = student2,
                Course = course1
            };

            Homework homework3 = new Homework()
            {
                Content = "homework3.pdf",
                ContentType = ContentType.Pdf,
                SubmissionTime = DateTime.Now,
                Student = student1,
                Course = course2
            };
            context.Homeworks.AddRange(homework1,homework2,homework3);


            context.SaveChanges();
        }
    }
}
