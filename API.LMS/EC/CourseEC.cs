using API.LMS.Database;
using Library.LMS.Models;
using Microsoft.EntityFrameworkCore;

namespace API.LMS.EC
{
    public class CourseEC
    {
        public CourseEC(EFContext context, EnrollmentEC enrollmentEC) 
        { 
            db = context;
            _enrollmentEC = enrollmentEC;
        }

        private readonly EFContext db;
        private readonly EnrollmentEC _enrollmentEC;

        public IEnumerable<Course> GetCourses()
        {
            return db.Courses.Include(c => c.Modules).Take(100);
            //return MockDatabase.Courses.Take(100);
        }

        public Course? GetCourseById(int id)
        {
            return db.Courses.Include(c => c.Modules).FirstOrDefault(c => c.Id == id);
            //return MockDatabase.Courses.FirstOrDefault(c => c.Id == id);
        }

        public Course AddOrUpdate(Course course)
        {
            if (course.Id <= 0)
            {
                course = db.Courses.Add(course).Entity;
                //course.Id = MockDatabase.CourseKey + 1;
                //MockDatabase.Courses.Add(course);
            }
            else
            {
                var courseToUpdate = db.Courses.FirstOrDefault(c => c.Id == course.Id);
                if(courseToUpdate is not null)
                {
                    db.Courses.Entry(courseToUpdate).CurrentValues.SetValues(course);
                }
                /*var courseToUpdate = MockDatabase.Courses.FirstOrDefault(c => c.Id == course.Id);
                if(courseToUpdate is not null)
                {
                    MockDatabase.Courses = [.. MockDatabase.Courses.Select(c => c.Id == course.Id ? course : c)];
                }*/
            }

            db.SaveChanges();

            return course;
        }

        public Course? Delete(int id)
        {
            Course courseToDelete = db.Courses.FirstOrDefault(c => c.Id == id);
            if (courseToDelete is null)
            {
                return null;
            }

            _enrollmentEC.DeleteCourseEnrollments(courseToDelete.Id);
            db.Courses.Remove(courseToDelete);
            

            db.SaveChanges();

            return courseToDelete;
            /*Course courseToDelete = MockDatabase.Courses.FirstOrDefault(c => c.Id == id);
            if(courseToDelete is null )
            {
                return null;
            }

            _enrollmentEC.DeleteCourseEnrollments(courseToDelete.Id);
            MockDatabase.Courses.Remove(courseToDelete);
            return courseToDelete;*/
        }
    }
}
