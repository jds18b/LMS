using API.LMS.EC;
using Library.LMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.LMS.Controllers
{
    [ApiController]
    [Route("students")]
    public class StudentController : ControllerBase
    {
        public StudentController(StudentEC studentEC, EnrollmentEC enrollmentEC) 
        {
            _studentEC = studentEC;
            _enrollmentEC = enrollmentEC;
        }

        private readonly StudentEC _studentEC;
        private readonly EnrollmentEC _enrollmentEC;

        [HttpGet]
        public IEnumerable<Student> GetStudents()
        {
            return _studentEC.GetStudents();
        }

        [HttpGet("{studentId}/courses")]
        public IEnumerable<Course> GetEnrollments(int studentId)
        {
            return _enrollmentEC.GetCoursesByStudent(studentId);
        }

        [HttpPost]
        public Student AddOrUpdate([FromBody] Student student)
        {
            return _studentEC.AddOrUpdate(student);
        }

        [HttpDelete("{id}")]
        public Student? DeleteById(int id)
        {
            return _studentEC.Delete(id);
        }
    }
}
