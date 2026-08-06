using Library.eCommerce.Utilities;
using Library.LMS.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.LMS.Services
{
    public class StudentServiceProxy
    {
        private StudentServiceProxy()
        {
            var studentsString = new WebRequestHandler().Get("/students").Result;
            var usersList = JsonConvert.DeserializeObject<List<Student>>(studentsString);
            _students = usersList ?? [];
            
        }

        private static StudentServiceProxy? _instance;
        private static readonly System.Threading.Lock _mutex = new();

        public static StudentServiceProxy Current
        {
            get
            {
                lock (_mutex)
                {
                    _instance ??= new StudentServiceProxy();
                }
                return _instance;
            }
        }

        private List<Student> _students;
        public List<Student> Students
        {
            get { return _students; }
        }

        public void AddOrUpdate(Student student)
        {
            bool isAdd = false;
            if (student is null) return;

            if (student.Id == 0) isAdd = true;

            var response = new WebRequestHandler().Post("/students", student).Result;
            if (response is not null)
            {
                student = JsonConvert.DeserializeObject<Student>(response);
                // Add
                if (isAdd)
                    Students.Add(student);
                // Or update
                else
                    _students = [.. _students.Select(s => s.Id == student.Id ? student : s)];
            }
        }

        public Student? Delete(int id)
        {
            var student = Students.FirstOrDefault(x => x.Id == id);
            if(student is not null)
            {
                _students.Remove(student);
            }
            
            // Remove all student enrollments
            EnrollmentServiceProxy.Current.Enrollments.RemoveAll(x => x.StudentId == id);

            var response = new WebRequestHandler().Delete($"/students/{id}").Result;

            return student;
        }
    }
}
