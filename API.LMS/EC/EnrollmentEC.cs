using API.LMS.Database;
using Library.LMS.Models;
using Microsoft.EntityFrameworkCore;

namespace API.LMS.EC
{
    public class EnrollmentEC
    {
        public EnrollmentEC(EFContext context) { db = context; }

        private readonly EFContext db;

        public IEnumerable<Enrollment> GetEnrollments()
        {
            return db.Enrollments.Take(100);
            //return MockDatabase.Enrollments.Take(100);
        }

        public IEnumerable<Student> GetRosterByClass(int courseID)
        {
            var enrollments = db.Enrollments.Where(e => e.CourseId == courseID).Take(100);
            var studentIds = enrollments.Select(e => e.StudentId).ToList();
            return db.Students.Where(s => studentIds.Contains(s.Id)).Take(100);

            /*var enrollments = MockDatabase.Enrollments.Where(e => e.CourseId == courseID).Take(100);
            var studentIds = enrollments.Select(e => e.StudentId).ToList();
            return MockDatabase.Students.Where(s => studentIds.Contains(s.Id)).Take(100);*/
        }

        public IEnumerable<Course> GetCoursesByStudent(int studentId)
        {
            var enrollments = db.Enrollments.Where(e => e.StudentId == studentId).Take(100);
            var courseIds = enrollments.Select(e => e.CourseId).ToList();
            return db.Courses.Where(c => courseIds.Contains(c.Id)).Take(100);
        }

        public Enrollment AddOrUpdate(Enrollment enrollment)
        {
            if(enrollment.Id <= 0)
            {
                enrollment = db.Enrollments.Add(enrollment).Entity;
                //enrollment.Id = MockDatabase.EnrollmentKey + 1;
                //MockDatabase.Enrollments.Add(enrollment);
            }
            else
            {
                var enrollmentToUpdate = db.Enrollments.FirstOrDefault(e => e.Id == enrollment.Id);
                if (enrollmentToUpdate is not null)
                {
                    db.Enrollments.Entry(enrollmentToUpdate).CurrentValues.SetValues(enrollment);
                    //MockDatabase.Enrollments = [.. MockDatabase.Enrollments.Select(e => e.Id == enrollment.Id ? enrollment : e)];
                }
            }

            db.SaveChanges();

            return enrollment;
        }

        public Enrollment AddOrUpdate(int courseId, int studentId)
        {
            var priorEnrollment = db.Enrollments.FirstOrDefault(e => e.CourseId == courseId && e.StudentId == studentId);
            var newEnrollment = new Enrollment
            {
                CourseId = courseId,
                StudentId = studentId
            };
            if (priorEnrollment is null)
            {
                priorEnrollment = db.Enrollments.Add(newEnrollment).Entity;
            }
            else
            {
                db.Enrollments.Entry(priorEnrollment).CurrentValues.SetValues(newEnrollment);
                //MockDatabase.Enrollments = [.. MockDatabase.Enrollments.Select(e => e.Id == priorEnrollment.Id ? priorEnrollment : e)];
            }

            db.SaveChanges();

            return priorEnrollment;
        }

        public Enrollment? Delete(int id)
        {
            Enrollment? enrollmentToDelete = db.Enrollments.FirstOrDefault(e => e.Id == id);
            if(enrollmentToDelete is null)
            {
                return null;
            }

            db.Enrollments.Remove(enrollmentToDelete);

            db.SaveChanges();

            return enrollmentToDelete;
        }

        public Enrollment? Delete(int courseId, int studentId)
        {
            Enrollment? enrollmentToDelete = db.Enrollments.FirstOrDefault(e => e.CourseId == courseId && e.StudentId == studentId);
            if(enrollmentToDelete is null)
            {
                return null;
            }
            db.Enrollments.Remove(enrollmentToDelete);

            db.SaveChanges();

            return enrollmentToDelete;
        }

        public void DeleteStudentEnrollments(int studentId)
        {
            db.Enrollments.Where(e => e.StudentId == studentId).ExecuteDelete();
            //MockDatabase.Enrollments = [.. MockDatabase.Enrollments.Where(e => e.StudentId != studentId)];
        }

        public void DeleteCourseEnrollments(int courseId)
        {
            db.Enrollments.Where(e => e.CourseId == courseId).ExecuteDelete();
            //MockDatabase.Enrollments = [.. MockDatabase.Enrollments.Where(e => e.CourseId != courseId)];
        }
    }
}
