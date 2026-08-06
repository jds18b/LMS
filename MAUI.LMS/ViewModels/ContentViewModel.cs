using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MAUI.LMS.ViewModels
{
    class ContentViewModel : BaseViewModel
    {
        public ContentViewModel()
        {
            Text = "";
            IsEditing = false;
            SetupCommands();
        }
        
        public ContentViewModel(string text)
        {
            Text = text;
            IsEditing = false;
            SetupCommands();
        }

        public void SetupCommands()
        {
            StartEdit = new Command(() =>
            {
                _priorText = Text;
                IsEditing = true;
            });

            FinishEdit = new Command(() =>
            {
                var trimmed = Text?.Trim();
                Text = string.IsNullOrEmpty(trimmed) ? _priorText : trimmed;
                IsEditing = false;
            });
        }

        private string _priorText;

        public string Text
        {
            get;
            set
            {
                field = value;
                NotifyPropertyChanged(nameof(Text));
            }
        }
        public bool IsEditing
        {
            get;
            set
            {
                field = value;
                NotifyPropertyChanged(nameof(IsEditing));
                NotifyPropertyChanged(nameof(IsNotEditing));
            }
        }

        public bool IsNotEditing
        {
            get 
            {
                return !IsEditing;
            }
            set
            {
                IsEditing = !value;
                NotifyPropertyChanged(nameof(IsEditing));
                NotifyPropertyChanged(nameof(IsNotEditing));
            }
        }

        public ICommand StartEdit { get; set; }
        public ICommand FinishEdit { get; set; }
    }
}
