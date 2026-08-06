using API.LMS.Database;
using Library.LMS.Models;

namespace API.LMS.EC
{
    public class StudentEC
    {
        public StudentEC(EFContext context, EnrollmentEC enrollmentEC) 
        {
            db = context;
            _enrollmentEC = enrollmentEC;
        }

        private readonly EFContext db;
        private readonly EnrollmentEC _enrollmentEC;
        
        public IEnumerable<Student> GetStudents()
        {
            return db.Students.Take(100);
        }

        public Student? GetStudentById(int id)
        {
            return db.Students.FirstOrDefault(s => s.Id == id);
        }

        public Student AddOrUpdate(Student student)
        {
            if(student.Id <= 0)
            {
                student = db.Students.Add(student).Entity;
                /*student.Id = MockDatabase.StudentKey + 1;
                MockDatabase.Students.Add(student);*/
            }
            else
            {
                var studentToUpdate = db.Students.FirstOrDefault(s => s.Id == student.Id);
                if(studentToUpdate is not null)
                {
                    db.Students.Entry(studentToUpdate).CurrentValues.SetValues(student);
                    //MockDatabase.Students = [.. MockDatabase.Students.Select(s => s.Id == student.Id ? student : s)]    ;
                }    
            }

            db.SaveChanges();

            return student;
        }

        public Student? Delete(int id)
        {
            Student studentToDelete = db.Students.FirstOrDefault(s => s.Id == id);

            if(studentToDelete is null)
            {
                return null;
            }

            _enrollmentEC.DeleteStudentEnrollments(studentToDelete.Id);
            db.Students.Remove(studentToDelete);

            db.SaveChanges();

            return studentToDelete;
        }
    }
}
