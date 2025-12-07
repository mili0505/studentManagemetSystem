using System.Linq;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Students.Any()) return; // already seeded

            var students = new[]
            {
                new Student { Name = "Aman Sharma" },
                new Student { Name = "Priya Singh" },
                new Student { Name = "Ravi Kumar" }
            };

            var courses = new[]
            {
                new Course { Title = "Data Structures" },
                new Course { Title = "Databases" },
                new Course { Title = "Web Development" }
            };

            context.Students.AddRange(students);
            context.Courses.AddRange(courses);
            context.SaveChanges();

            var enrollments = new[]
            {
                new Enrollment { StudentId = students[0].Id, CourseId = courses[0].Id, Grade = 85 },
                new Enrollment { StudentId = students[0].Id, CourseId = courses[1].Id, Grade = 78 },
                new Enrollment { StudentId = students[1].Id, CourseId = courses[1].Id, Grade = 92 },
                new Enrollment { StudentId = students[2].Id, CourseId = courses[2].Id, Grade = 74 }
            };

            context.Enrollments.AddRange(enrollments);
            context.SaveChanges();
        }
    }
}
