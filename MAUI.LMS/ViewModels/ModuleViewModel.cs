using Library.LMS.Models;
using Library.LMS.Services;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace MAUI.LMS.ViewModels
{
    class ModuleViewModel : BaseViewModel
    {
        public ModuleViewModel() 
        {
            Model = new();
            SetupCommands();
        }

        public ModuleViewModel(Module module, int courseId)
        {
            Model = module;
            CourseId = courseId;
            foreach (var c in Model.Content)
            {
                Content.Add(new ContentViewModel(c));
            }
            SetupCommands();
        }

        public void SetupCommands()
        {
            SaveCommand = new Command(DoSave);
            DeleteContentCommand = new Command<ContentViewModel>(DoDeleteContent);
            AddContentCommand = new Command(DoAddContent);
            DeleteModuleCommand = new Command(DoDeleteModule);
        }

        public void DoSave()
        {
            Model.Content = Content.Select(c => c.Text).ToList();
            CourseServiceProxy.Current.AddOrUpdateCourseModule(Model, CourseId);
        }

        public void DoDeleteContent(ContentViewModel c)
        {
            Content.Remove(c);
        }
        public async void DoAddContent()
        {
            var newContent = await Application.Current?.Windows[0]?.Page?.DisplayPromptAsync("New Content", "Input the content to add", placeholder: "Your content here");
            var trimmed = newContent?.Trim();
            if(string.IsNullOrEmpty(trimmed))
            {
                return;
            }

            Content.Add(new ContentViewModel(trimmed));
        }

        public void DoDeleteModule()
        {
            CourseServiceProxy.Current.RemoveCourseModule(Model.Id, CourseId);
        }

        public ObservableCollection<ContentViewModel> Content { get; } = [];

        public Module Model { get; set; }

        public int CourseId { get; set; }

        public ICommand SaveCommand { get; set; }
        public ICommand DeleteContentCommand { get; set; }
        public ICommand AddContentCommand { get; set; }
        public ICommand DeleteModuleCommand { get; set; }
    }
}
