using Library.LMS.Models;
using Library.LMS.Data;

namespace API.LMS.Database
{
    public static class MockDatabase
    {
        public static List<Student> Students { get; set; } = [.. SampleData.Students];

        public static int StudentKey => Students.Count != 0 ? Students.Select(s => s.Id).Max() : 0;

        public static List<Course> Courses { get; set; } =
        [
            SampleData.Course1,
            SampleData.Course2,
            SampleData.Course3
        ];

        public static int CourseKey => Courses.Count != 0 ? Courses.Select(s => s.Id).Max() : 0;

        public static List<Enrollment> Enrollments { get; set; } = [
            new Enrollment{
                StudentId = 1,
                CourseId = 1,
                Id = 1
            },
            new Enrollment{
                StudentId = 2,
                CourseId = 1,
                Id = 2
            },
            new Enrollment{
                StudentId = 3,
                CourseId = 1,
                Id = 3
            },
            new Enrollment{
                StudentId = 1,
                CourseId = 2,
                Id = 4
            },
            new Enrollment{
                StudentId = 2,
                CourseId = 2,
                Id = 5
            }
        ];
        public static int EnrollmentKey => Enrollments.Count != 0 ? Enrollments.Select(e => e.Id).Max() : 0;

        public static List<Module> Modules { get; set; } = [
            SampleData.module1,
            SampleData.module2
        ];

        public static int ModuleKey => Modules.Count != 0 ? Modules.Max(m => m.Id) : 0;
    }
}