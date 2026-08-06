using Library.LMS.Models;
using Library.LMS.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MAUI.LMS.ViewModels
{
    class CourseDetailViewModel : BaseViewModel
    {
        public Course Model { get; set; }

        public ObservableCollection<RosterViewModel> Roster 
        {
            get
            {
                var students = CourseServiceProxy.Current.GetRosterByCourse(Model.Id)
                    .Select(s => new RosterViewModel(s, Model.Id));
                if(students is not null)
                {
                    return new ObservableCollection<RosterViewModel>(students);
                }
                else
                {
                    return new ObservableCollection<RosterViewModel>();
                }
            }
        }

        public ObservableCollection<RosterViewModel> StudentsNotInRoster
        {
            get
            {
                var students = StudentServiceProxy.Current.Students;
                var filtered = students
                    .ExceptBy(CourseServiceProxy.Current.GetRosterByCourse(Model.Id).Select(s => s.Id), a => a.Id)
                    .Select(s => new RosterViewModel(s, Model.Id));
                if(filtered is not null)
                {
                    return new ObservableCollection<RosterViewModel>(filtered);
                }
                else
                {
                    return new ObservableCollection<RosterViewModel>();
                }
            }
        }

        public ObservableCollection<ModuleViewModel> Modules
        {
            get
            {
                var modules = Model.Modules.Select(m => new ModuleViewModel(m, Model.Id));
                if(modules is null)
                {
                    return new ObservableCollection<ModuleViewModel>();
                }
                else
                {
                    return new ObservableCollection<ModuleViewModel>(modules);
                }
            }
        }

        public RosterViewModel SelectedStudent { get; set; }

        public CourseDetailViewModel()
        {
            Model = new();
        }

        public CourseDetailViewModel(Course course)
        {
            Model = course;
        }

        public string Name 
        {
            get => Model.Name;
        }

        public bool IsModulesSelected { get; set; } = true;
        public bool IsRosterSelected => !IsModulesSelected;

        public void RefreshActivePage()
        {
            NotifyPropertyChanged(nameof(IsModulesSelected));
            NotifyPropertyChanged(nameof(IsRosterSelected));
        }

        public void RefreshRoster()
        {
            NotifyPropertyChanged(nameof(Roster));
        }

        public void RefreshModules()
        {
            NotifyPropertyChanged(nameof(Modules));
        }

        public void AddNewModule()
        {
            var module = CourseServiceProxy.Current.AddOrUpdateCourseModule(new(), Model.Id);
            if(module is not null)
            {
                Model.Modules.Add(module);
                Modules.Add(new ModuleViewModel(module, Model.Id));
            }
            NotifyPropertyChanged(nameof(Modules));
        }
    }
}
