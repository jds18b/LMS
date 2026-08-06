namespace MAUI.LMS.Views;
using MAUI.LMS.ViewModels;

public partial class TeacherPage : ContentPage
{
	public TeacherPage()
	{
		InitializeComponent();

		BindingContext = new TeacherPageViewModel();
	}

	private void ReturnToMenuClicked(object sender, EventArgs e)
    {
		AppShell.Current.GoToAsync("//MainPage");
    }

    private void AddStudentClicked(object sender, EventArgs e)
    {
		AppShell.Current.GoToAsync("//EditStudent");
    }

    private void AddCourseClicked(object sender, EventArgs e)
    {
        AppShell.Current.GoToAsync("//EditCourse");
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        (BindingContext as TeacherPageViewModel).RefreshStudentList();
        (BindingContext as TeacherPageViewModel).RefreshCourseList();
    }

    private void RefreshList(object sender, EventArgs e)
    {
        (BindingContext as TeacherPageViewModel).RefreshStudentList();
    }

    private void FilterBySemester(object sender, EventArgs e)
    {
        (BindingContext as TeacherPageViewModel).RefreshCourseList();
    }
}