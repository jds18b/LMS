using System;
using System.Collections.ObjectModel;
using System.Text;
using Library.LMS.Models;
using Library.LMS.Services;

namespace MAUI.LMS.ViewModels
{
    partial class StudentPageViewModel : BaseViewModel
    {
        public void RefreshStudentList()
        {
            NotifyPropertyChanged("Students");
        }
        public ObservableCollection<StudentViewModel> Students
        {
            get
            {
                var students = StudentServiceProxy.Current.Students
                    .Select(s => new StudentViewModel(s));
                if(students is not null)
                {
                    return new ObservableCollection<StudentViewModel>(students);
                }
                return new ObservableCollection<StudentViewModel>();
            }
        }

        public Student? SelectedStudent { get; set; }
    }
}
