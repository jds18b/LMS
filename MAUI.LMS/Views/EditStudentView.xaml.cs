using Library.LMS.Models;
using Library.LMS.Services;
using MAUI.LMS.ViewModels;

namespace MAUI.LMS.Views;

[QueryProperty(nameof(StudentId), "studentId")]
public partial class EditStudentView : ContentPage
{
	public int StudentId { get; set;}
	public Student? backupStudent { get; set; }
	public EditStudentView()
	{
		InitializeComponent();
	}

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
		if (StudentId == 0) 
		{
			BindingContext = new StudentViewModel();
			backupStudent = new();
		}
		else
		{
			var model = StudentServiceProxy.Current.Students.FirstOrDefault(x => x.Id == StudentId) as Student;
			backupStudent = model is null ? new() : new(model);
			BindingContext = model is null ? new StudentViewModel() : new StudentViewModel(model);
		}
    }

    private void ConfirmClicked(object sender, EventArgs e)
    {
		var student = (BindingContext as StudentViewModel);
		StudentServiceProxy.Current.AddOrUpdate(student.Model);
		if(student is not null)
		{
			Shell.Current.GoToAsync("//TeacherPage");
		}
    }

    private void CancelClicked(object sender, EventArgs e)
    {
		if(backupStudent?.Id != 0)
		{
			StudentServiceProxy.Current.AddOrUpdate(backupStudent);
		}
		Shell.Current.GoToAsync("//TeacherPage");
    }
}