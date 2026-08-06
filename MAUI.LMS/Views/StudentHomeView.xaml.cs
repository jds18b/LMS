namespace MAUI.LMS.Views;

using Library.LMS.Models;
using Library.LMS.Services;

[QueryProperty(nameof(StudentId), "studentId")]
public partial class StudentHomeView : ContentPage
{
	public StudentHomeView()
	{
		InitializeComponent();
	}

	public int StudentId { get; set; }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
		if (StudentId == 0)
		{
			BindingContext = new Student();
		}
        else
        {
            BindingContext = StudentServiceProxy.Current.Students.FirstOrDefault(s => s.Id == StudentId) as Student ?? new Student();
        }
    }

    private void BackClicked(object sender, EventArgs e)
    {
        AppShell.Current.GoToAsync("//StudentPage");
    }
}