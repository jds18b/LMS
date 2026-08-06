using Library.eCommerce.Utilities;
using Library.LMS.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.LMS.Services
{
    public class CourseServiceProxy
    {
        private CourseServiceProxy() 
        {
            var coursesString = new WebRequestHandler().Get("/courses").Result;
            var courses = JsonConvert.DeserializeObject<List<Course>>(coursesString);
            _courses = courses ?? [];
        }

        public void RefetchCourses()
        {
            var coursesString = new WebRequestHandler().Get("/courses").Result;
            var courses = JsonConvert.DeserializeObject<List<Course>>(coursesString);
            _courses = courses ?? [];
        }

        private static CourseServiceProxy? _instance;
        private static readonly System.Threading.Lock _mutex = new();

        public static CourseServiceProxy Current
        {
            get
            {
                lock (_mutex)
                {
                    _instance ??= new CourseServiceProxy();
                }
                return _instance;
            }
        }

        private List<Course> _courses;
        public List<Course> Courses
        {
            get { return  _courses; }
        }

        public void AddOrUpdate(Course course) 
        {
            if (course is null)
                return;
            foreach(Module module in course.Modules)
            {
                module.CourseId = course.Id;
                module.Course = course;
            }
            var response = new WebRequestHandler().Post("/courses", course).Result;
            if(response is not null)
            {
                var addedCourse = JsonConvert.DeserializeObject<Course>(response);
                RefetchCourses();
            }
        }

        public Course? Delete(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);
            if(course is not null)
            {
                _courses.Remove(course);
            }

            // TODO: Remove all enrollments

            var response = new WebRequestHandler().Delete($"/courses/{id}").Result;

            return course;
        }

        public IEnumerable<Student> GetRosterByCourse(int courseId)
        {
            var rosterString = new WebRequestHandler().Get($"/courses/{courseId}/roster").Result;
            var roster = JsonConvert.DeserializeObject<List<Student>>(rosterString);
            return roster;
        }

        public Enrollment? UnenrollStudent(int courseId, int studentId)
        {
            var course = Courses.FirstOrDefault(c => c.Id == courseId);
            var student = StudentServiceProxy.Current.Students.FirstOrDefault(s => s.Id == studentId);
            if(course is null || student is null)
            {
                return null;
            }

            var response = new WebRequestHandler().Delete($"/courses/{courseId}/roster/{studentId}").Result;
            var enrollment = JsonConvert.DeserializeObject<Enrollment>(response);
            return enrollment;
        }

        public Enrollment? EnrollStudent(int courseId, int studentId)
        {
            var course = Courses.FirstOrDefault(c => c.Id == courseId);
            var student = StudentServiceProxy.Current.Students.FirstOrDefault(s => s.Id == studentId);
            if (course is null || student is null)
            {
                return null;
            }

            var response = new WebRequestHandler().Post($"/courses/{courseId}/roster", studentId).Result;
            var enrollment = JsonConvert.DeserializeObject<Enrollment>(response);
            return enrollment;
        }

        public Module? AddOrUpdateCourseModule(Module module, int courseId)
        {
            var course = Courses.FirstOrDefault(c => c.Id == courseId);
            if(course is null)
            {
                return null;
            }
            module.CourseId = course.Id;
            module.Course = course;

            var response = new WebRequestHandler().Post($"/courses/{courseId}/modules", module).Result;
            var responseModule = JsonConvert.DeserializeObject<Module>(response);
            return responseModule;
        }

        public Module? RemoveCourseModule(int moduleId, int courseId)
        {
            var course = Courses.FirstOrDefault(c => c.Id == courseId);
            if (course is null)
            {
                return null;
            }

            var response = new WebRequestHandler().Delete($"/courses/{courseId}/modules/{moduleId}").Result;
            var responseModule = JsonConvert.DeserializeObject<Module>(response);

            if(responseModule is not null)
            {
                course.Modules.RemoveAll(m => m.Id == responseModule.Id);
            }

            return responseModule;
        }
    }
}
