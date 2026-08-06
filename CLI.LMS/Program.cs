using CLI.LMS.Helpers;
using Library.LMS.Models;
using Library.LMS.Services;
using Library.LMS.Data;

namespace CLI.LMS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CourseServiceProxy.Current.Add(SampleData.Course1);
            var userChoice = "1";
            do
            {
                Console.WriteLine("Welcome to the Learning Management System");
                Console.WriteLine("Please select a user type:");
                Console.WriteLine("1. Student");
                Console.WriteLine("2. Teacher");
                Console.WriteLine("3. Quit Application");
                userChoice = Console.ReadLine();

                if (userChoice.Equals("1"))
                {
                    new StudentMenuHelper().EnterMainMenu();
                } else if(userChoice.Equals("2"))
                {
                    new TeacherMenuHelper().EnterMainMenu();    
                }

            } while (userChoice != "3");
        }
    }
}
