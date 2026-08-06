using Library.LMS.Models;
using Library.LMS.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MAUI.LMS.ViewModels
{
    internal class CourseViewModel : BaseViewModel
    {
        public CourseViewModel()
        {
            Model = new();
            SetupCommands();
        }

        public CourseViewModel(Course course)
        {
            Model = course;
            SetupCommands();
        }


        private void SetupCommands()
        {
            EditCommand = new Command(DoEdit);
            GoToPageCommand = new Command(GoToPage);
        }

        private void DoEdit()
        {
            AppShell.Current.GoToAsync($"//EditCourse?courseId={Model?.Id}");
        }

        private void GoToPage()
        {
            AppShell.Current.GoToAsync($"//TeacherCourse?courseId={Model?.Id}");
        }

        public Course Model { get; set; }

        public string? Name
        {
            get => Model.Name;

            set
            {
                if (Model.Name != value)
                {
                    Model.Name = value ?? "";
                }
            }
        }

        private static int SemesterOrder(Season season) => season switch
        {
            Season.Spring => 1,
            Season.Summer => 2,
            Season.Fall => 3,
            _ => 0
        };

        public int SemesterSortKey => Model.Year * 10 + SemesterOrder(Model.Season);

        public IList<Season> Seasons { get; } = Enum.GetValues<Season>().ToList();

        public ICommand EditCommand { get; set; }
        public ICommand GoToPageCommand { get; set; }
    }
}
