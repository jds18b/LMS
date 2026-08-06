using API.LMS.Database;
using Library.LMS.Models;

namespace API.LMS.EC
{
    public class ModuleEC
    {
        public ModuleEC(EFContext context) { db = context; }

        private readonly EFContext db;

        public IEnumerable<Module> GetModulesByCourse(int courseId)
        {
            return db.Modules.Where(m => m.CourseId == courseId);
            /*var course = db.Courses.FirstOrDefault(c => c.Id == courseId);
            if(course is null)
            {
                return [];
            }
            return course.Modules;*/
        }

        public Module AddOrUpdateCourseModule(Module module, int courseId)
        {
            var course = db.Courses.FirstOrDefault(c => c.Id == courseId);
            if(course is null)
            {
                return module;
            }

            // Add
            if(module.Id == 0)
            {
                module.Course = null;
                module = db.Modules.Add(module).Entity;
                /*module.Id = MockDatabase.ModuleKey + 1;
                course.Modules.Add(module);
                MockDatabase.Modules.Add(module);*/
            }
            // Or update
            else
            {
                var moduleToUpdate = db.Modules.FirstOrDefault(m => m.Id == module.Id);
                if(moduleToUpdate is not null)
                {
                    db.Modules.Entry(moduleToUpdate).CurrentValues.SetValues(module);
                }
                /*course.Modules = [.. course.Modules.Select(m => m.Id == module.Id ? module : m)];
                MockDatabase.Modules = [.. MockDatabase.Modules.Select(m => m.Id == module.Id ? module : m)];*/
            }

            db.SaveChanges();

            return module;
        }

        public Module? DeleteCourseModule(int moduleId, int courseId)
        {
            Module module = db.Modules.FirstOrDefault(m => m.Id == moduleId);
            Course course = db.Courses.FirstOrDefault(c => c.Id == courseId);

            if(module is null)
            {
                return null;
            }
            /*if(course is not null)
            {
                var courseModule = course.Modules.FirstOrDefault(m => m.Id == moduleId);
                if(courseModule is not null) course.Modules.Remove(courseModule);
            }*/

            db.Modules.Remove(module);

            db.SaveChanges();

            return module;
        }
    }
}
