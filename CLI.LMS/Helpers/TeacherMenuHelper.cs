using System;
using System.Collections.Generic;
using System.Text;
using Library.LMS.Models;
using Library.LMS.Services;

namespace CLI.LMS.Helpers
{
    public class TeacherMenuHelper
    {
        public Teacher teacher = new()
        {
            Id = 1,
            Name = "Test Teacher",
            Code = "tteach",
            YearsOfExperience = 5
        };
        public void EnterMainMenu()
        {
            StudentServiceProxy.Current.AddOrUpdate(teacher);
            Console.WriteLine("--=========================--");
            Console.WriteLine("Teacher Main Menu:");
            Console.WriteLine("--=========================--\n");
            string userChoice;
            do
            {
                Console.WriteLine("Select an option:");
                Console.WriteLine("1. View Courses");
                Console.WriteLine("2. Create a Course");
                // Once full functionality is created we can change this
                Console.WriteLine("Q: Quit");
                userChoice = Console.ReadLine();
                if(userChoice == "1")
                {
                    foreach(var course in CourseServiceProxy.Current.Courses)
                    {
                        Console.WriteLine($"{course.Code}: {course.Name}");
                    }
                }
                else if(userChoice == "2")
                {
                    AddCourseConsole();
                }
            }
            while (!userChoice.Equals("Q", StringComparison.InvariantCultureIgnoreCase));
            
            
        }
        public void AddCourseConsole()
        {
            string name;
            string code;
            string description; 
            Console.Write("Enter a course name: ");
            name = Console.ReadLine() ?? "";
            Console.Write("Enter course code: ");
            code = Console.ReadLine() ?? "";
            Console.Write("Enter course description: ");
            description = Console.ReadLine() ?? "";
            Course newCourse = new()
            {
                Name = name,
                Code = code,
                Description = description,
                TaughtBy = teacher
            };
            CourseServiceProxy.Current.Add(newCourse);
            Console.WriteLine("Course created.");
        }
    }
}
