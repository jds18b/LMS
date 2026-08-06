using API.LMS.EC;
using Library.LMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.LMS.Controllers
{
    [ApiController]
    [Route("/courses")]
    public class CourseController : ControllerBase
    {
        public CourseController(CourseEC courseEc, StudentEC studentEC, EnrollmentEC enrollmentEc, ModuleEC moduleEC)
        {
            _courseEC = courseEc;
            _studentEC = studentEC;
            _enrollmentEC = enrollmentEc;
            _moduleEC = moduleEC;
        }

        private readonly CourseEC _courseEC;
        private readonly StudentEC _studentEC;
        private readonly EnrollmentEC _enrollmentEC;
        private readonly ModuleEC _moduleEC;

        [HttpGet]
        public IEnumerable<Course> GetCourses()
        {
            return _courseEC.GetCourses();
        }

        [HttpPost]
        public Course AddOrUpdate([FromBody] Course course)
        {
            return _courseEC.AddOrUpdate(course);
        }

        [HttpDelete]
        public Course? DeleteById(int id)
        {
            return _courseEC.Delete(id);
        }

        [HttpGet("{courseId}")]
        public Course? GetCourseById(int courseId)
        {
            return _courseEC.GetCourseById(courseId);
        }

        [HttpGet("{courseId}/roster")]
        public IEnumerable<Student> GetRoster(int courseId)
        {
            return _enrollmentEC.GetRosterByClass(courseId);
        }

        [HttpPost("{courseId}/roster")]
        public Enrollment? EnrollStudent(int courseId, [FromBody] int studentId)
        {
            var student = _studentEC.GetStudentById(studentId);
            var course = _courseEC.GetCourseById(courseId);
            if (student is null || course is null)
            {
                return null;
            }
            return _enrollmentEC.AddOrUpdate(courseId, studentId);
        }

        [HttpDelete("{courseId}/roster/{studentId}")]
        public Enrollment? UnenrollStudent(int courseId, int studentId)
        {
            var student = _studentEC.GetStudentById(studentId);
            var course = _courseEC.GetCourseById(courseId);
            if (student is null || course is null)
            {
                return null;
            }
            return _enrollmentEC.Delete(courseId, studentId);
        }

        [HttpGet("{courseId}/modules")]
        public IEnumerable<Module> GetCourseModules(int courseId)
        {
            return _moduleEC.GetModulesByCourse(courseId).Take(100);
        }

        [HttpPost("{courseId}/modules")]
        public Module AddOrUpdateCourseModule(int courseId, [FromBody] Module module)
        {
            return _moduleEC.AddOrUpdateCourseModule(module, courseId);
        }

        [HttpDelete("{courseId}/modules/{moduleId}")]
        public Module? DeleteModule(int courseId, int moduleId)
        {
            return _moduleEC.DeleteCourseModule(moduleId, courseId);
        }
    }
}
