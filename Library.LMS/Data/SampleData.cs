using Library.LMS.Models;
using Library.LMS.Services;
using System.Reflection.Metadata;

namespace Library.LMS.Data
{
    public static class SampleData
    {
        public static List<Student> Students = [
            new Student {
                Name = "John Smith",
                Code = "js24",
                Classification = "Junior",
                Id = 1
            },
            new Student {
                Name = "Jane Doe",
                Code = "jd26",
                Classification = "Freshman",
                Id = 2
            },
            new Student {
                Name = "Bob Example",
                Code = "be23",
                Classification = "Senior",
                Id = 3
            }
        ];
        public static Module module1 = new Module
        {
            Id = 1,
            Content = ["A course has a list of students", "A course has a list of modules", "A course has a list of assignments"]
        };
        public static Course Course1 { get; set; } = new Course
        {
            Id = 1,
            Name = "Intro to Courses",
            Code = "COR1000",
            Description = "Properties of courses, course enrollement and management, etc.",
            Modules = [
                module1
            ],
            Assignments = [
                new Assignment {
                    Name = "Course creation",
                    Description = "Create a sample course",
                    AvailablePoints = 100,
                    DueDate = new DateTime(2026, 7, 31)
                }
            ],
            Season = Season.Summer,
            Year = 2026
        };

        public static Module module2 = new Module {
            Id = 2,
            Content = ["This is a second course with a single module"]
        };
        public static Course Course2 { get; set; } = new Course
        {
            Id = 2,
            Name = "A Second Course",
            Code = "COR2015",
            Description = "Advanced topics in the study of courses",
            Modules = [
                    module2
                ],
            Assignments = [
                new Assignment {
                    Name = "Manage course content",
                    Description = "Add content to a course",
                    AvailablePoints = 25,
                    DueDate = new DateTime(2026, 8, 1)
                }
                ],
            Season = Season.Summer,
            Year = 2026
        };

        public static Course Course3 { get; set; } = new Course
        {
            Id = 3,
            Name = "Future Course",
            Code = "FUT2027",
            Description = "A course that occurs in a future semester",
            Modules = [],
            Assignments = [],
            Season = Season.Fall,
            Year = 2026
        };

        public static void SeedData()
        {
            foreach (var student in Students)
            {
                StudentServiceProxy.Current.AddOrUpdate(student);
            }
            foreach (var user in StudentServiceProxy.Current.Students)
            {
                if(user is Student && user is not null)
                {
                    Course1.Enroll(user as Student);
                }
            }
            CourseServiceProxy.Current.AddOrUpdate(Course1);
            Course2.Enroll(Students[0]);
            Course2.Enroll(Students[1]);
            CourseServiceProxy.Current.AddOrUpdate(Course2);
            CourseServiceProxy.Current.AddOrUpdate(Course3);
        }
    }
}
