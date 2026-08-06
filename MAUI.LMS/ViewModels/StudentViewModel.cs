using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Windows.Input;
using Library.LMS.Models;
using Library.LMS.Services;

namespace MAUI.LMS.ViewModels
{
    class StudentViewModel : BaseViewModel
    {
        public StudentViewModel()
        {
            Model = new();
            SetupCommands();
        }

        public StudentViewModel(Student s)
        {
            Model = s;
            SetupCommands();
        }

        public void SetupCommands()
        {
            SelectCommand = new Command(DoSelect);
            EditCommand = new Command(DoEdit);
            DeleteCommand = new Command(DoDelete);
        }

        private void DoSelect()
        {
            AppShell.Current.GoToAsync($"//StudentHome?studentId={Model?.Id}");
        }
        
        private void DoEdit()
        {
            AppShell.Current.GoToAsync($"//EditStudent?studentId={Model?.Id}");
        }
        private async void DoDelete()
        {
            // Technically this is bad MVVM, and the proper way to handle this would be to inject a dialogue service into the viewmodel,
            // that way a UI concern isn't placed in a viewmodel. I have made the executive decision that is more effort than it's worth
            // for a project of this scale
            bool confirm = true;
            //bool confirm = await Application.Current?.Windows[0].Page?.DisplayAlertAsync("Confirm deletion", $"Really delete {Name}?", "Confirm", "Cancel");
            if(confirm)
            {
                StudentServiceProxy.Current.Delete(Model.Id);
            }
        }

        public string? Name
        {
            get => Model.Name;

            set
            {
                if(Model.Name != value)
                {
                    Model.Name = value ?? "";
                }
            }
        }
        
        public Student Model { get; set; }
        
        public ICommand SelectCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
    }
}
