using Library.LMS.Data;

namespace MAUI.LMS
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            //SampleData.SeedData();
        }

        private void OnStudentClicked(object? sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//StudentPage");
        }

        private void OnTeacherClicked(object? sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//TeacherPage");
        }
    }
}
