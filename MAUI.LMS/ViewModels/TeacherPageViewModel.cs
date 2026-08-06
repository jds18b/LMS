using Library.LMS.Models;
using Library.LMS.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MAUI.LMS.ViewModels
{
    class TeacherPageViewModel : BaseViewModel
    {
        public void RefreshStudentList()
        {
            NotifyPropertyChanged("Students");
        }

        public void RefreshCourseList()
        {
            NotifyPropertyChanged("Courses");
        }

        public ObservableCollection<StudentViewModel> Students
        {
            get
            {
                var students = StudentServiceProxy.Current.Students
                    .Select(s => new StudentViewModel(s));
                if (students is not null)
                {
                    return new ObservableCollection<StudentViewModel>(students);
                }
                return new ObservableCollection<StudentViewModel>();
            }
        }

        public ObservableCollection<CourseViewModel> Courses
        {
            get
            {
                var courses = CourseServiceProxy.Current.Courses
                    .Where(c => c?.Semester?.ToUpper()?.Contains(SemesterSearchString?.ToUpper() ?? string.Empty) ?? false)
                    .Select(c => new CourseViewModel(c))
                    .OrderByDescending(c => c.SemesterSortKey);
                if(courses is not null)
                {
                    return new ObservableCollection<CourseViewModel>(courses);
                }
                return new ObservableCollection<CourseViewModel>();
            }
        }

        public string? SemesterSearchString { get; set; }
    }
}
