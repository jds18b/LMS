using Library.LMS.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Library.LMS.Models
{
    public enum Season
    {
        Spring,
        Summer,
        Fall
    }
    
    public class Course
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Season Season { get; set; }
        public int Year { get; set; }
        public string Semester => $"{Enum.GetName(Season)} {Year}";
        public List<Module> Modules { get; set; } = [];
        public List<Assignment> Assignments { get; set; } = [];

        public void Enroll(Student student)
        {
            EnrollmentServiceProxy.Current.Add(new Enrollment
            {
                CourseId = Id,
                StudentId = student.Id
            });
        }
        public Course()
        {

        }

        public Course(Course course)
        {
            Id = course.Id;
            Code = course.Code;
            Name = course.Name;
            Description = course.Description;
            Season = course.Season;
            Year = course.Year;
            Modules = [.. course.Modules];
            Assignments = [.. course.Assignments];
        }
    }
}
