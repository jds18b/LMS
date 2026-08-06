using Library.LMS.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.LMS.Models
{
    public class Student : User
    {
        // Could theoretically become an enum when we know the set of all classifications
        public string Classification { get; set; } = string.Empty;

        public void Enroll(Course course)
        {
            EnrollmentServiceProxy.Current.Add(new Enrollment
            {
                StudentId = Id,
                CourseId = Id
            });
        }

        public Student()
        {

        }

        public Student(Student student)
        {
            Id = student.Id;
            Name = student.Name;
            Code = student.Code;
            Classification = student.Classification;
        }
    }
}
