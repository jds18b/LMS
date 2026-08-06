using Library.LMS.Models;
using Library.LMS.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MAUI.LMS.ViewModels
{
    class RosterViewModel : BaseViewModel
    {
        public RosterViewModel()
        {
            Model = new();
            SetupCommands();
        }

        public RosterViewModel(Student s, int courseId)
        {
            Model = s;
            CourseId = courseId;
            SetupCommands();
        }

        public void SetupCommands()
        {
            UnenrollCommand = new Command(DoUnenroll);
        }

        public void DoUnenroll()
        {
            CourseServiceProxy.Current.UnenrollStudent(CourseId, Model.Id);
        }

        public string Name => Model.Name;

        public int Id => Model.Id;

        public int CourseId;

        public Student Model { get; set; }

        public ICommand UnenrollCommand { get; set; }
    }
}
